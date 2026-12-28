using AhmedabadLife.Economy;
using AhmedabadLife.Player;
using NUnit.Framework;
using UnityEngine;

namespace AhmedabadLife.Tests.EditMode
{
    public class EconomyTests
    {
        private GameObject _object;
        private PlayerStats _stats;
        private EconomyManager _economy;

        [SetUp]
        public void SetUp()
        {
            _object = new GameObject("TestEconomy");
            _stats = _object.AddComponent<PlayerStats>();
            _stats.SetMoney(500);
            _economy = _object.AddComponent<EconomyManager>();
            _economy.RegisterPlayer(_stats);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_object);
        }

        [Test]
        public void Earn_AddsMoneyAndFiresEvent()
        {
            long eventAmount = 0;
            string eventReason = null;
            _economy.TransactionCompleted += (amount, reason, balance) =>
            {
                eventAmount = amount;
                eventReason = reason;
            };

            _economy.Earn(300, "Chai Stall Shift");

            Assert.AreEqual(800, _economy.Balance);
            Assert.AreEqual(800, _stats.Money, "PlayerStats stays the source of truth.");
            Assert.AreEqual(300, eventAmount);
            Assert.AreEqual("Chai Stall Shift", eventReason);
        }

        [Test]
        public void TrySpend_DeductsWhenAffordable()
        {
            Assert.IsTrue(_economy.TrySpend(60, "Food Stall"));
            Assert.AreEqual(440, _economy.Balance);
        }

        [Test]
        public void TrySpend_RefusesWhenBroke()
        {
            bool refused = false;
            _economy.InsufficientFunds += (amount, reason) => refused = true;

            Assert.IsFalse(_economy.TrySpend(501, "Food Stall"));
            Assert.IsTrue(refused);
            Assert.AreEqual(500, _economy.Balance, "Failed payment must not change the balance.");
        }

        [Test]
        public void CanAffordBalance_Rules()
        {
            Assert.IsTrue(EconomyManager.CanAffordBalance(500, 500));
            Assert.IsTrue(EconomyManager.CanAffordBalance(500, 0));
            Assert.IsFalse(EconomyManager.CanAffordBalance(500, 501));
            Assert.IsFalse(EconomyManager.CanAffordBalance(500, -1));
        }
    }
}
