
using UnityEngine;
using UnityEngine.EventSystems;

namespace AhmedabadLife.Input
{
    /// <summary>
    /// Invisible full-screen area: dragging on it rotates the camera.
    /// Place it behind the joystick and buttons in the HUD canvas so those
    /// controls receive their own touches first.
    /// </summary>
    public class TouchLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private float dragScale = 0.12f;

        private int _activePointerId = -1;
        private Vector2 _lastPosition;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -1)
            {
                return;
            }

            _activePointerId = eventData.pointerId;
            _lastPosition = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId)
            {
                return;
            }

            Vector2 delta = (eventData.position - _lastPosition) * dragScale;
            _lastPosition = eventData.position;

            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.AddLookDelta(delta);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == _activePointerId)
            {
                _activePointerId = -1;
            }
        }
    }
}
