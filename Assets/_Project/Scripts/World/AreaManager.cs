using System;
using System.Collections.Generic;
using AhmedabadLife.Core;
using AhmedabadLife.Save;
using AhmedabadLife.Scenes;
using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// Tracks which Ahmedabad area the player is in and handles travel
    /// requests. Built areas load additively through SceneLoader; planned
    /// areas are refused with a clear reason until their scene exists.
    /// </summary>
    public class AreaManager : SingletonMonoBehaviour<AreaManager>
    {
        private readonly Dictionary<CityAreaId, Vector3> _spawnPositions =
            new Dictionary<CityAreaId, Vector3>();
        private readonly Dictionary<CityAreaId, float> _spawnYaws =
            new Dictionary<CityAreaId, float>();

        public CityAreaDefinition CurrentArea { get; private set; }

        public event Action<CityAreaDefinition> AreaChanged;
        /// <summary>(requested area, human-readable reason) when travel is refused.</summary>
        public event Action<CityAreaDefinition, string> TravelRefused;

        protected override void OnSingletonAwake()
        {
            CurrentArea = CityAreaCatalog.FirstArea; // Nikol
        }

        public void RegisterSpawnPoint(CityAreaId areaId, Vector3 position, float yaw)
        {
            _spawnPositions[areaId] = position;
            _spawnYaws[areaId] = yaw;
        }

        public bool TryGetSpawn(CityAreaId areaId, out Vector3 position, out float yaw)
        {
            CityAreaDefinition definition = CityAreaCatalog.Find(areaId);
            if (_spawnPositions.TryGetValue(areaId, out position))
            {
                yaw = _spawnYaws.TryGetValue(areaId, out float registeredYaw) ? registeredYaw : 0f;
                return true;
            }

            position = definition != null ? definition.spawnPosition : Vector3.zero;
            yaw = definition != null ? definition.spawnYaw : 0f;
            return definition != null;
        }

        /// <summary>
        /// Requests travel to an area. Returns false (and fires TravelRefused)
        /// for planned areas that are not built yet.
        /// </summary>
        public bool RequestTravel(CityAreaId areaId)
        {
            CityAreaDefinition target = CityAreaCatalog.Find(areaId);
            if (target == null)
            {
                TravelRefused?.Invoke(null, "Unknown area.");
                return false;
            }

            if (!target.isBuilt)
            {
                TravelRefused?.Invoke(target,
                    target.displayName + " is not built yet. It will arrive in a later phase.");
                return false;
            }

            if (CurrentArea != null && CurrentArea.id == target.id)
            {
                return true; // Already here.
            }

            if (SceneLoader.Instance != null && target.sceneName != SceneNames.GameAhmedabad)
            {
                if (CurrentArea != null && CurrentArea.sceneName != SceneNames.GameAhmedabad)
                {
                    SceneLoader.Instance.UnloadArea(CurrentArea.sceneName);
                }

                SceneLoader.Instance.LoadAreaAdditive(target.sceneName);
            }

            CurrentArea = target;
            AreaChanged?.Invoke(target);
            return true;
        }

        public void ApplySaveData(SaveData data)
        {
            if (data == null)
            {
                return;
            }

            CityAreaDefinition saved = CityAreaCatalog.Find((CityAreaId)data.currentAreaId);
            CurrentArea = saved != null && saved.isBuilt ? saved : CityAreaCatalog.FirstArea;
        }

        public void WriteToSaveData(SaveData data)
        {
            if (data == null || CurrentArea == null)
            {
                return;
            }

            data.currentAreaId = (int)CurrentArea.id;
        }
    }
}
