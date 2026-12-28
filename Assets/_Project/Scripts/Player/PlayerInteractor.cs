
using System;
using AhmedabadLife.Input;
using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// Raycasts from the camera centre to find IInteractable objects and
    /// shows their prompt through the PromptChanged event (HUD listens).
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Transform viewCamera;
        [SerializeField] private float interactRange = 3.5f;
        [SerializeField] private LayerMask interactMask = ~0;

        public IInteractable CurrentInteractable { get; private set; }

        /// <summary>Prompt text to display, or empty string when nothing is targeted.</summary>
        public event Action<string> PromptChanged;

        private string _currentPrompt = string.Empty;

        public void SetViewCamera(Transform cameraTransform)
        {
            viewCamera = cameraTransform;
        }

        private void Start()
        {
            if (viewCamera == null && Camera.main != null)
            {
                viewCamera = Camera.main.transform;
            }

            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.InteractPressed += OnInteractPressed;
            }
        }

        private void OnDestroy()
        {
            if (MobileInputManager.Instance != null)
            {
                MobileInputManager.Instance.InteractPressed -= OnInteractPressed;
            }
        }

        private void Update()
        {
            IInteractable found = null;

            if (viewCamera != null
                && Physics.Raycast(viewCamera.position, viewCamera.forward, out RaycastHit hit, interactRange, interactMask))
            {
                found = hit.collider.GetComponentInParent<IInteractable>();
            }

            if (!ReferenceEquals(found, CurrentInteractable))
            {
                CurrentInteractable = found;
                string prompt = found != null ? found.Prompt : string.Empty;
                if (prompt != _currentPrompt)
                {
                    _currentPrompt = prompt;
                    PromptChanged?.Invoke(prompt);
                }
            }
        }

        private void OnInteractPressed()
        {
            // Disabled while driving: the Use button then exits the vehicle
            // (handled by VehicleController), it must not also interact.
            if (!enabled)
            {
                return;
            }

            CurrentInteractable?.Interact(gameObject);
        }
    }
}
