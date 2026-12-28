using AhmedabadLife.Player;
using UnityEngine;
using UnityEngine.Events;

namespace AhmedabadLife.World
{
    /// <summary>
    /// Generic usable object: shows a prompt and fires a UnityEvent.
    /// Specific behaviours (job board, food stall, bed) have their own
    /// components; use this for simple switches, doors and placeholders.
    /// Needs a Collider on the same object or a parent.
    /// </summary>
    public class InteractableObject : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt = "Use";
        [SerializeField] private UnityEvent onInteract = new UnityEvent();

        public string Prompt { get { return prompt; } }
        public UnityEvent OnInteract { get { return onInteract; } }

        public void Configure(string promptText)
        {
            prompt = promptText;
        }

        public void Interact(GameObject interactor)
        {
            onInteract.Invoke();
        }
    }
}
