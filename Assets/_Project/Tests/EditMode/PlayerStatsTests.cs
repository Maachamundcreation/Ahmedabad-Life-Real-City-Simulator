
using AhmedabadLife.Player;
using AhmedabadLife.Save;
using NUnit.Framework;
using UnityEngine;

namespace AhmedabadLife.Tests.EditMode
{
    public class PlayerStatsTests
    {
        private GameObject _playerObject;
        private PlayerStats _stats;

        [SetUp]
        public void SetUp()
        {
            _playerObject = new GameObject("TestPlayer");
            _stats = _playerObject.AddComponent<PlayerStats>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_playerObject);
        }

        [Test]
        public void Stats_AreClampedToZeroAndMax()
        {
            _stats.SetHealth(250f);
            Assert.AreEqual(PlayerStats.MaxStatValue, _stats.Health);

            _stats.ModifyHealth(-500f);
            Assert.AreEqual(0f, _stats.Health);

            _stats.SetHunger(-10f);
            Assert.AreEqual(0f, _stats.Hunger);

            _stats.SetEnergy(101f);
            Assert.AreEqual(PlayerStats.MaxStatValue, _stats.Energy);
        }

        [Test]
        public void Money_AddAndSpendRules()
        {
            _stats.SetMoney(500);
            _stats.AddMoney(250);
            Assert.AreEqual(750, _stats.Money);

            _stats.AddMoney(-100);
            Assert.AreEqual(750, _stats.Money, "Negative AddMoney must be ignored.");

            Assert.IsTrue(_stats.TrySpendMoney(750));
            Assert.AreEqual(0, _stats.Money);

            Assert.IsFalse(_stats.TrySpendMoney(1), "Cannot spend money the player does not have.");
            Assert.AreEqual(0, _stats.Money);
        }

        [Test]
        public void Money_NeverGoesNegative()
        {
            _stats.SetMoney(-999);
            Assert.AreEqual(0, _stats.Money);
        }

        [Test]
        public void SaveDataMapping_RoundTripsThroughStats()
        {
            SaveData data = SaveData.CreateNew("Player", ProfessionType.ShopOwner);
            data.money = 9000;
            data.health = 55f;

            _stats.ApplySaveData(data);
            Assert.AreEqual(ProfessionType.ShopOwner, _stats.Profession);
            Assert.AreEqual(9000, _stats.Money);
            Assert.AreEqual(55f, _stats.Health);

            _stats.ModifyHealth(-5f);
            _stats.WriteToSaveData(data);
            Assert.AreEqual(50f, data.health);
        }
    }
}
