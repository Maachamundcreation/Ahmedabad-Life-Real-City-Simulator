using AhmedabadLife.Input;
using AhmedabadLife.Settings;
using AhmedabadLife.Vehicles;
using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// Smooth third-person follow camera for Nikol: damped yaw/pitch from
    /// touch look (Settings sensitivity), shoulder offset, building
    /// collision (pulls in instead of clipping through walls), gentle
    /// auto-align behind movement, and a subtle FOV lift at speed.
    /// Works for the player and for vehicles via SetTarget.
    /// </summary>
    public class ThirdPersonCameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float distance = 5.6f;
        [SerializeField] private float targetHeight = 1.65f;
        [SerializeField] private float shoulderOffset = 0.55f;
        [SerializeField] private float minPitch = -12f;
        [SerializeField] private float maxPitch = 52f;
        [SerializeField] private float lookDegreesPerUnit = 3.0f;
        [SerializeField] private float rotationDamping = 14f;
        [SerializeField] private float positionDamping = 18f;
        [SerializeField] private float collisionRadius = 0.28f;
        [SerializeField] private float baseFieldOfView = 60f;

        private Camera _camera;
        private PlayerController _playerTarget;
        private VehicleController _vehicleTarget;
        private float _targetYaw;
        private float _targetPitch = 16f;
        private float _yaw;
        private float _pitch = 16f;
        private float _currentDistance;
        private float _lastManualLookTime = -10f;
        private readonly RaycastHit[] _hitBuffer = new RaycastHit[12];

        public Transform Target { get { return target; } }
        public float Yaw { get { return _yaw; } }

        public void SetTarget(Transform value)
        {
            SetTarget(value, distance, targetHeight, shoulderOffset);
        }

        /// <summary>Vehicle framing (wider/higher, centred).</summary>
        public void SetTarget(Transform value, float followDistance, float followHeight)
        {
            SetTarget(value, followDistance, followHeight, 0f);
        }

        public void SetTarget(Transform value, float followDistance, float followHeight, float shoulder)
        {
            target = value;
            distance = followDistance;
            targetHeight = followHeight;
            shoulderOffset = shoulder;
            _playerTarget = value != null ? value.GetComponent<PlayerController>() : null;
            _vehicleTarget = value != null ? value.GetComponent<VehicleController>() : null;
            if (target != null)
            {
                _targetYaw = target.eulerAngles.y;
                _yaw = _targetYaw;
            }
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _currentDistance = distance;
        }

        private void Start()
        {
            if (target == null)
            {
                PlayerController player = FindFirstObjectByType<PlayerController>();
                if (player != null)
                {
                    SetTarget(player.transform, 5.6f, 1.65f, 0.55f);
                }
            }
            else
            {
                _targetYaw = target.eulerAngles.y;
                _yaw = _targetYaw;
                _playerTarget = target.GetComponent<PlayerController>();
                _vehicleTarget = target.GetComponent<VehicleController>();
            }

            SnapToTarget();
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            ReadLookInput();
            AutoAlign(dt);

            float rotT = LocomotionMath.DampFactor(rotationDamping, dt);
            _yaw = Mathf.LerpAngle(_yaw, _targetYaw, rotT);
            _pitch = Mathf.Lerp(_pitch, _targetPitch, rotT);

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 focusPoint = target.position + Vector3.up * targetHeight
                                 + rotation * Vector3.right * shoulderOffset;
            Vector3 desiredPosition = focusPoint - rotation * Vector3.forward * distance;

            float allowedDistance = CollisionDistance(focusPoint, desiredPosition);
            // Pull in fast when blocked, ease back out when clear.
            float distanceRate = allowedDistance < _currentDistance ? 30f : 6f;
            _currentDistance = Mathf.Lerp(_currentDistance, allowedDistance,
                LocomotionMath.DampFactor(distanceRate, dt));

            Vector3 position = focusPoint - rotation * Vector3.forward * _currentDistance;
            transform.position = Vector3.Lerp(transform.position, position,
                LocomotionMath.DampFactor(positionDamping, dt));
            transform.LookAt(focusPoint);

            UpdateFieldOfView(dt);
        }

        private void ReadLookInput()
        {
            Vector2 look = MobileInputManager.Instance != null
                ? MobileInputManager.Instance.ConsumeLookDelta()
                : Vector2.zero;
            if (look.sqrMagnitude < 0.000001f)
            {
                return;
            }

            float sensitivity = SettingsManager.Instance != null
                ? SettingsManager.Instance.Settings.lookSensitivity
                : 1f;
            _targetYaw += look.x * lookDegreesPerUnit * sensitivity;
            _targetPitch = LocomotionMath.ClampPitch(
                _targetPitch - look.y * lookDegreesPerUnit * sensitivity, minPitch, maxPitch);
            _lastManualLookTime = Time.time;
        }

        private void AutoAlign(float dt)
        {
            // Only after a pause in manual looking, and only while moving.
            if (Time.time - _lastManualLookTime < 2.5f)
            {
                return;
            }

            float speed = 0f;
            float heading = _targetYaw;
            if (_playerTarget != null && _playerTarget.CurrentSpeed > 3.2f)
            {
                speed = _playerTarget.CurrentSpeed;
                heading = target.eulerAngles.y;
            }
            else if (_vehicleTarget != null && Mathf.Abs(_vehicleTarget.Speed) > 4f)
            {
                speed = Mathf.Abs(_vehicleTarget.Speed);
                heading = target.eulerAngles.y;
            }

            if (speed <= 0f)
            {
                return;
            }

            float maxStep = 22f * dt; // gentle, degrees per second
            _targetYaw = Mathf.MoveTowardsAngle(_targetYaw, heading, maxStep);
        }

        /// <summary>Distance the camera may sit from focus without entering geometry.</summary>
        private float CollisionDistance(Vector3 focusPoint, Vector3 desiredPosition)
        {
            Vector3 direction = desiredPosition - focusPoint;
            float wanted = direction.magnitude;
            if (wanted < 0.01f)
            {
                return wanted;
            }

            direction /= wanted;
            int hits = Physics.SphereCastNonAlloc(focusPoint, collisionRadius, direction,
                _hitBuffer, wanted, ~0, QueryTriggerInteraction.Ignore);
            float allowed = wanted;
            for (int i = 0; i < hits; i++)
            {
                Transform hitTransform = _hitBuffer[i].transform;
                if (hitTransform == null || hitTransform.IsChildOf(target))
                {
                    continue; // never collide with the player/vehicle itself
                }

                allowed = Mathf.Min(allowed, Mathf.Max(0.6f, _hitBuffer[i].distance - 0.05f));
            }

            return allowed;
        }

        private void UpdateFieldOfView(float dt)
        {
            if (_camera == null)
            {
                return;
            }

            float speed = _playerTarget != null
                ? _playerTarget.CurrentSpeed
                : (_vehicleTarget != null ? Mathf.Abs(_vehicleTarget.Speed) : 0f);
            float targetFov = baseFieldOfView + Mathf.Clamp((speed - 4.5f) * 1.1f, 0f, 8f);
            _camera.fieldOfView = Mathf.Lerp(_camera.fieldOfView, targetFov,
                LocomotionMath.DampFactor(4f, dt));
        }

        private void SnapToTarget()
        {
            if (target == null)
            {
                return;
            }

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 focusPoint = target.position + Vector3.up * targetHeight
                                 + rotation * Vector3.right * shoulderOffset;
            transform.position = focusPoint - rotation * Vector3.forward * distance;
            _currentDistance = distance;
            transform.LookAt(focusPoint);
        }
    }
}
