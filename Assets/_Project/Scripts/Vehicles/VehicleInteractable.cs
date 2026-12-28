using AhmedabadLife.Player;
using UnityEngine;

namespace AhmedabadLife.Vehicles
{
    /// <summary>
    /// Walk up to a parked vehicle and press Use to drive it. Sits on the
    /// same GameObject as VehicleController, whose body collider is what
    /// PlayerInteractor raycasts against.
    /// </summary>
    [RequireComponent(typeof(VehicleController))]
    public class VehicleInteractable : MonoBehaviour, IInteractable
    {
        private VehicleController _vehicle;

        public string Prompt
        {
            get
            {
                string name = _vehicle != null ? _vehicle.DisplayName : "Vehicle";
                return "Use: Drive " + name;
            }
        }

        private void Awake()
        {
            _vehicle = GetComponent<VehicleController>();
        }

        public void Interact(GameObject interactor)
        {
            if (_vehicle == null)
            {
                _vehicle = GetComponent<VehicleController>();
            }

            PlayerController player = interactor != null
                ? interactor.GetComponent<PlayerController>()
                : null;
            if (player != null && _vehicle != null)
            {
                _vehicle.Enter(player);
            }
        }
    }
}
