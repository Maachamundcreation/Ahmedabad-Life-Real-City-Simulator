using System.Collections.Generic;
using AhmedabadLife.UI;
using AhmedabadLife.Vehicles;
using AhmedabadLife.World;
using UnityEngine;

namespace AhmedabadLife.Areas.Nikol
{
    /// <summary>
    /// Builds the whole Nikol area procedurally at runtime from primitives
    /// and shared materials — no external assets, zero budget, stylized
    /// look, Android-friendly counts (a few hundred renderers, 4 real
    /// point lights, everything else emissive). Deterministic designed
    /// layout (see NikolLayout): main road north-south, three east-west
    /// cross roads/intersections, shops on the east side, homes and
    /// apartment blocks in the blocks, parking bays, sidewalks,
    /// streetlights, trees, bus stop, boundary walls, drivable vehicles,
    /// and the job board / food stall / bed interactables.
    /// Other Ahmedabad areas will reuse this pattern with their own
    /// layout + builder; nothing here is Maninagar-specific.
    /// </summary>
    public class NikolAreaBuilder : MonoBehaviour
    {
        private static readonly Color GroundColor = new Color(0.45f, 0.52f, 0.34f);
        private static readonly Color RoadColor = new Color(0.16f, 0.16f, 0.18f);
        private static readonly Color ParkingColor = new Color(0.22f, 0.22f, 0.25f);
        private static readonly Color SidewalkColor = new Color(0.62f, 0.60f, 0.57f);
        private static readonly Color MarkingColor = new Color(0.95f, 0.93f, 0.85f);
        private static readonly Color RoofColor = new Color(0.42f, 0.30f, 0.24f);
        private static readonly Color TrunkColor = new Color(0.36f, 0.24f, 0.14f);
        private static readonly Color LeafColor = new Color(0.18f, 0.48f, 0.22f);
        private static readonly Color LeafColor2 = new Color(0.24f, 0.58f, 0.26f);
        private static readonly Color PoleColor = new Color(0.30f, 0.32f, 0.36f);

        private static readonly Color[] BuildingPalette =
        {
            new Color(0.92f, 0.80f, 0.62f), // sand
            new Color(0.88f, 0.62f, 0.48f), // terracotta light
            new Color(0.72f, 0.82f, 0.88f), // pale blue
            new Color(0.94f, 0.88f, 0.78f), // cream
            new Color(0.80f, 0.70f, 0.86f), // pale violet
            new Color(0.66f, 0.84f, 0.70f), // pale green
            new Color(0.95f, 0.72f, 0.55f), // peach
            new Color(0.85f, 0.85f, 0.88f)  // light grey
        };

        private ProceduralMaterialCache _materials;
        private readonly List<Light> _nightLights = new List<Light>();
        private bool _built;
        private bool _subscribed;

        public int BuiltObjectCount { get; private set; }

        private void Awake()
        {
            Build();
        }

        private void Start()
        {
            if (GameClock.Instance != null)
            {
                GameClock.Instance.TimeOfDayChanged += OnTimeOfDayChanged;
                _subscribed = true;
                OnTimeOfDayChanged(GameClock.Instance.TimeOfDay01);
            }
        }

        private void OnDestroy()
        {
            if (_subscribed && GameClock.Instance != null)
            {
                GameClock.Instance.TimeOfDayChanged -= OnTimeOfDayChanged;
            }
        }

        private void OnTimeOfDayChanged(float timeOfDay01)
        {
            float hour = timeOfDay01 * 24f;
            bool night = hour < 6f || hour >= 18.5f;
            if (_materials != null)
            {
                _materials.SetNightMode(night);
            }

            for (int i = 0; i < _nightLights.Count; i++)
            {
                if (_nightLights[i] != null)
                {
                    _nightLights[i].enabled = night;
                }
            }
        }

