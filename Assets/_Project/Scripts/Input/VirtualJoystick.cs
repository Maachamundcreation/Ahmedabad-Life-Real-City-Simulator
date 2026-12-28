
using UnityEngine;
using UnityEngine.EventSystems;

namespace AhmedabadLife.Input
{
    /// <summary>
    /// On-screen movement stick. Put this on the joystick background image;
    /// a child RectTransform named "Handle" is moved as the thumb drags.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform handle;
        [SerializeField] private float radius = 90f;

        private RectTransform _background;
        private int _activePointerId = -1;

        private void Awake()
        {
            _background = (RectTransform)transform;
            if (handle == null)
            {
                Transform found = transform.Find("Handle");
                if (found != null)
                {
                    handle = (RectTransform)found;
                }
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -1)
            {
                return;
            }

            _activePointerId = eventData.pointerId;
            UpdateStick(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId == _activePointerId)
            {
                UpdateStick(eventData);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId)
            {
                return;
            }

            _activePointerId = -1;
            if (handle != null)
            {
                handle.anchoredPosition = Vector2.zero;
            }

            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.SetJoystickAxis(Vector2.zero);
            }
        }

        private void UpdateStick(PointerEventData eventData)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                return;
            }

            Vector2 clamped = Vector2.ClampMagnitude(localPoint, radius);
            if (handle != null)
            {
                handle.anchoredPosition = clamped;
            }

            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.SetJoystickAxis(clamped / radius);
            }
        }
    }
}
