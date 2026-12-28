using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AhmedabadLife.Input
{
    /// <summary>
    /// On-screen action button (RUN hold / JUMP / USE). Tracks its own
    /// pointer id so it works while the joystick and look area are held
    /// with other fingers, and shows a clear pressed state. RUN is
    /// hold-to-run; while driving, holding RUN acts as the brake.
    /// </summary>
    public class MobileButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private MobileButtonAction action = MobileButtonAction.Jump;

        private Image _image;
        private Color _normalColor;
        private Vector3 _normalScale;
        private int _activePointerId = -1;

        public MobileButtonAction Action
        {
            get { return action; }
            set { action = value; }
        }

        public bool IsPressed { get { return _activePointerId != -1; } }

        private void Awake()
        {
            _image = GetComponent<Image>();
            if (_image != null)
            {
                _normalColor = _image.color;
            }

            _normalScale = transform.localScale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -1)
            {
                return;
            }

            _activePointerId = eventData.pointerId;
            SetPressedVisual(true);

            MobileInputManager input = MobileInputManager.Instance;
            if (input == null)
            {
                return;
            }

            switch (action)
            {
                case MobileButtonAction.Jump:
                    input.PressJump();
                    break;
                case MobileButtonAction.Interact:
                    input.PressInteract();
                    break;
                case MobileButtonAction.Run:
                    input.SetRunHeld(true);
                    break;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId)
            {
                return;
            }

            Release();
        }

        private void OnDisable()
        {
            if (_activePointerId != -1)
            {
                Release();
            }
        }

        private void Release()
        {
            _activePointerId = -1;
            SetPressedVisual(false);
            if (action == MobileButtonAction.Run && MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.SetRunHeld(false);
            }
        }

        private void SetPressedVisual(bool pressed)
        {
            if (_image != null)
            {
                _image.color = pressed
                    ? new Color(0.98f, 0.62f, 0.16f, 0.95f)
                    : _normalColor;
            }

            transform.localScale = _normalScale * (pressed ? 0.92f : 1f);
        }
    }
}
