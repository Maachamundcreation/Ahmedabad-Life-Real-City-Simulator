
using System;
using AhmedabadLife.Save;
using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// The player's life values: health, hunger, energy (0..100) and money.
    /// All changes are clamped and announced through events so the HUD and
    /// future systems (jobs, shops, multiplayer sync) can react.
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        public const float MaxStatValue = 100f;

        [SerializeField] private float health = MaxStatValue;
        [SerializeField] private float hunger = MaxStatValue;
        [SerializeField] private float energy = MaxStatValue;
        [SerializeField] private long money = 500;
        [SerializeField] private ProfessionType profession = ProfessionType.Unemployed;

        public float Health { get { return health; } }
        public float Hunger { get { return hunger; } }
        public float Energy { get { return energy; } }
        public long Money { get { return money; } }
        public ProfessionType Profession { get { return profession; } }

        public event Action<float> HealthChanged;
        public event Action<float> HungerChanged;
        public event Action<float> EnergyChanged;
        public event Action<long> MoneyChanged;

        public void SetProfession(ProfessionType value)
        {
            profession = value;
        }

        public void SetHealth(float value)
        {
            health = Mathf.Clamp(value, 0f, MaxStatValue);
            HealthChanged?.Invoke(health);
        }

        public void ModifyHealth(float delta)
        {
            SetHealth(health + delta);
        }

        public void SetHunger(float value)
        {
            hunger = Mathf.Clamp(value, 0f, MaxStatValue);
            HungerChanged?.Invoke(hunger);
        }

        public void ModifyHunger(float delta)
        {
            SetHunger(hunger + delta);
        }

        public void SetEnergy(float value)
        {
            energy = Mathf.Clamp(value, 0f, MaxStatValue);
            EnergyChanged?.Invoke(energy);
        }

        public void ModifyEnergy(float delta)
        {
            SetEnergy(energy + delta);
        }

        public void SetMoney(long value)
        {
            money = Math.Max(0L, value);
            MoneyChanged?.Invoke(money);
        }

        /// <summary>Adds money. Negative amounts are ignored; use TrySpendMoney to pay.</summary>
        public void AddMoney(long amount)
        {
            if (amount <= 0)
            {
                return;
            }

            SetMoney(money + amount);
        }

        /// <summary>Pays an amount if the player can afford it. Returns success.</summary>
        public bool TrySpendMoney(long amount)
        {
            if (amount < 0 || money < amount)
            {
                return false;
            }

            SetMoney(money - amount);
            return true;
        }

        public void ApplySaveData(SaveData data)
        {
            if (data == null)
            {
                return;
            }

            profession = data.Profession;
            SetHealth(data.health);
            SetHunger(data.hunger);
            SetEnergy(data.energy);
            SetMoney(data.money);
        }

        public void WriteToSaveData(SaveData data)
        {
            if (data == null)
            {
                return;
            }

            data.Profession = profession;
            data.health = health;
            data.hunger = hunger;
            data.energy = energy;
            data.money = money;
        }
    }
}
