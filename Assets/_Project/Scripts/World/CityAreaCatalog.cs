using System.Collections.Generic;
using AhmedabadLife.Scenes;
using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// All Ahmedabad areas in build order. Maninagar is the first playable
    /// area (inside the Game_Ahmedabad base scene for now); the rest are
    /// planned additive scenes, clearly marked not built yet.
    /// </summary>
    public static class CityAreaCatalog
    {
        private static readonly CityAreaDefinition[] Areas =
        {
            new CityAreaDefinition(CityAreaId.Maninagar, "Maninagar", "મણિનગર",
                SceneNames.GameAhmedabad, true, new Vector3(0f, 0.1f, 0f), 0f),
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

        public static bool IsKnownId(int value)
        {
            return Find((CityAreaId)value) != null;
        }
    }
}
