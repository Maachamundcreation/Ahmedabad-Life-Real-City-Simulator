
using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// Anything the player can use: doors, vehicles, shop counters, NPCs.
    /// Implement this on a component with a Collider and PlayerInteractor
    /// will find it automatically.
    /// </summary>
    public interface IInteractable
    {
        string Prompt { get; }
        void Interact(GameObject interactor);
    }
}
