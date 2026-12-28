using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// Marks where the player arrives in an area. Registers itself with
    /// AreaManager so travel can place the player without hard-coded
    /// positions in code.
    /// </summary>
    public class AreaSpawnPoint : MonoBehaviour
    {
        [SerializeField] private CityAreaId areaId = CityAreaId.Maninagar;

        public CityAreaId AreaId { get { return areaId; } }

        public void Configure(CityAreaId id)
        {
            areaId = id;
        }

        private void Start()
        {
            if (AreaManager.Instance != null)
            {
                AreaManager.Instance.RegisterSpawnPoint(areaId, transform.position, transform.eulerAngles.y);
            }
        }
    }
}
