using System;
using AhmedabadLife.World;
using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// Hunger/energy decay over game time, on top of PlayerStats (the data
    /// holder). Eating and sleeping restore needs; starving drains health.
    /// Rates are per game hour and tunable in the Inspector.
    /// </summary>
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerNeeds : MonoBehaviour
    {
        [SerializeField] private float hungerDecayPerGameHour = 4f;
        [SerializeField] private float energyDecayPerGameHour = 3.5f;
        [SerializeField] private float starvingHealthDrainPerGameHour = 5f;
        [SerializeField] private float exhaustedHealthDrainPerGameHour = 2f;
        [SerializeField] private float sleepHungerCost = 12f;
        [SerializeField] private float fedHealthRegenPerGameHour = 1.5f;

        private PlayerStats _stats;
        private bool _subscribed;

        public bool IsStarving { get { return _stats != null && _stats.Hunger <= 0f; } }
        public bool IsExhausted { get { return _stats != null && _stats.Energy <= 0f; } }

        /// <summary>Fired when the player starts starving or stops starving.</summary>
        public event Action<bool> StarvingChanged;

        private bool _wasStarving;

        private void Awake()
        {
            _stats = GetComponent<PlayerStats>();
        }

        private void Start()
        {
            if (GameClock.Instance != null)
            {
                GameClock.Instance.TimeAdvanced += OnTimeAdvanced;
                _subscribed = true;
            }
        }

        private void OnDestroy()
        {
            if (_subscribed && GameClock.Instance != null)
            {
                GameClock.Instance.TimeAdvanced -= OnTimeAdvanced;
            }
        }

        private void OnTimeAdvanced(float gameMinutes)
        {
            ApplyDecay(gameMinutes);
        }

        /// <summary>Applies need decay for a span of game time. Public for tests/sleep.</summary>
        public void ApplyDecay(float gameMinutes)
        {
            if (_stats == null || gameMinutes <= 0f)
            {
                return;
            }

            float gameHours = gameMinutes / 60f;
            _stats.ModifyHunger(-hungerDecayPerGameHour * gameHours);
            _stats.ModifyEnergy(-energyDecayPerGameHour * gameHours);

            if (IsStarving)
            {
                _stats.ModifyHealth(-starvingHealthDrainPerGameHour * gameHours);
            }
            else if (_stats.Hunger > 50f && _stats.Energy > 20f)
            {
                _stats.ModifyHealth(fedHealthRegenPerGameHour * gameHours);
            }

            if (IsExhausted)
            {
                _stats.ModifyHealth(-exhaustedHealthDrainPerGameHour * gameHours);
            }

            if (IsStarving != _wasStarving)
            {
                _wasStarving = IsStarving;
                StarvingChanged?.Invoke(_wasStarving);
            }
        }

        /// <summary>Eating: restores hunger (and a little health when properly fed).</summary>
        public void Eat(float hungerRestore)
        {
            if (_stats == null || hungerRestore <= 0f)
            {
                return;
            }

            _stats.ModifyHunger(hungerRestore);
            if (_stats.Hunger > 60f)
            {
                _stats.ModifyHealth(2f);
            }
        }

        /// <summary>
        /// Sleeping: full energy, at the cost of waking up hungry.
        /// The caller advances GameClock first, then calls this.
        /// </summary>
        public void Sleep()
        {
            if (_stats == null)
            {
                return;
            }

            _stats.SetEnergy(PlayerStats.MaxStatValue);
            _stats.ModifyHunger(-sleepHungerCost);
            _stats.ModifyHealth(5f);
        }

        /// <summary>
        /// Small energy cost while running (per real second), so sprinting
        /// everywhere is a choice, not free. Kept tiny vs. daily decay.
        /// </summary>
        public void ApplyRunningDrain(float deltaSeconds, float energyPerSecond)
        {
            if (_stats == null || deltaSeconds <= 0f || energyPerSecond <= 0f)
            {
                return;
            }

            _stats.ModifyEnergy(-energyPerSecond * deltaSeconds);
        }

        /// <summary>Job effort cost, applied when a job completes.</summary>
        public void ApplyEffortCost(float energyCost, float hungerCost)
        {
            if (_stats == null)
            {
                return;
            }

            _stats.ModifyEnergy(-Mathf.Max(0f, energyCost));
            _stats.ModifyHunger(-Mathf.Max(0f, hungerCost));
        }
    }
}
