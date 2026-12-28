using AhmedabadLife.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AhmedabadLife.Input
{
    /// <summary>
    /// Floating analog movement stick. This component sits on a large
    /// invisible touch zone (bottom-left of the HUD); wherever the thumb
    /// lands inside the zone, the joystick base appears there and the
    /// handle follows the drag. Radial deadzone + analog magnitude give
    /// slow-walk to full-walk control. One pointer is tracked by id, so
    /// the look area and RUN/JUMP/USE buttons work at the same time.
    /// Full tilt only highlights the handle — running is the RUN button.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform baseRect;
        [SerializeField] private RectTransform handle;
        [SerializeField] private float radius = 95f;
        [SerializeField] private float deadzone = 0.12f;

        private RectTransform _zone;
        private Image _baseImage;
        private Image _handleImage;
        private Vector2 _homePosition;
        private Vector2 _origin;
        private int _activePointerId = -1;
        private bool _returning;

        private static readonly Color HandleNormal = new Color(1f, 1f, 1f, 0.85f);
        private static readonly Color HandleFullTilt = new Color(0.98f, 0.62f, 0.16f, 0.95f);

        public void Configure(RectTransform baseTransform, RectTransform handleTransform)
        {
            baseRect = baseTransform;
            handle = handleTransform;
            CacheParts();
        }

        private void Awake()
        {
            _zone = (RectTransform)transform;
            if (baseRect == null)
            {
                Transform found = transform.Find("JoystickBase");
                if (found != null)
                {
                    baseRect = (RectTransform)found;
                }
            }

            if (handle == null && baseRect != null)
            {
                Transform found = baseRect.Find("Handle");
                if (found != null)
                {
                    handle = (RectTransform)found;
                }
            }

            CacheParts();
        }

        private void CacheParts()
        {
            if (baseRect != null)
            {
                _homePosition = baseRect.anchoredPosition;
                _origin = _homePosition;
                _baseImage = baseRect.GetComponent<Image>();
            }

            if (handle != null)
            {
                _handleImage = handle.GetComponent<Image>();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -1 || baseRect == null)
            {
                return;
            }

            _activePointerId = eventData.pointerId;
            _returning = false;
            if (TryLocalPoint(eventData, out Vector2 localPoint))
            {
                // Floating origin: base jumps to the thumb, clamped so it
                // stays inside the zone.
                _origin = ClampInsideZone(localPoint);
                baseRect.anchoredPosition = _origin;
            }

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
            _returning = true;
            SetAxis(Vector2.zero);
            SetHandleColor(HandleNormal);
        }

        private void OnDisable()
        {
            _activePointerId = -1;
            SetAxis(Vector2.zero);
        }

        private void Update()
        {
            if (!_returning || baseRect == null)
            {
                return;
            }

            float t = LocomotionMath.DampFactor(14f, Time.deltaTime);
            baseRect.anchoredPosition = Vector2.Lerp(baseRect.anchoredPosition, _homePosition, t);
            if (handle != null)
            {
                handle.anchoredPosition = Vector2.Lerp(handle.anchoredPosition, Vector2.zero, t);
            }

            if (Vector2.Distance(baseRect.anchoredPosition, _homePosition) < 1f)
            {
                baseRect.anchoredPosition = _homePosition;
                if (handle != null)
                {
                    handle.anchoredPosition = Vector2.zero;
                }

                _returning = false;
            }
        }

        private void UpdateStick(PointerEventData eventData)
        {
            if (!TryLocalPoint(eventData, out Vector2 localPoint))
            {
                return;
            }

            Vector2 offset = Vector2.ClampMagnitude(localPoint - _origin, radius);
            if (handle != null)
            {
                handle.anchoredPosition = offset;
            }

            Vector2 rawAxis = offset / radius;
            SetAxis(LocomotionMath.ApplyDeadzone(rawAxis, deadzone));
            SetHandleColor(rawAxis.magnitude > 0.92f ? HandleFullTilt : HandleNormal);
        }

        private bool TryLocalPoint(PointerEventData eventData, out Vector2 localPoint)
        {
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _zone, eventData.position, eventData.pressEventCamera, out localPoint);
        }

        private Vector2 ClampInsideZone(Vector2 localPoint)
        {
            if (_zone == null)
            {
                return localPoint;
            }

            Rect rect = _zone.rect;
            float margin = radius * 0.6f;
            return new Vector2(
                Mathf.Clamp(localPoint.x, rect.xMin + margin, rect.xMax - margin),
                Mathf.Clamp(localPoint.y, rect.yMin + margin, rect.yMax - margin));
        }

        private void SetHandleColor(Color color)
        {
            if (_handleImage != null)
            {
                _handleImage.color = color;
            }

            if (_baseImage != null)
            {
                _baseImage.color = new Color(1f, 1f, 1f, _activePointerId == -1 ? 0.22f : 0.34f);
            }
        }

        private static void SetAxis(Vector2 axis)
        {
            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.SetJoystickAxis(axis);
            }
        }
    }
}
