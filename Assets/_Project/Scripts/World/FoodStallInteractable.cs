using AhmedabadLife.Economy;
using AhmedabadLife.Player;
using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// A street food stall: pay rupees, restore hunger. Payment goes through
    /// EconomyManager, so the HUD toast and insufficient-funds feedback come
    /// from its events automatically.
    /// </summary>
    public class FoodStallInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string stallName = "Food Stall";
        [SerializeField] private long mealPriceRupees = 60;
        [SerializeField] private float hungerRestore = 45f;

        public long MealPriceRupees { get { return mealPriceRupees; } }
        public string Prompt { get { return "Use: Buy meal (Rs." + mealPriceRupees + ")"; } }

        public void Configure(string name, long priceRupees, float restore)
        {
            stallName = name;
            mealPriceRupees = priceRupees;
            hungerRestore = restore;
        }

        public void Interact(GameObject interactor)
        {
            if (interactor == null || EconomyManager.Instance == null)
            {
                return;
            }

            if (!EconomyManager.Instance.TrySpend(mealPriceRupees, stallName))
            {
                return; // InsufficientFunds event already told the HUD.
            }

            PlayerNeeds needs = interactor.GetComponent<PlayerNeeds>();
            if (needs != null)
            {
                needs.Eat(hungerRestore);
                return;
            }

            PlayerStats stats = interactor.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.ModifyHunger(hungerRestore);
            }
        }
    }
}
