
using AhmedabadLife.Core;
using AhmedabadLife.Input;
using AhmedabadLife.Save;
using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// CharacterController-based third-person movement. Reads only
    /// MobileInputManager, moves relative to the camera yaw, and makes no
    /// assumptions about the character model or animations, so a real
    /// Ahmedabad character can replace the capsule later without code changes.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float runMultiplier = 1.8f;
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float rotationSpeed = 12f;
        [SerializeField] private Transform viewCamera;

        private CharacterController _controller;
        private PlayerStats _stats;
        private float _verticalVelocity;
        private bool _jumpQueued;

        public PlayerStats Stats { get { return _stats; } }
        public bool IsGrounded { get { return _controller != null && _controller.isGrounded; } }

        public void SetViewCamera(Transform cameraTransform)
        {
            viewCamera = cameraTransform;
        }

        private void Awake()
        {
            GameBootstrap.EnsureManagers();
            _controller = GetComponent<CharacterController>();
            _stats = GetComponent<PlayerStats>();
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

        private void OnDestroy()
        {
            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.JumpPressed -= OnJumpPressed;
            }
        }

        private void Update()
        {
            MobileInputManager input = MobileInputManager.Instance;
            Vector2 axis = input != null ? input.MoveAxis : Vector2.zero;
            bool running = input != null && input.RunHeld;

            Vector3 moveDirection = GetCameraRelativeDirection(axis);
            float speed = moveSpeed * (running ? runMultiplier : 1f);

            if (_controller.isGrounded)
            {
                if (_verticalVelocity < 0f)
                {
                    _verticalVelocity = -2f;
                }

                if (_jumpQueued)
                {
                    _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                }
            }

            _jumpQueued = false;
            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = moveDirection * speed;
            velocity.y = _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);

            if (moveDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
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
            forward.Normalize();
            right.Normalize();

            return Vector3.ClampMagnitude(right * axis.x + forward * axis.y, 1f);
        }

        private void OnJumpPressed()
        {
            _jumpQueued = true;
        }

        private void ApplySaveSpawn(SaveData data)
        {
            _stats.ApplySaveData(data);

            _controller.enabled = false;
            transform.position = data.playerPosition.ToVector3();
            transform.rotation = Quaternion.Euler(0f, data.playerYaw, 0f);
            _controller.enabled = true;
            _verticalVelocity = 0f;
        }
    }
}
