using System.Collections.Generic;
using AhmedabadLife.World;
using UnityEngine;

namespace AhmedabadLife.Vehicles
{
    /// <summary>
    /// Builds simple stylized vehicles (car, auto rickshaw) from primitives
    /// with shared materials — no external assets, zero budget. Every
    /// vehicle gets a Rigidbody, body collider, VehicleController and
    /// VehicleInteractable, so any of them can be driven.
    /// Forward is +Z, matching VehicleController.
    /// </summary>
    public static class VehicleFactory
    {
        private static readonly Color TyreColor = new Color(0.08f, 0.08f, 0.09f);
        private static readonly Color GlassColor = new Color(0.15f, 0.25f, 0.38f);
        private static readonly Color ChromeColor = new Color(0.75f, 0.78f, 0.82f);

        public static VehicleController CreateCar(Transform parent, ProceduralMaterialCache materials,
            string name, Vector3 position, float yawDegrees, Color bodyColor)
        {
            GameObject root = CreateRoot(parent, name, position, yawDegrees);
            List<Transform> wheels = new List<Transform>();

            // Lower body + cabin + bonnet slope block.
            AddBox(root.transform, materials, "Body", new Vector3(0f, 0.55f, 0f),
                new Vector3(1.8f, 0.65f, 4.2f), bodyColor, true);
            AddBox(root.transform, materials, "Cabin", new Vector3(0f, 1.12f, -0.25f),
                new Vector3(1.65f, 0.6f, 2.1f), GlassColor, false);
            AddBox(root.transform, materials, "Roof", new Vector3(0f, 1.46f, -0.25f),
                new Vector3(1.7f, 0.08f, 2.0f), bodyColor, false);
            AddBox(root.transform, materials, "FrontBumper", new Vector3(0f, 0.38f, 2.12f),
                new Vector3(1.85f, 0.3f, 0.15f), ChromeColor, false);
            AddBox(root.transform, materials, "RearBumper", new Vector3(0f, 0.38f, -2.12f),
                new Vector3(1.85f, 0.3f, 0.15f), ChromeColor, false);

            // Headlights / tail lights (emissive, cheap).
            Material headlight = materials.GetEmissive(new Color(1f, 0.95f, 0.75f), 0.8f);
            Material tail = materials.GetEmissive(new Color(0.9f, 0.15f, 0.12f), 0.6f);
            AddBoxMaterial(root.transform, "HeadlightL", new Vector3(-0.6f, 0.68f, 2.11f),
                new Vector3(0.42f, 0.2f, 0.06f), headlight);
            AddBoxMaterial(root.transform, "HeadlightR", new Vector3(0.6f, 0.68f, 2.11f),
                new Vector3(0.42f, 0.2f, 0.06f), headlight);
            AddBoxMaterial(root.transform, "TailL", new Vector3(-0.6f, 0.68f, -2.11f),
                new Vector3(0.42f, 0.18f, 0.06f), tail);
            AddBoxMaterial(root.transform, "TailR", new Vector3(0.6f, 0.68f, -2.11f),
                new Vector3(0.42f, 0.18f, 0.06f), tail);

            wheels.Add(AddWheel(root.transform, materials, new Vector3(-0.85f, 0.36f, 1.35f), 0.72f));
            wheels.Add(AddWheel(root.transform, materials, new Vector3(0.85f, 0.36f, 1.35f), 0.72f));
            wheels.Add(AddWheel(root.transform, materials, new Vector3(-0.85f, 0.36f, -1.35f), 0.72f));
            wheels.Add(AddWheel(root.transform, materials, new Vector3(0.85f, 0.36f, -1.35f), 0.72f));

            return FinishVehicle(root, name, 16f, wheels);
        }