        /// <summary>Idempotent: safe if called again or if children already exist.</summary>
        public void Build()
        {
            if (_built || transform.childCount > 0)
            {
                _built = true;
                return;
            }

            _built = true;
            _materials = new ProceduralMaterialCache();

            Transform roads = Group("Roads");
            Transform buildings = Group("Buildings");
            Transform shops = Group("Shops");
            Transform props = Group("Props");
            Transform vehicles = Group("Vehicles");
            Transform interactables = Group("Interactables");

            BuildGroundAndRoads(roads);
            BuildShops(shops);
            BuildResidential(buildings);
            BuildProps(props);
            BuildVehicles(vehicles);
            BuildInteractables(interactables);
            BuildBoundary(props);
            BuildSpawnPoint();

            BuiltObjectCount = CountDescendants(transform);
            Debug.Log("[NikolAreaBuilder] Nikol built procedurally: "
                      + BuiltObjectCount + " objects, shared materials, "
                      + _nightLights.Count + " real night lights.");
        }

        // ------------------------------------------------------------ roads

        private void BuildGroundAndRoads(Transform parent)
        {
            // Base ground (grass/dirt) with collision, top at y = 0.
            Box(parent, "Ground", new Vector3(0f, -0.25f, 0f),
                new Vector3(NikolLayout.AreaHalfWidth * 2f + 20f, 0.5f,
                    NikolLayout.AreaHalfLength * 2f + 20f), GroundColor, true);

            // Main road, north-south.
            Box(parent, "MainRoad", new Vector3(0f, -0.01f, 0f),
                new Vector3(NikolLayout.MainRoadHalfWidth * 2f, 0.1f,
                    NikolLayout.AreaHalfLength * 2f), RoadColor, true);

            // Cross roads east-west, in two segments each so their tops do
            // not z-fight with the main road at intersections.
            foreach (float z in NikolLayout.CrossRoadZ)
            {
                float halfWidth = Mathf.Abs(z) < 0.1f
                    ? NikolLayout.CrossRoadHalfWidth
                    : NikolLayout.InternalRoadHalfWidth;
                float segmentLength = NikolLayout.AreaHalfWidth - NikolLayout.MainRoadHalfWidth;
                float segmentCentreX = NikolLayout.MainRoadHalfWidth + segmentLength * 0.5f;
                Box(parent, "CrossRoad_East", new Vector3(segmentCentreX, -0.01f, z),
                    new Vector3(segmentLength, 0.1f, halfWidth * 2f), RoadColor, true);
                Box(parent, "CrossRoad_West", new Vector3(-segmentCentreX, -0.01f, z),
                    new Vector3(segmentLength, 0.1f, halfWidth * 2f), RoadColor, true);
            }

            // Parking strips + sidewalks along the main road, segmented to
            // leave gaps at the intersections.
            float[][] sidewalkSegments =
            {
                new[] { -82f, -50f }, new[] { -40f, -6f },
                new[] { 6f, 40f }, new[] { 50f, 82f }
            };
            foreach (float[] segment in sidewalkSegments)
            {
                float length = segment[1] - segment[0];
                float centreZ = (segment[0] + segment[1]) * 0.5f;
                foreach (float side in new[] { -1f, 1f })
                {
                    Box(parent, "ParkingStrip", new Vector3(side * 8.5f, 0f, centreZ),
                        new Vector3(3f, 0.09f, length), ParkingColor, true);
                    Box(parent, "Sidewalk", new Vector3(side * 11.25f, 0.04f, centreZ),
                        new Vector3(2.5f, 0.24f, length), SidewalkColor, true);
                }
            }

            BuildRoadMarkings(parent);
            BuildParkingBayLines(parent);
        }

