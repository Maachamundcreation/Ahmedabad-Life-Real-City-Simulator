using System;
using AhmedabadLife.Player;
using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// The neighbourhood job board. Interacting raises <see cref="Opened"/>;
    /// the HUD listens and shows the job selection panel.
    /// </summary>
    public class JobBoardInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt = "Use: Job Board";

        public string Prompt { get { return prompt; } }

        public event Action Opened;

        public void Interact(GameObject interactor)
        {
            Opened?.Invoke();
        }
    }
}
