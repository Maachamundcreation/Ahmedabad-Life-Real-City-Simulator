using UnityEngine;
using UnityEngine.EventSystems;

namespace AhmedabadLife.Input
{
    /// <summary>
    /// Camera look drag area. Place it BEHIND the joystick zone and the
    /// action buttons in the HUD canvas: touches that start on a button
    /// or the joystick are captured by those controls and never reach
    /// here. One pointer is tracked by id for multi-touch safety, and a
    /// flick keeps a little inertia after the thumb lifts.
    /// Sensitivity itself lives in Settings (applied by the camera).
    /// </summary>
    public class TouchLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private float dragScale = 0.12f;
        [SerializeField] private float inertiaDecay = 6f;

        private int _activePointerId = -1;
        private Vector2 _lastPosition;
        private Vector2 _velocity; // look units per second, for inertia

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -1)
            {
                return;
            }

            _activePointerId = eventData.pointerId;
            _lastPosition = eventData.position;
            _velocity = Vector2.zero;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId)
            {
                return;
            }

            Vector2 delta = (eventData.position - _lastPosition) * dragScale;
            _lastPosition = eventData.position;
            if (Time.deltaTime > 0f)
            {
                _velocity = Vector2.Lerp(_velocity, delta / Time.deltaTime, 0.5f);
            }

            AddDelta(delta);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == _activePointerId)
            {
                _activePointerId = -1;
            }
        }

        private void Update()
        {
            if (_activePointerId != -1 || _velocity.sqrMagnitude < 0.01f)
            {
                return;
            }

            AddDelta(_velocity * Time.deltaTime);
            _velocity = Vector2.Lerp(_velocity, Vector2.zero,
                1f - Mathf.Exp(-inertiaDecay * Time.deltaTime));
        }

        private void OnDisable()
        {
            _activePointerId = -1;
            _velocity = Vector2.zero;
        }

        private static void AddDelta(Vector2 delta)
        {
            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.AddLookDelta(delta);
            }
        }
    }
}
