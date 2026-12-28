using System;
using AhmedabadLife.Input;
using AhmedabadLife.Player;
using UnityEngine;

namespace AhmedabadLife.Vehicles
{
    /// <summary>
    /// Simple arcade driving for procedurally built vehicles. A Rigidbody
    /// with frozen pitch/roll is moved kinematically (MovePosition /
    /// MoveRotation in FixedUpdate) so it collides with buildings and
    /// props without full wheel physics — robust and cheap on Android.
    /// Input comes only from MobileInputManager: joystick up/down is
    /// throttle/reverse, left/right steers, holding RUN is the brake,
    /// JUMP does nothing while driving. The Use (Interact) button exits
    /// the vehicle when nearly stopped.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        [SerializeField] private string displayName = "Vehicle";
        [SerializeField] private float maxSpeed = 16f;        // m/s, about 58 km/h
        [SerializeField] private float maxReverseSpeed = 5f;
        [SerializeField] private float acceleration = 9f;
        [SerializeField] private float brakeDeceleration = 16f;
        [SerializeField] private float dragDeceleration = 4f;
        [SerializeField] private float maxSteerDegreesPerSecond = 55f;

        private Rigidbody _body;
        private Transform[] _wheels = Array.Empty<Transform>();
        private PlayerController _driver;
        private float _speed;
        private float _yaw;

        /// <summary>The vehicle currently being driven, or null on foot.</summary>
        public static VehicleController CurrentDriven { get; private set; }

        /// <summary>(vehicle, isDriving) — HUD listens for toasts/prompts.</summary>
        public static event Action<VehicleController, bool> DrivingStateChanged;

        public string DisplayName { get { return displayName; } }
        public bool IsDriven { get { return _driver != null; } }
        public float Speed { get { return _speed; } }

        public void Configure(string name, float topSpeed, Transform[] wheels)
        {
            displayName = name;
            maxSpeed = topSpeed;
            _wheels = wheels ?? Array.Empty<Transform>();
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.mass = 900f;
            _body.useGravity = true;
            _body.constraints = RigidbodyConstraints.FreezeRotationX
                                | RigidbodyConstraints.FreezeRotationZ;
            _body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
            _yaw = transform.eulerAngles.y;
        }

