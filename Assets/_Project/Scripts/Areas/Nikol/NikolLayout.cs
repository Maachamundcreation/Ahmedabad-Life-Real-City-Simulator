using UnityEngine;

namespace AhmedabadLife.Areas.Nikol
{
    /// <summary>
    /// Designed (deterministic) layout constants for the Nikol area.
    /// Coordinate plan, metres, origin at the main intersection:
    /// - Main road runs north-south along Z at x = 0 (14 m wide).
    /// - Cross roads run east-west at z = -45, 0 and +45.
    /// - Shops line the east side of the main road; homes and apartment
    ///   blocks fill the blocks behind them and on the west side.
    /// Other Ahmedabad areas will get their own layout class reusing the
    /// same builder pattern.
    /// </summary>
    public static class NikolLayout
    {
        public const float AreaHalfWidth = 72f;   // x: -72 .. +72
        public const float AreaHalfLength = 82f;  // z: -82 .. +82
        public const float MainRoadHalfWidth = 7f;
        public const float CrossRoadHalfWidth = 5f;
        public const float InternalRoadHalfWidth = 4f;

        /// <summary>East sidewalk of the main road, near the tea stall.</summary>
        public static readonly Vector3 PlayerSpawn = new Vector3(11f, 0.2f, -28f);
        public const float PlayerSpawnYaw = 0f; // facing north, up the main road

        public static readonly float[] CrossRoadZ = { -45f, 0f, 45f };

        // Counts the builder is designed to produce (asserted in tests so
        // the area cannot silently shrink to an empty placeholder).
        public const int PlannedIntersections = 3;
        public const int PlannedShops = 6;
        public const int PlannedResidentialBuildings = 26;
        public const int PlannedVehicles = 4;
        public const int PlannedStreetLights = 12;
        public const int PlannedTrees = 28;
    }
}
