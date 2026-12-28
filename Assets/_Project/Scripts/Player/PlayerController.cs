using AhmedabadLife.Core;
using AhmedabadLife.Input;
using AhmedabadLife.Save;
using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// Smooth CharacterController third-person movement for Nikol streets.
    /// Reads only MobileInputManager, moves camera-relative with analog
    /// joystick speed (small tilt = slow walk), acceleration/deceleration,
    /// hold-RUN to run, jump with coyote time + input buffering, reduced
    /// air control, and smooth turning. Drives the procedural character
    /// animator and exposes speed state for camera/HUD.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float slowWalkSpeed = 1.4f;
        [SerializeField] private float walkSpeed = 4.2f;
        [SerializeField] private float runSpeed = 7.2f;
        [SerializeField] private float groundAcceleration = 16f;
        [SerializeField] private float groundDeceleration = 20f;
        [SerializeField] private float airAcceleration = 5f;
        [SerializeField] private float jumpHeight = 1.05f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float fallGravityMultiplier = 1.35f;
        [SerializeField] private float turnSpeedDegrees = 540f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBufferTime = 0.15f;
        [SerializeField] private float runEnergyDrainPerSecond = 0.08f;
        [SerializeField] private Transform viewCamera;

        private CharacterController _controller;
        private PlayerStats _stats;
        private PlayerNeeds _needs;
        private PlayerCharacterAnimator _animator;
        private Vector3 _horizontalVelocity;
        private float _verticalVelocity;
        private float _lastGroundedTime = -10f;
        private float _jumpPressedTime = -10f;
        private float _turnRate;

        public PlayerStats Stats { get { return _stats; } }
        public bool IsGrounded { get { return _controller != null && _controller.isGrounded; } }
        public float CurrentSpeed { get { return _horizontalVelocity.magnitude; } }
        public bool IsRunning { get { return IsGrounded && CurrentSpeed > walkSpeed + 0.4f; } }
        public float VerticalVelocity { get { return _verticalVelocity; } }

        public void SetViewCamera(Transform cameraTransform)
        {
            viewCamera = cameraTransform;
        }

        private void Awake()
        {
            GameBootstrap.EnsureManagers();
            _controller = GetComponent<CharacterController>();
            _stats = GetComponent<PlayerStats>();
            _needs = GetComponent<PlayerNeeds>();
            _controller.stepOffset = 0.35f;
            _controller.slopeLimit = 45f;
            _controller.skinWidth = 0.08f;
            EnsureCharacterVisual();
        }

        /// <summary>
        /// Guarantees the procedural character exists even in a scene made
        /// before this milestone (old capsule is removed by the model).
        /// </summary>
        private void EnsureCharacterVisual()
        {
            PlayerCharacterModel model = GetComponentInChildren<PlayerCharacterModel>();
            if (model == null)
            {
                GameObject modelObject = new GameObject("CharacterModel");
                modelObject.transform.SetParent(transform, false);
                model = modelObject.AddComponent<PlayerCharacterModel>();
            }

            _animator = model.GetComponent<PlayerCharacterAnimator>();
            if (_animator == null)
            {
                _animator = model.gameObject.AddComponent<PlayerCharacterAnimator>();
            }
        }

        private void Start()
        {
            if (viewCamera == null && Camera.main != null)
            {
                viewCamera = Camera.main.transform;
            }

            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.JumpPressed += OnJumpPressed;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterPlayer(this);
                if (GameManager.Instance.ShouldApplySaveOnSpawn && GameManager.Instance.CurrentSave != null)
                {
                    ApplySaveSpawn(GameManager.Instance.CurrentSave);
                    GameManager.Instance.ClearPendingSpawn();
                }

                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        private void OnDisable()
        {
            // Driving disables this controller; never queue a jump for exit.
            _jumpPressedTime = -10f;
            _horizontalVelocity = Vector3.zero;
            _turnRate = 0f;
        }

        private void OnDestroy()
        {
            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.JumpPressed -= OnJumpPressed;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            MobileInputManager input = MobileInputManager.Instance;
            Vector2 axis = input != null ? input.MoveAxis : Vector2.zero;
            bool runHeld = input != null && input.RunHeld;
            bool grounded = _controller.isGrounded;
            if (grounded)
            {
                _lastGroundedTime = Time.time;
            }

            Vector3 moveDirection = GetCameraRelativeDirection(axis);
            float targetSpeed = LocomotionMath.AnalogTargetSpeed(
                axis.magnitude, runHeld, slowWalkSpeed, walkSpeed, runSpeed);
            Vector3 desiredVelocity = moveDirection * targetSpeed;

            float accel = grounded
                ? (targetSpeed > CurrentSpeed ? groundAcceleration : groundDeceleration)
                : airAcceleration;
            _horizontalVelocity = Vector3.MoveTowards(
                _horizontalVelocity, desiredVelocity, accel * dt);

            // Jump: buffered press + coyote time, small friendly hop.
            bool canJump = grounded || Time.time - _lastGroundedTime <= coyoteTime;
            if (canJump && Time.time - _jumpPressedTime <= jumpBufferTime)
            {
                _verticalVelocity = LocomotionMath.JumpVelocity(jumpHeight, gravity);
                _jumpPressedTime = -10f;
                _lastGroundedTime = -10f;
                grounded = false;
            }
            else if (grounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f; // stick to ground/slopes
            }

            float gravityScale = _verticalVelocity < 0f ? fallGravityMultiplier : 1f;
            _verticalVelocity += gravity * gravityScale * dt;

            Vector3 velocity = _horizontalVelocity;
            velocity.y = _verticalVelocity;
            _controller.Move(velocity * dt);

            UpdateFacing(moveDirection, dt);

            if (IsRunning && _needs != null)
            {
                _needs.ApplyRunningDrain(dt, runEnergyDrainPerSecond);
            }

            if (_animator != null)
            {
                _animator.SetLocomotion(CurrentSpeed, _controller.isGrounded,
                    _turnRate, _verticalVelocity);
            }
        }

        private void UpdateFacing(Vector3 moveDirection, float dt)
        {
            if (moveDirection.sqrMagnitude < 0.001f || dt <= 0f)
            {
                _turnRate = Mathf.Lerp(_turnRate, 0f, LocomotionMath.DampFactor(8f, dt));
                return;
            }

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            float angle = Quaternion.Angle(transform.rotation, targetRotation);
            float signed = Vector3.SignedAngle(transform.forward, moveDirection, Vector3.up);
            Quaternion newRotation = Quaternion.RotateTowards(
                transform.rotation, targetRotation, turnSpeedDegrees * dt);
            transform.rotation = newRotation;
            float instantRate = angle > 0.01f
                ? Mathf.Sign(signed) * Mathf.Min(angle, turnSpeedDegrees * dt) / dt
                : 0f;
            _turnRate = Mathf.Lerp(_turnRate, instantRate, LocomotionMath.DampFactor(10f, dt));
        }

        private Vector3 GetCameraRelativeDirection(Vector2 axis)
        {
            if (axis.sqrMagnitude < 0.001f)
            {
                return Vector3.zero;
            }

            Vector3 forward = viewCamera != null ? viewCamera.forward : transform.forward;
            Vector3 right = viewCamera != null ? viewCamera.right : transform.right;
            forward.y = 0f;
            right.y = 0f;
            if (forward.sqrMagnitude < 0.001f)
            {
                forward = transform.forward;
            }

            forward.Normalize();
            right.Normalize();
            Vector3 direction = right * axis.x + forward * axis.y;
            return direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.zero;
        }

        private void OnJumpPressed()
        {
            if (enabled)
            {
                _jumpPressedTime = Time.time;
            }
        }

        private void ApplySaveSpawn(SaveData data)
        {
            _stats.ApplySaveData(data);

            _controller.enabled = false;
            transform.position = data.playerPosition.ToVector3();
            transform.rotation = Quaternion.Euler(0f, data.playerYaw, 0f);
            _controller.enabled = true;
            _verticalVelocity = 0f;
            _horizontalVelocity = Vector3.zero;
        }
    }
}
