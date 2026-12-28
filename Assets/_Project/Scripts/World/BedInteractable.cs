using AhmedabadLife.Player;
using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// Sleeping place: advances the clock to morning and restores energy.
    /// Needs decay for the night happens through GameClock events first,
    /// then PlayerNeeds.Sleep tops energy back up.
    /// </summary>
    public class BedInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt = "Use: Sleep till morning";
        [SerializeField] private float wakeUpHour = 7f;

        public string Prompt { get { return prompt; } }

        public void Interact(GameObject interactor)
        {
            if (GameClock.Instance != null)
            {
                GameClock.Instance.AdvanceToNextHour(wakeUpHour);
            }

            if (interactor == null)
            {
                return;
            }

            PlayerNeeds needs = interactor.GetComponent<PlayerNeeds>();
            if (needs != null)
            {
                needs.Sleep();
                return;
            }

            PlayerStats stats = interactor.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.SetEnergy(PlayerStats.MaxStatValue);
            }
        }
    }
}