        private void OnEnable()
        {
            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.InteractPressed += OnInteractPressed;
            }
        }

        private void OnDisable()
        {
            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.InteractPressed -= OnInteractPressed;
            }
        }

        /// <summary>Player gets in: hide/disable the on-foot player, camera follows the vehicle.</summary>
        public bool Enter(PlayerController player)
        {
            if (player == null || IsDriven || CurrentDriven != null)
            {
                return false;
            }

            _driver = player;
            CurrentDriven = this;
            _yaw = transform.eulerAngles.y;

            player.enabled = false;
            CharacterController character = player.GetComponent<CharacterController>();
            if (character != null)
            {
                character.enabled = false;
            }

            PlayerInteractor interactor = player.GetComponent<PlayerInteractor>();
            if (interactor != null)
            {
                interactor.enabled = false;
            }

            PlayerCharacterAnimator animator =
                player.GetComponentInChildren<PlayerCharacterAnimator>();
            if (animator != null)
            {
                animator.enabled = false;
            }

            SetPlayerVisible(player, false);
            player.transform.SetParent(transform, false);
            player.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            player.transform.localRotation = Quaternion.identity;

            ThirdPersonCameraController camera = FindFirstObjectByType<ThirdPersonCameraController>();
            if (camera != null)
            {
                camera.SetTarget(transform, 9f, 2.4f);
            }

            if (_body != null)
            {
                _body.WakeUp();
            }

            DrivingStateChanged?.Invoke(this, true);
            return true;
        }

        /// <summary>Player gets out beside the vehicle and walking resumes.</summary>
        public void Exit()
        {
            if (!IsDriven)
            {
                return;
            }

            PlayerController player = _driver;
            _driver = null;
            CurrentDriven = null;
            _speed = 0f;

            player.transform.SetParent(null, true);
            player.transform.position = FindExitPosition();
            player.transform.rotation = Quaternion.Euler(0f, _yaw, 0f);

            CharacterController character = player.GetComponent<CharacterController>();
            if (character != null)
            {
                character.enabled = true;
            }

            PlayerInteractor interactor = player.GetComponent<PlayerInteractor>();
            if (interactor != null)
            {
                interactor.enabled = true;
            }

            SetPlayerVisible(player, true);
            PlayerCharacterAnimator animator =
                player.GetComponentInChildren<PlayerCharacterAnimator>();
            if (animator != null)
            {
                animator.enabled = true;
            }

            player.enabled = true;

            ThirdPersonCameraController camera = FindFirstObjectByType<ThirdPersonCameraController>();
            if (camera != null)
            {
                camera.SetTarget(player.transform, 5.6f, 1.65f, 0.55f);
            }

            DrivingStateChanged?.Invoke(this, false);
        }

        /// <summary>
        /// First free spot beside/behind the vehicle, so the player never
        /// exits inside a Nikol building wall or another vehicle.
        /// </summary>
        private Vector3 FindExitPosition()
        {
            Vector3[] candidates =
            {
                transform.position - transform.right * 2.2f,
                transform.position + transform.right * 2.2f,
                transform.position - transform.forward * 3.2f,
                transform.position + transform.forward * 3.2f
            };

            for (int i = 0; i < candidates.Length; i++)
            {
                Vector3 candidate = candidates[i] + Vector3.up * 0.2f;
                bool blocked = Physics.CheckCapsule(
                    candidate + Vector3.up * 0.4f,
                    candidate + Vector3.up * 1.5f,
                    0.34f, ~0, QueryTriggerInteraction.Ignore);
                if (!blocked)
                {
                    return candidate;
                }
            }

            return candidates[0] + Vector3.up * 0.2f;
        }

        private void OnInteractPressed()
        {
            // The same Use button that entered the vehicle exits it,
            // but only when slow enough to step out safely.
            if (IsDriven && Mathf.Abs(_speed) < 1.5f)
            {
                Exit();
            }
        }

        private void FixedUpdate()
        {
            if (!IsDriven)
            {
                return;
            }

            Vector2 axis = MobileInputManager.Instance != null
                ? MobileInputManager.Instance.MoveAxis
                : Vector2.zero;

            float throttle = axis.y;
            bool brakeHeld = MobileInputManager.Instance != null
                             && MobileInputManager.Instance.RunHeld;
            if (brakeHeld)
            {
                // RUN button doubles as the brake while driving.
                _speed = Mathf.MoveTowards(_speed, 0f,
                    brakeDeceleration * 1.6f * Time.fixedDeltaTime);
            }
            else if (throttle > 0.05f)
            {
                _speed += acceleration * throttle * Time.fixedDeltaTime;
            }
            else if (throttle < -0.05f)
            {
                // Joystick down brakes first, then reverses.
                float rate = _speed > 0.1f ? brakeDeceleration : acceleration;
                _speed += rate * throttle * Time.fixedDeltaTime;
            }
            else
            {
                _speed = Mathf.MoveTowards(_speed, 0f, dragDeceleration * Time.fixedDeltaTime);
            }

            _speed = Mathf.Clamp(_speed, -maxReverseSpeed, maxSpeed);

            float speedFactor = Mathf.Clamp01(Mathf.Abs(_speed) / 6f);
            float steerDirection = _speed < 0f ? -1f : 1f;
            _yaw += axis.x * maxSteerDegreesPerSecond * speedFactor * steerDirection
                    * Time.fixedDeltaTime;

            Quaternion rotation = Quaternion.Euler(0f, _yaw, 0f);
            Vector3 forward = rotation * Vector3.forward;
            Vector3 nextPosition = _body.position + forward * (_speed * Time.fixedDeltaTime);
            // Keep the vehicle on the ground plane; gravity handles the rest.
            nextPosition.y = _body.position.y;
            _body.MovePosition(nextPosition);
            _body.MoveRotation(rotation);

            SpinWheels(axis.x);
        }

        private void SpinWheels(float steerAxis)
        {
            float spin = _speed * Time.fixedDeltaTime * 120f;
            for (int i = 0; i < _wheels.Length; i++)
            {
                if (_wheels[i] != null)
                {
                    _wheels[i].Rotate(spin, 0f, 0f, Space.Self);
                }
            }
        }

        private static void SetPlayerVisible(PlayerController player, bool visible)
        {
            Renderer[] renderers = player.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = visible;
            }
        }
    }
}
