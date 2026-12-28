
using UnityEngine;
using UnityEngine.EventSystems;

namespace AhmedabadLife.Input
{
    /// <summary>On-screen action button (jump / interact / run).</summary>
    public class MobileButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private MobileButtonAction action = MobileButtonAction.Jump;

        public MobileButtonAction Action
        {
            get { return action; }
            set { action = value; }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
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
            if (action == MobileButtonAction.Run && MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.SetRunHeld(false);
            }
        }
    }
}