        public static VehicleController CreateAutoRickshaw(Transform parent, ProceduralMaterialCache materials,
            string name, Vector3 position, float yawDegrees)
        {
            Color autoGreen = new Color(0.10f, 0.55f, 0.28f);
            Color autoYellow = new Color(0.98f, 0.78f, 0.12f);
            GameObject root = CreateRoot(parent, name, position, yawDegrees);
            List<Transform> wheels = new List<Transform>();

            // Rear passenger tub, front cowl, canopy roof on thin pillars.
            AddBox(root.transform, materials, "Body", new Vector3(0f, 0.62f, -0.35f),
                new Vector3(1.45f, 0.85f, 1.9f), autoGreen, true);
            AddBox(root.transform, materials, "FrontCowl", new Vector3(0f, 0.72f, 0.95f),
                new Vector3(1.05f, 0.95f, 0.55f), autoYellow, true);
            AddBox(root.transform, materials, "Windshield", new Vector3(0f, 1.32f, 0.82f),
                new Vector3(1.0f, 0.55f, 0.06f), GlassColor, false);
            AddBox(root.transform, materials, "Canopy", new Vector3(0f, 1.78f, -0.25f),
                new Vector3(1.5f, 0.1f, 2.2f), autoGreen, false);
            AddBox(root.transform, materials, "Seat", new Vector3(0f, 0.95f, -0.75f),
                new Vector3(1.25f, 0.18f, 0.7f), new Color(0.35f, 0.20f, 0.12f), false);
            AddBox(root.transform, materials, "PillarL", new Vector3(-0.68f, 1.4f, -1.25f),
                new Vector3(0.07f, 0.75f, 0.07f), ChromeColor, false);
            AddBox(root.transform, materials, "PillarR", new Vector3(0.68f, 1.4f, -1.25f),
                new Vector3(0.07f, 0.75f, 0.07f), ChromeColor, false);

            Material headlight = materials.GetEmissive(new Color(1f, 0.95f, 0.75f), 0.8f);
            AddBoxMaterial(root.transform, "Headlight", new Vector3(0f, 0.85f, 1.24f),
                new Vector3(0.34f, 0.24f, 0.06f), headlight);

            wheels.Add(AddWheel(root.transform, materials, new Vector3(0f, 0.30f, 1.15f), 0.60f));
            wheels.Add(AddWheel(root.transform, materials, new Vector3(-0.72f, 0.32f, -0.95f), 0.64f));
            wheels.Add(AddWheel(root.transform, materials, new Vector3(0.72f, 0.32f, -0.95f), 0.64f));

            return FinishVehicle(root, name, 12f, wheels);
        }

        private static GameObject CreateRoot(Transform parent, string name, Vector3 position, float yawDegrees)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);
            return root;
        }

        private static VehicleController FinishVehicle(GameObject root, string name,
            float topSpeed, List<Transform> wheels)
        {
            Rigidbody body = root.AddComponent<Rigidbody>();
            body.mass = 900f;
            VehicleController controller = root.AddComponent<VehicleController>();
            controller.Configure(name, topSpeed, wheels.ToArray());
            root.AddComponent<VehicleInteractable>();
            return controller;
        }

        private static Transform AddWheel(Transform parent, ProceduralMaterialCache materials,
            Vector3 localPosition, float diameter)
        {
            // Pivot spins on X; the cylinder child is rotated so its axis is X.
            GameObject pivot = new GameObject("Wheel");
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = localPosition;

            GameObject tyre = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tyre.name = "Tyre";
            tyre.transform.SetParent(pivot.transform, false);
            tyre.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            tyre.transform.localScale = new Vector3(diameter, 0.16f, diameter);
            tyre.GetComponent<Renderer>().sharedMaterial = materials.Get(TyreColor);
            Object.Destroy(tyre.GetComponent<CapsuleCollider>());

            GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hub.name = "Hub";
            hub.transform.SetParent(pivot.transform, false);
            hub.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            hub.transform.localScale = new Vector3(diameter * 0.45f, 0.17f, diameter * 0.45f);
            hub.GetComponent<Renderer>().sharedMaterial = materials.Get(ChromeColor);
            Object.Destroy(hub.GetComponent<CapsuleCollider>());

            return pivot.transform;
        }

        private static void AddBox(Transform parent, ProceduralMaterialCache materials, string name,
            Vector3 localPosition, Vector3 size, Color color, bool collider)
        {
            AddBoxMaterial(parent, name, localPosition, size, materials.Get(color), collider);
        }

        private static void AddBoxMaterial(Transform parent, string name,
            Vector3 localPosition, Vector3 size, Material material)
        {
            AddBoxMaterial(parent, name, localPosition, size, material, false);
        }

        private static void AddBoxMaterial(Transform parent, string name,
            Vector3 localPosition, Vector3 size, Material material, bool collider)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = localPosition;
            box.transform.localScale = size;
            box.GetComponent<Renderer>().sharedMaterial = material;
            if (!collider)
            {
                Object.Destroy(box.GetComponent<BoxCollider>());
            }
        }
    }
}
