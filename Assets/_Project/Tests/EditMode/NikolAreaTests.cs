using AhmedabadLife.Areas.Nikol;
using AhmedabadLife.Save;
using AhmedabadLife.World;
using NUnit.Framework;

namespace AhmedabadLife.Tests.EditMode
{
    public class NikolAreaTests
    {
        [Test]
        public void Catalog_NikolIsFirstBuiltArea()
        {
            CityAreaDefinition first = CityAreaCatalog.FirstArea;
            Assert.IsNotNull(first);
            Assert.AreEqual(CityAreaId.Nikol, first.id);
            Assert.AreEqual("Nikol", first.displayName);
            Assert.IsTrue(first.isBuilt, "Nikol must be the built, unlocked first area");
            Assert.AreSame(first, CityAreaCatalog.All[0]);
        }

        [Test]
        public void Catalog_ManinagarIsPlannedLaterNotBuilt()
        {
            CityAreaDefinition maninagar = CityAreaCatalog.Find(CityAreaId.Maninagar);
            Assert.IsNotNull(maninagar);
            Assert.IsFalse(maninagar.isBuilt, "Maninagar is a later area, not first");
        }

        [Test]
        public void Catalog_AllLaterAreasAreNotBuiltYet()
        {
            foreach (CityAreaDefinition area in CityAreaCatalog.All)
            {
                if (area.id != CityAreaId.Nikol)
                {
                    Assert.IsFalse(area.isBuilt, area.displayName + " should be planned only");
                }
            }
        }

        [Test]
        public void SaveMigration_OldManinagarSaveMovesToNikol()
        {
            SaveData old = SaveData.CreateNew("Harsh", AhmedabadLife.Player.ProfessionType.Unemployed);
            old.currentAreaId = 0; // Maninagar in old saves
            old.playerPosition = new SerializableVector3(0f, 0.1f, 0f);

            old.Normalize();

            Assert.AreEqual((int)CityAreaId.Nikol, old.currentAreaId);
            Assert.AreEqual(NikolLayout.PlayerSpawn.x, old.playerPosition.x, 0.01f);
            Assert.AreEqual(NikolLayout.PlayerSpawn.z, old.playerPosition.z, 0.01f);
        }

        [Test]
        public void SaveMigration_NikolSaveIsUntouched()
        {
            SaveData save = SaveData.CreateNew("Harsh", AhmedabadLife.Player.ProfessionType.Unemployed);
            Assert.AreEqual((int)CityAreaId.Nikol, save.currentAreaId);

            save.Normalize();

            Assert.AreEqual((int)CityAreaId.Nikol, save.currentAreaId);
        }

        [Test]
        public void Layout_HasRealCityContentPlanned()
        {
            Assert.GreaterOrEqual(NikolLayout.PlannedIntersections, 2);
            Assert.Greater(NikolLayout.PlannedShops, 0);
            Assert.Greater(NikolLayout.PlannedResidentialBuildings, 10);
            Assert.Greater(NikolLayout.PlannedVehicles, 0);
            Assert.Greater(NikolLayout.PlannedStreetLights, 0);
            Assert.Greater(NikolLayout.PlannedTrees, 0);
            Assert.AreEqual(3, NikolLayout.CrossRoadZ.Length);
        }
    }
}
