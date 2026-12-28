using System;
using AhmedabadLife.Core;
using AhmedabadLife.Player;
using UnityEngine;

namespace AhmedabadLife.Economy
{
    /// <summary>
    /// The single doorway for money changes. PlayerStats.money stays the one
    /// source of truth (it is what gets saved); this manager wraps it with
    /// reasons and events so jobs, shops and the HUD never touch money
    /// directly. All amounts are whole rupees.
    /// </summary>
    public class EconomyManager : SingletonMonoBehaviour<EconomyManager>
    {
        private PlayerStats _stats;

        public long Balance { get { return _stats != null ? _stats.Money : 0L; } }
        public bool HasPlayer { get { return _stats != null; } }

        /// <summary>(signedAmount, reason, newBalance). Positive = earned, negative = spent.</summary>
        public event Action<long, string, long> TransactionCompleted;
        /// <summary>(amountWanted, reason) when a payment cannot be made.</summary>
        public event Action<long, string> InsufficientFunds;

        public void RegisterPlayer(PlayerStats stats)
        {
            _stats = stats;
        }

        public bool CanAfford(long amount)
        {
            return amount >= 0 && Balance >= amount;
        }

        /// <summary>Pure rule, shared with tests: can this balance pay this amount?</summary>
        public static bool CanAffordBalance(long balance, long amount)
        {
            return amount >= 0 && balance >= amount;
        }

        public void Earn(long amount, string reason)
        {
            if (amount <= 0 || _stats == null)
            {
                return;
            }

            _stats.AddMoney(amount);
            TransactionCompleted?.Invoke(amount, reason ?? string.Empty, Balance);
        }

        /// <summary>Pays if affordable. On failure nothing changes and InsufficientFunds fires.</summary>
        public bool TrySpend(long amount, string reason)
        {
            if (amount < 0)
            {
                return false;
            }

            if (_stats == null || !CanAffordBalance(Balance, amount))
            {
                InsufficientFunds?.Invoke(amount, reason ?? string.Empty);
                return false;
            }

            if (amount == 0)
            {
                return true;
            }

            _stats.TrySpendMoney(amount);
            TransactionCompleted?.Invoke(-amount, reason ?? string.Empty, Balance);
            return true;
        }
    }
}
