
using AhmedabadLife.Input;
using AhmedabadLife.Settings;
using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// Follow camera driven by touch-drag look input. Deliberately simple
    /// (no wall collision yet); that belongs to a later polish phase.
    /// </summary>
    public class ThirdPersonCameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float distance = 6f;
        [SerializeField] private float targetHeight = 1.7f;
        [SerializeField] private float minPitch = -15f;
        [SerializeField] private float maxPitch = 55f;
        [SerializeField] private float lookSpeed = 18f;

        private float _yaw;
        private float _pitch = 18f;

        public Transform Target { get { return target; } }

        public void SetTarget(Transform value)
        {
            target = value;
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
            }
        }

        /// <summary>
        /// Switch follow target with framing for it — used when entering a
        /// vehicle (wider/higher) and exiting back to the player.
        /// </summary>
        public void SetTarget(Transform value, float followDistance, float followHeight)
        {
            distance = followDistance;
            targetHeight = followHeight;
            SetTarget(value);
        }

        private void Start()
        {
            if (target == null)
            {
                PlayerController player = FindFirstObjectByType<PlayerController>();
                if (player != null)
                {
                    SetTarget(player.transform);
                }
            }
            else
            {
                _yaw = target.eulerAngles.y;
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector2 look = MobileInputManager.Instance != null
                ? MobileInputManager.Instance.ConsumeLookDelta()
                : Vector2.zero;

            float sensitivity = SettingsManager.Instance != null
                ? SettingsManager.Instance.Settings.lookSensitivity
                : 1f;

            _yaw += look.x * lookSpeed * sensitivity * Time.deltaTime * 10f;
            _pitch = Mathf.Clamp(_pitch - look.y * lookSpeed * sensitivity * Time.deltaTime * 10f, minPitch, maxPitch);

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 focusPoint = target.position + Vector3.up * targetHeight;
            transform.position = focusPoint - rotation * Vector3.forward * distance;
            transform.LookAt(focusPoint);
        }
    }
}