        private void BuildRoadMarkings(Transform parent)
        {
            // Main road centre dashes + lane lines.
            for (float z = -78f; z <= 78f; z += 8f)
            {
                if (NearIntersection(z))
                {
                    continue;
                }

                Marking(parent, new Vector3(0f, 0.06f, z), new Vector3(0.28f, 0.02f, 3.2f));
            }

            foreach (float side in new[] { -1f, 1f })
            {
                foreach (float[] segment in new[]
                         {
                             new[] { -82f, -50f }, new[] { -40f, -6f },
                             new[] { 6f, 40f }, new[] { 50f, 82f }
                         })
                {
                    float length = segment[1] - segment[0];
                    Marking(parent, new Vector3(side * 6.6f, 0.06f, (segment[0] + segment[1]) * 0.5f),
                        new Vector3(0.22f, 0.02f, length));
                }
            }

            // Cross road centre dashes.
            foreach (float z in NikolLayout.CrossRoadZ)
            {
                for (float x = -66f; x <= 66f; x += 14f)
                {
                    if (Mathf.Abs(x) < 10f)
                    {
                        continue;
                    }

                    Marking(parent, new Vector3(x, 0.06f, z), new Vector3(3.2f, 0.02f, 0.28f));
                }
            }

            // Zebra crossings over the main road at each intersection.
            foreach (float crossingZ in new[] { -7.5f, 7.5f, -52f, 52f })
            {
                for (int i = 0; i < 5; i++)
                {
                    float x = -5.2f + i * 2.6f;
                    Marking(parent, new Vector3(x, 0.06f, crossingZ),
                        new Vector3(1.5f, 0.02f, 3.4f));
                }
            }
        }

        private static bool NearIntersection(float z)
        {
            return Mathf.Abs(z) < 8f || Mathf.Abs(Mathf.Abs(z) - 45f) < 7f;
        }

