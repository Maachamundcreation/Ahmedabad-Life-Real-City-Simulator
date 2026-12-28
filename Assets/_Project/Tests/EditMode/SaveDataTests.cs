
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
        public void JsonRoundTrip_PreservesVersion2Fields()
        {
            SaveData original = SaveData.CreateNew("Harsh", ProfessionType.DeliveryRider);
            original.clockDay = 5;
            original.clockMinutesOfDay = 13.5f * 60f;
            original.activeJobId = "food_delivery_run";
            original.activeJobElapsedMinutes = 45f;
            original.completedJobs = 7;
            original.totalEarnedFromJobs = 4200;
            original.currentAreaId = 6; // Nikol

            SaveData restored = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(original));

            Assert.AreEqual(5, restored.clockDay);
            Assert.AreEqual(810f, restored.clockMinutesOfDay, 0.01f);
            Assert.AreEqual("food_delivery_run", restored.activeJobId);
            Assert.AreEqual(45f, restored.activeJobElapsedMinutes, 0.01f);
            Assert.AreEqual(7, restored.completedJobs);
            Assert.AreEqual(4200, restored.totalEarnedFromJobs);
            Assert.AreEqual(6, restored.currentAreaId);
        }

        [Test]
        public void OldVersion1Save_LoadsWithDefaults()
        {
            string oldJson = "{\"version\":1,\"playerName\":\"Harsh\",\"professionId\":3,"
                             + "\"money\":750,\"health\":90,\"hunger\":80,\"energy\":70}";
            SaveData restored = JsonUtility.FromJson<SaveData>(oldJson);
            Assert.IsNotNull(restored);
            restored.Normalize();

            Assert.IsTrue(restored.IsValid());
            Assert.AreEqual(SaveData.CurrentVersion, restored.version);
            Assert.AreEqual(750, restored.money);
            Assert.AreEqual(1, restored.clockDay);
            Assert.AreEqual(480f, restored.clockMinutesOfDay, 0.01f);
            Assert.AreEqual(string.Empty, restored.activeJobId);
            Assert.AreEqual(0, restored.completedJobs);
        }

        [Test]
        public void Normalize_RepairsBrokenValues()
        {
            SaveData data = SaveData.CreateNew("Player", ProfessionType.Unemployed);
            data.clockDay = -3;
            data.clockMinutesOfDay = 99999f;
            data.completedJobs = -1;
            data.totalEarnedFromJobs = -50;
            data.Normalize();

            Assert.AreEqual(1, data.clockDay);
            Assert.AreEqual(480f, data.clockMinutesOfDay, 0.01f);
            Assert.AreEqual(0, data.completedJobs);
            Assert.AreEqual(0, data.totalEarnedFromJobs);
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
