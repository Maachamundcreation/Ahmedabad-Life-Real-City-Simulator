using System.Collections.Generic;
using AhmedabadLife.Scenes;
using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// All Ahmedabad areas in build order. Nikol is the FIRST playable
    /// area (procedurally built inside the Game_Ahmedabad base scene by
    /// NikolAreaBuilder); Maninagar and the rest are planned later areas,
    /// clearly marked not built yet.
    /// </summary>
    public static class CityAreaCatalog
    {
        private static readonly CityAreaDefinition[] Areas =
        {
            new CityAreaDefinition(CityAreaId.Nikol, "Nikol", "નિકોલ",
                SceneNames.GameAhmedabad, true, new Vector3(11f, 0.2f, -28f), 0f),
            new CityAreaDefinition(CityAreaId.Maninagar, "Maninagar", "મણિનગર",
                "Area_Maninagar", false, Vector3.zero, 0f),
            new CityAreaDefinition(CityAreaId.Riverfront, "Sabarmati Riverfront", "સાબરમતી રિવરફ્રન્ટ",
                "Area_Riverfront", false, Vector3.zero, 0f),
            new CityAreaDefinition(CityAreaId.OldCity, "Old City (Pols)", "જૂનું શહેર",
                "Area_OldCity", false, Vector3.zero, 0f),
            new CityAreaDefinition(CityAreaId.SgHighway, "SG Highway", "એસ.જી. હાઇવે",
                "Area_SgHighway", false, Vector3.zero, 0f),
            new CityAreaDefinition(CityAreaId.Vastrapur, "Vastrapur", "વસ્ત્રાપુર",
                "Area_Vastrapur", false, Vector3.zero, 0f),
            new CityAreaDefinition(CityAreaId.Satellite, "Satellite", "સેટેલાઇટ",
                "Area_Satellite", false, Vector3.zero, 0f)
        };

        public static IReadOnlyList<CityAreaDefinition> All
        {
            get { return Areas; }
        }

        public static CityAreaDefinition Find(CityAreaId id)
        {
            foreach (CityAreaDefinition area in Areas)
            {
                if (area.id == id)
                {
                    return area;
                }
            }

            return null;
        }

        /// <summary>First unlocked area every new player starts in: Nikol.</summary>
        public static CityAreaDefinition FirstArea
        {
            get { return Areas[0]; }
        }

        public static bool IsKnownId(int value)
        {
            return Find((CityAreaId)value) != null;
        }
    }
}
