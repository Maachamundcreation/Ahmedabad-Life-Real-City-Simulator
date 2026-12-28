using System;
using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// Data describing one Ahmedabad area. <see cref="isBuilt"/> is false for
    /// planned areas whose scene does not exist yet; AreaManager refuses
    /// travel to them instead of pretending they are ready.
    /// </summary>
    [Serializable]
    public class CityAreaDefinition
    {
        public CityAreaId id;
        public string displayName = string.Empty;
        public string displayNameGujarati = string.Empty;
        public string sceneName = string.Empty;
        public bool isBuilt;
        public Vector3 spawnPosition;
        public float spawnYaw;

        public CityAreaDefinition()
        {
        }

        public CityAreaDefinition(CityAreaId id, string displayName, string displayNameGujarati,
            string sceneName, bool isBuilt, Vector3 spawnPosition, float spawnYaw)
        {
            this.id = id;
            this.displayName = displayName;
            this.displayNameGujarati = displayNameGujarati;
            this.sceneName = sceneName;
            this.isBuilt = isBuilt;
            this.spawnPosition = spawnPosition;
            this.spawnYaw = spawnYaw;
        }
    }
}
