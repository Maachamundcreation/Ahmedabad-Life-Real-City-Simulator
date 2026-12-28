
using AhmedabadLife.Player;
using AhmedabadLife.Save;
using NUnit.Framework;
using UnityEngine;

namespace AhmedabadLife.Tests.EditMode
{
    public class SaveDataTests
    {
        [Test]
        public void JsonRoundTrip_PreservesAllFields()
        {
            SaveData original = SaveData.CreateNew("Harsh", ProfessionType.AutoRickshawDriver);
            original.money = 12345;
            original.health = 72.5f;
            original.hunger = 40f;
            original.energy = 88f;
            original.playerPosition = new SerializableVector3(10f, 0.1f, -25f);
            original.playerYaw = 135f;
            original.playTimeSeconds = 3600.5;

            string json = JsonUtility.ToJson(original);
            SaveData restored = JsonUtility.FromJson<SaveData>(json);

            Assert.IsNotNull(restored);
            Assert.AreEqual(SaveData.CurrentVersion, restored.version);
            Assert.AreEqual("Harsh", restored.playerName);
            Assert.AreEqual(ProfessionType.AutoRickshawDriver, restored.Profession);
            Assert.AreEqual(12345, restored.money);
            Assert.AreEqual(72.5f, restored.health, 0.001f);
            Assert.AreEqual(40f, restored.hunger, 0.001f);
            Assert.AreEqual(88f, restored.energy, 0.001f);
            Assert.AreEqual(10f, restored.playerPosition.x, 0.001f);
            Assert.AreEqual(-25f, restored.playerPosition.z, 0.001f);
            Assert.AreEqual(135f, restored.playerYaw, 0.001f);
            Assert.AreEqual(3600.5, restored.playTimeSeconds, 0.001);
            Assert.IsTrue(restored.IsValid());
        }

        [Test]
        public void CreateNew_BlankNameFallsBackToPlayer()
        {
            SaveData data = SaveData.CreateNew("  ", ProfessionType.Student);
            Assert.AreEqual("Player", data.playerName);
            Assert.AreEqual(ProfessionType.Student, data.Profession);
            Assert.IsFalse(string.IsNullOrEmpty(data.createdUtc));
        }

        [Test]
        public void IsValid_RejectsFutureVersion()
        {
            SaveData data = SaveData.CreateNew("Player", ProfessionType.Unemployed);
            data.version = SaveData.CurrentVersion + 1;
            Assert.IsFalse(data.IsValid());
        }
    }
}