        private void BuildParkingBayLines(Transform parent)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                for (float z = -38f; z <= 38f; z += 6.5f)
                {
                    if (NearIntersection(z))
                    {
                        continue;
                    }

                    Marking(parent, new Vector3(side * 8.5f, 0.06f, z),
                        new Vector3(3f, 0.02f, 0.18f));
                }
            }
        }

        private void Marking(Transform parent, Vector3 position, Vector3 size)
        {
            Box(parent, "RoadMarking", position, size, MarkingColor, false);
        }

        // ------------------------------------------------------------ shops

        private void BuildShops(Transform parent)
        {
            // East side of the main road, facing west (-X) onto the sidewalk.
            BuildShop(parent, "TeaStall", "CHAI STALL", new Color(0.95f, 0.55f, 0.15f), -27f, 5.5f);
            BuildShop(parent, "GroceryStore", "GROCERY", new Color(0.20f, 0.65f, 0.35f), -14f, 6.5f);
            BuildShop(parent, "Restaurant", "RESTAURANT", new Color(0.85f, 0.30f, 0.25f), 14f, 7f);
            BuildShop(parent, "GeneralStore", "GENERAL STORE", new Color(0.25f, 0.45f, 0.85f), 27f, 6.5f);
            BuildShop(parent, "ShoppingComplex", "NIKOL SHOPPING", new Color(0.55f, 0.35f, 0.75f), 62f, 11f);
            BuildShop(parent, "Bakery", "BAKERY", new Color(0.90f, 0.70f, 0.30f), -62f, 6f);
        }

        private void BuildShop(Transform parent, string name, string sign,
            Color accent, float centreZ, float height)
        {
            GameObject shop = new GameObject(name);
            shop.transform.SetParent(parent, false);
            shop.transform.position = new Vector3(19f, 0f, centreZ);

            Color wall = BuildingPalette[Mathf.Abs(name.GetHashCode()) % BuildingPalette.Length];
            Box(shop.transform, "ShopBody", new Vector3(0f, height * 0.5f, 0f),
                new Vector3(10f, height, 12f), wall, true);
            Box(shop.transform, "ShopRoof", new Vector3(0f, height + 0.25f, 0f),
                new Vector3(10.6f, 0.5f, 12.6f), RoofColor, false);
            // Glass front + shutter lines facing the road.
            BoxMaterial(shop.transform, "ShopGlass", new Vector3(-5.06f, 1.5f, 0f),
                new Vector3(0.12f, 2.6f, 9f), _materials.WindowMaterial, false);
            // Sign board + text.
            Box(shop.transform, "SignBoard", new Vector3(-5.25f, height - 0.7f, 0f),
                new Vector3(0.3f, 1.3f, 10f), accent, false);
            SignText(shop.transform, sign, new Vector3(-5.45f, height - 0.7f, 0f), -90f, 0.55f);
            // Awning over the footpath.
            GameObject awning = Box(shop.transform, "Awning", new Vector3(-6.1f, 3.1f, 0f),
                new Vector3(2.4f, 0.12f, 10f), accent, false);
            awning.transform.rotation = Quaternion.Euler(0f, 0f, 14f);
            // Upper windows.
            AddWindows(shop.transform, -1f, 5f, 12f, height, 3.6f);
        }

        // ------------------------------------------------------- residential

        private void BuildResidential(Transform parent)
        {
            // (x, z, height) — designed blocks avoiding roads and shops.
            float[][] plots =
            {
                // West side, facing east (+X)
                new[] { -19f, -62f, 9f }, new[] { -19f, -27f, 7f },
                new[] { -19f, -14f, 12f }, new[] { -19f, 14f, 8f },
                new[] { -19f, 27f, 14f }, new[] { -19f, 62f, 10f },
                new[] { -34f, -62f, 15f }, new[] { -34f, -27f, 10f },
                new[] { -34f, -14f, 8f }, new[] { -34f, 14f, 16f },
                new[] { -34f, 27f, 9f }, new[] { -34f, 62f, 13f },
                new[] { -52f, -62f, 12f }, new[] { -52f, -14f, 17f },
                new[] { -52f, 27f, 11f }, new[] { -52f, 62f, 15f },
                // East side behind the shops, facing west (-X)
                new[] { 34f, -62f, 14f }, new[] { 34f, -27f, 9f },
                new[] { 34f, -14f, 16f }, new[] { 34f, 14f, 10f },
                new[] { 34f, 27f, 13f }, new[] { 34f, 62f, 17f },
                new[] { 52f, -62f, 11f }, new[] { 52f, -27f, 15f },
                new[] { 52f, 14f, 12f }, new[] { 52f, 62f, 16f }
            };

            for (int i = 0; i < plots.Length; i++)
            {
                float x = plots[i][0];
                float z = plots[i][1];
                float height = plots[i][2];
                float facing = x < 0f ? 1f : -1f;
                Color wall = BuildingPalette[i % BuildingPalette.Length];
                string kind = height >= 12f ? "Apartment" : "House";
                BuildResidentialBuilding(parent, kind + "_" + (i + 1),
                    new Vector3(x, 0f, z), height, wall, facing, i);
            }
        }

        private void BuildResidentialBuilding(Transform parent, string name,
            Vector3 position, float height, Color wall, float facing, int index)
        {
            GameObject building = new GameObject(name);
            building.transform.SetParent(parent, false);
            building.transform.position = position;

            Box(building.transform, "Body", new Vector3(0f, height * 0.5f, 0f),
                new Vector3(12f, height, 12f), wall, true);
            Box(building.transform, "RoofSlab", new Vector3(0f, height + 0.25f, 0f),
                new Vector3(12.6f, 0.5f, 12.6f), RoofColor, false);
            // Entrance door facing the road.
            Box(building.transform, "Door", new Vector3(facing * 6.06f, 1.15f, 0f),
                new Vector3(0.12f, 2.3f, 1.4f), new Color(0.30f, 0.18f, 0.10f), false);
            AddWindows(building.transform, facing, 6f, 12f, height, 2.2f);

            // Balcony slabs on taller blocks.
            if (height >= 12f)
            {
                for (int floor = 1; floor <= 2; floor++)
                {
                    Box(building.transform, "Balcony",
                        new Vector3(facing * 6.7f, floor * 3.4f, 0f),
                        new Vector3(1.4f, 0.18f, 7f), SidewalkColor, false);
                }
            }

            // Rooftop water tank on every third building (very Ahmedabad).
            if (index % 3 == 0)
            {
                Cylinder(building.transform, "WaterTank",
                    new Vector3(-2.5f, height + 1.3f, -2.5f),
                    new Vector3(2.2f, 1.6f, 2.2f), new Color(0.12f, 0.12f, 0.14f), false);
            }
        }

        /// <summary>Window grid on the road-facing wall only (renderer budget).</summary>
        private void AddWindows(Transform building, float facing, float halfDepth,
            float width, float height, float firstRowY)
        {
            int rows = Mathf.Clamp(Mathf.FloorToInt((height - firstRowY) / 3.2f) + 1, 1, 3);
            for (int row = 0; row < rows; row++)
            {
                float y = firstRowY + row * 3.2f;
                if (y > height - 0.8f)
                {
                    break;
                }

                foreach (float zOffset in new[] { -width * 0.28f, width * 0.28f })
                {
                    BoxMaterial(building, "Window",
                        new Vector3(facing * (halfDepth + 0.06f), y, zOffset),
                        new Vector3(0.12f, 1.25f, 1.5f), _materials.WindowMaterial, false);
                }
            }
        }

        // ------------------------------------------------------------- props

        private void BuildProps(Transform parent)
        {
            BuildStreetLights(parent);
            BuildTrees(parent);
            BuildStreetFurniture(parent);
            BuildWelcomeArch(parent);
        }

        private void BuildStreetLights(Transform parent)
        {
            // 12 lamp posts; only the 4 intersection ones carry real lights.
            foreach (float side in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -60f, -30f, 30f, 60f })
                {
                    StreetLight(parent, new Vector3(side * 10.2f, 0f, z), -side, false);
                }
            }

            StreetLight(parent, new Vector3(-10.2f, 0f, -7f), 1f, true);
            StreetLight(parent, new Vector3(10.2f, 0f, 7f), -1f, true);
            StreetLight(parent, new Vector3(-10.2f, 0f, 52f), 1f, true);
            StreetLight(parent, new Vector3(10.2f, 0f, -52f), -1f, true);
        }

        private void StreetLight(Transform parent, Vector3 position, float armDirection, bool realLight)
        {
            GameObject lamp = new GameObject("StreetLight");
            lamp.transform.SetParent(parent, false);
            lamp.transform.position = position;

            Cylinder(lamp.transform, "Pole", new Vector3(0f, 3f, 0f),
                new Vector3(0.22f, 6f, 0.22f), PoleColor, true);
            Box(lamp.transform, "Arm", new Vector3(armDirection * 1.1f, 5.95f, 0f),
                new Vector3(2.4f, 0.16f, 0.16f), PoleColor, false);
            BoxMaterial(lamp.transform, "LampHead", new Vector3(armDirection * 2.2f, 5.85f, 0f),
                new Vector3(0.9f, 0.18f, 0.45f), _materials.LampMaterial, false);

            if (realLight)
            {
                GameObject lightObject = new GameObject("NightLight");
                lightObject.transform.SetParent(lamp.transform, false);
                lightObject.transform.localPosition = new Vector3(armDirection * 2.2f, 5.6f, 0f);
                Light point = lightObject.AddComponent<Light>();
                point.type = LightType.Point;
                point.range = 20f;
                point.intensity = 25f;
                point.color = new Color(1f, 0.82f, 0.5f);
                point.shadows = LightShadows.None;
                point.enabled = false; // switched on at night
                _nightLights.Add(point);
            }
        }

        private void BuildTrees(Transform parent)
        {
            int placed = 0;
            // Along the main-road sidewalks.
            foreach (float side in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -70f, -55f, -35f, -18f, 18f, 35f, 55f, 70f })
                {
                    Tree(parent, new Vector3(side * 12.2f, 0f, z), placed);
                    placed++;
                }
            }

            // Along the central cross road.
            foreach (float x in new[] { -58f, -42f, -26f, 26f, 42f, 58f })
            {
                Tree(parent, new Vector3(x, 0f, 7.5f), placed);
                placed++;
                Tree(parent, new Vector3(x, 0f, -7.5f), placed);
                placed++;
            }
            // Total: 16 + 12 = 28 trees (NikolLayout.PlannedTrees).
        }

        private void Tree(Transform parent, Vector3 position, int index)
        {
            GameObject tree = new GameObject("Tree");
            tree.transform.SetParent(parent, false);
            tree.transform.position = position;

            Cylinder(tree.transform, "Trunk", new Vector3(0f, 1.1f, 0f),
                new Vector3(0.4f, 2.2f, 0.4f), TrunkColor, true);
            Color leaf = index % 2 == 0 ? LeafColor : LeafColor2;
            Sphere(tree.transform, "Foliage", new Vector3(0f, 3.4f, 0f),
                new Vector3(2.6f, 2.8f, 2.6f), leaf);
        }

        private void BuildStreetFurniture(Transform parent)
        {
            // Benches + dustbins on the east sidewalk near the shops.
            foreach (float z in new[] { -32f, -8f, 8f, 32f, 56f, -56f })
            {
                Box(parent, "Bench", new Vector3(11.8f, 0.45f, z),
                    new Vector3(0.7f, 0.18f, 2.2f), new Color(0.45f, 0.30f, 0.16f), true);
                Box(parent, "BenchBack", new Vector3(12.15f, 0.85f, z),
                    new Vector3(0.14f, 0.7f, 2.2f), new Color(0.45f, 0.30f, 0.16f), false);
                Cylinder(parent, "Dustbin", new Vector3(11.6f, 0.5f, z + 1.8f),
                    new Vector3(0.65f, 1f, 0.65f), new Color(0.15f, 0.45f, 0.30f), true);
            }

            // Bus stop shelter on the east sidewalk.
            GameObject busStop = new GameObject("BusStop");
            busStop.transform.SetParent(parent, false);
            busStop.transform.position = new Vector3(11.4f, 0f, 38f);
            Box(busStop.transform, "BusStopRoof", new Vector3(0f, 2.7f, 0f),
                new Vector3(2.2f, 0.15f, 5f), new Color(0.20f, 0.45f, 0.75f), false);
            Box(busStop.transform, "BusStopBack", new Vector3(1f, 1.3f, 0f),
                new Vector3(0.12f, 2.6f, 5f), SidewalkColor, true);
            Box(busStop.transform, "BusStopBench", new Vector3(0.5f, 0.55f, 0f),
                new Vector3(0.6f, 0.15f, 4.4f), new Color(0.45f, 0.30f, 0.16f), true);
            SignText(busStop.transform, "BUS STOP", new Vector3(-0.4f, 3.15f, 0f), -90f, 0.4f);
        }

        private void BuildWelcomeArch(Transform parent)
        {
            // "NIKOL" gateway over the main road at the south entrance.
            foreach (float side in new[] { -1f, 1f })
            {
                Box(parent, "ArchPillar", new Vector3(side * 8.2f, 3.5f, -70f),
                    new Vector3(1.2f, 7f, 1.2f), new Color(0.85f, 0.45f, 0.20f), true);
            }

            Box(parent, "ArchBoard", new Vector3(0f, 7.4f, -70f),
                new Vector3(17.6f, 1.8f, 0.5f), new Color(0.13f, 0.45f, 0.38f), false);
            SignText(parent, "NIKOL", new Vector3(0f, 7.4f, -70.35f), 180f, 1.1f);
        }

        // ---------------------------------------------------------- vehicles

        private void BuildVehicles(Transform parent)
        {
            // Parked in the bays; all four are drivable.
            VehicleFactory.CreateCar(parent, _materials, "Car",
                new Vector3(8.5f, 0.45f, -18f), 0f, new Color(0.85f, 0.22f, 0.20f));
            VehicleFactory.CreateAutoRickshaw(parent, _materials, "Auto Rickshaw",
                new Vector3(-8.5f, 0.4f, 14f), 180f);
            VehicleFactory.CreateCar(parent, _materials, "Car",
                new Vector3(8.5f, 0.45f, 30f), 0f, new Color(0.25f, 0.45f, 0.90f));
            VehicleFactory.CreateAutoRickshaw(parent, _materials, "Auto Rickshaw",
                new Vector3(8.5f, 0.4f, -58f), 0f);
        }

        // ------------------------------------------------------ interactables

        private void BuildInteractables(Transform parent)
        {
            // Job board on the east sidewalk between tea stall and grocery.
            GameObject jobBoard = new GameObject("JobBoard");
            jobBoard.transform.SetParent(parent, false);
            jobBoard.transform.position = new Vector3(12.4f, 0f, -20.5f);
            Box(jobBoard.transform, "Board", new Vector3(0f, 1.5f, 0f),
                new Vector3(0.25f, 1.8f, 2.4f), new Color(0.15f, 0.35f, 0.85f), true);
            Box(jobBoard.transform, "PostL", new Vector3(0f, 0.5f, -1f),
                new Vector3(0.18f, 1f, 0.18f), PoleColor, false);
            Box(jobBoard.transform, "PostR", new Vector3(0f, 0.5f, 1f),
                new Vector3(0.18f, 1f, 0.18f), PoleColor, false);
            SignText(jobBoard.transform, "JOB BOARD", new Vector3(-0.2f, 1.9f, 0f), -90f, 0.34f);
            jobBoard.AddComponent<JobBoardInteractable>();

            // Food stall counter in front of the tea stall.
            GameObject foodStall = new GameObject("FoodStall");
            foodStall.transform.SetParent(parent, false);
            foodStall.transform.position = new Vector3(12.5f, 0f, -27f);
            Box(foodStall.transform, "Counter", new Vector3(0f, 0.65f, 0f),
                new Vector3(1.1f, 1.3f, 3.2f), new Color(0.95f, 0.50f, 0.12f), true);
            Box(foodStall.transform, "StallCanopy", new Vector3(0f, 2.5f, 0f),
                new Vector3(1.8f, 0.12f, 3.8f), new Color(0.85f, 0.30f, 0.25f), false);
            SignText(foodStall.transform, "FOOD STALL", new Vector3(-0.65f, 1.75f, 0f), -90f, 0.32f);
            FoodStallInteractable stall = foodStall.AddComponent<FoodStallInteractable>();
            stall.Configure("Nikol Food Stall", 60, 45f);

            // Bed at the entrance of a west-side home.
            GameObject bed = new GameObject("Bed");
            bed.transform.SetParent(parent, false);
            bed.transform.position = new Vector3(-12.6f, 0f, -27f);
            Box(bed.transform, "BedFrame", new Vector3(0f, 0.35f, 0f),
                new Vector3(1.5f, 0.5f, 2.6f), new Color(0.40f, 0.26f, 0.14f), true);
            Box(bed.transform, "Mattress", new Vector3(0f, 0.68f, 0f),
                new Vector3(1.35f, 0.22f, 2.45f), new Color(0.25f, 0.55f, 0.85f), false);
            Box(bed.transform, "Pillow", new Vector3(0f, 0.85f, -0.95f),
                new Vector3(1f, 0.18f, 0.55f), Color.white, false);
            SignText(bed.transform, "BED - SLEEP", new Vector3(0.85f, 1.6f, 0f), 90f, 0.32f);
            bed.AddComponent<BedInteractable>();
        }

        // ---------------------------------------------------------- boundary

        private void BuildBoundary(Transform parent)
        {
            // Low compound walls around the playable area so the player and
            // vehicles cannot fall off the world. Gaps are visual only at
            // the south arch (wall still blocks driving out for now).
            Color wall = new Color(0.70f, 0.62f, 0.52f);
            float w = NikolLayout.AreaHalfWidth;
            float l = NikolLayout.AreaHalfLength;
            Box(parent, "BoundaryNorth", new Vector3(0f, 0.6f, l),
                new Vector3(w * 2f, 1.2f, 0.6f), wall, true);
            Box(parent, "BoundarySouth", new Vector3(0f, 0.6f, -l),
                new Vector3(w * 2f, 1.2f, 0.6f), wall, true);
            Box(parent, "BoundaryEast", new Vector3(w, 0.6f, 0f),
                new Vector3(0.6f, 1.2f, l * 2f), wall, true);
            Box(parent, "BoundaryWest", new Vector3(-w, 0.6f, 0f),
                new Vector3(0.6f, 1.2f, l * 2f), wall, true);
        }

        private void BuildSpawnPoint()
        {
            GameObject spawn = new GameObject("Spawn_Nikol");
            spawn.transform.SetParent(transform, false);
            spawn.transform.position = NikolLayout.PlayerSpawn;
            spawn.transform.rotation = Quaternion.Euler(0f, NikolLayout.PlayerSpawnYaw, 0f);
            AreaSpawnPoint spawnPoint = spawn.AddComponent<AreaSpawnPoint>();
            spawnPoint.Configure(CityAreaId.Nikol);
        }

        // ----------------------------------------------------------- helpers

        private Transform Group(string name)
        {
            GameObject group = new GameObject(name);
            group.transform.SetParent(transform, false);
            return group.transform;
        }

        private GameObject Box(Transform parent, string name, Vector3 position,
            Vector3 size, Color color, bool collider)
        {
            return BoxMaterial(parent, name, position, size, _materials.Get(color), collider);
        }

        private GameObject BoxMaterial(Transform parent, string name, Vector3 position,
            Vector3 size, Material material, bool collider)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = size;
            box.GetComponent<Renderer>().sharedMaterial = material;
            box.isStatic = true;
            if (!collider)
            {
                Object.Destroy(box.GetComponent<BoxCollider>());
            }

            return box;
        }

        private GameObject Cylinder(Transform parent, string name, Vector3 position,
            Vector3 size, Color color, bool collider)
        {
            GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cylinder.name = name;
            cylinder.transform.SetParent(parent, false);
            cylinder.transform.localPosition = position;
            // Unity cylinder is 2 m tall with radius 0.5 by default.
            cylinder.transform.localScale = new Vector3(size.x, size.y * 0.5f, size.z);
            cylinder.GetComponent<Renderer>().sharedMaterial = _materials.Get(color);
            cylinder.isStatic = true;
            if (!collider)
            {
                Object.Destroy(cylinder.GetComponent<CapsuleCollider>());
            }

            return cylinder;
        }

        private void Sphere(Transform parent, string name, Vector3 position,
            Vector3 size, Color color)
        {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = name;
            sphere.transform.SetParent(parent, false);
            sphere.transform.localPosition = position;
            sphere.transform.localScale = size;
            sphere.GetComponent<Renderer>().sharedMaterial = _materials.Get(color);
            sphere.isStatic = true;
            Object.Destroy(sphere.GetComponent<SphereCollider>());
        }

        /// <summary>Floating sign text with the built-in font; safe if font is null.</summary>
        private void SignText(Transform parent, string text, Vector3 localPosition,
            float yawDegrees, float characterSize)
        {
            GameObject labelObject = new GameObject("Sign_" + text);
            labelObject.transform.SetParent(parent, false);
            labelObject.transform.localPosition = localPosition;
            labelObject.transform.localRotation = Quaternion.Euler(0f, yawDegrees, 0f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            Font font = UiFactory.GetFont();
            if (font != null)
            {
                label.font = font;
                MeshRenderer renderer = labelObject.GetComponent<MeshRenderer>();
                if (renderer != null && font.material != null)
                {
                    renderer.sharedMaterial = font.material;
                }
            }

            label.text = text;
            label.fontSize = 64;
            label.characterSize = characterSize;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = Color.white;
        }

        private static int CountDescendants(Transform root)
        {
            int count = 0;
            foreach (Transform child in root)
            {
                count += 1 + CountDescendants(child);
            }

            return count;
        }
    }
}
