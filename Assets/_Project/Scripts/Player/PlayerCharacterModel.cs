using AhmedabadLife.World;
using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// Procedural stylized human character built from primitives at runtime
    /// (zero budget, no external assets). ~1.75 m tall, pivots at shoulders,
    /// elbows, hips, knees and neck so PlayerCharacterAnimator can pose it.
    /// All parts share materials from ProceduralMaterialCache and have no
    /// colliders — the CharacterController on the player root is the only
    /// collider, so Nikol building collision is unchanged. Vehicle
    /// enter/exit hides every child renderer, which covers this model.
    /// </summary>
    public class PlayerCharacterModel : MonoBehaviour
    {
        // Joint pivots the animator rotates.
        public Transform Hips { get; private set; }
        public Transform Torso { get; private set; }
        public Transform Head { get; private set; }
        public Transform LeftShoulder { get; private set; }
        public Transform RightShoulder { get; private set; }
        public Transform LeftElbow { get; private set; }
        public Transform RightElbow { get; private set; }
        public Transform LeftHip { get; private set; }
        public Transform RightHip { get; private set; }
        public Transform LeftKnee { get; private set; }
        public Transform RightKnee { get; private set; }

        public bool IsBuilt { get; private set; }

        private ProceduralMaterialCache _materials;

        // Stylized palette: warm skin, teal shirt, indigo jeans, orange
        // backpack and shoes — readable against Nikol's streets.
        private static readonly Color Skin = new Color(0.62f, 0.42f, 0.28f);
        private static readonly Color Hair = new Color(0.10f, 0.07f, 0.05f);
        private static readonly Color Shirt = new Color(0.05f, 0.55f, 0.52f);
        private static readonly Color Jeans = new Color(0.16f, 0.22f, 0.45f);
        private static readonly Color Accent = new Color(0.98f, 0.55f, 0.14f);
        private static readonly Color Dark = new Color(0.08f, 0.08f, 0.10f);
        private static readonly Color White = new Color(0.95f, 0.95f, 0.95f);

        private void Awake()
        {
            EnsureBuilt();
        }

        public void EnsureBuilt()
        {
            if (IsBuilt)
            {
                return;
            }

            IsBuilt = true;
            _materials = new ProceduralMaterialCache();

            // Remove the old placeholder capsule if a scene still has one,
            // so there is exactly ONE player visual.
            Transform placeholder = transform.parent != null
                ? transform.parent.Find("Body_Placeholder")
                : null;
            if (placeholder != null)
            {
                Destroy(placeholder.gameObject);
            }

            Build();
        }

        private void Build()
        {
            Hips = Joint(transform, "Hips", new Vector3(0f, 0.94f, 0f));
            // Pelvis / jeans top.
            Part(Hips, PrimitiveType.Capsule, "Pelvis", new Vector3(0f, 0.02f, 0f),
                new Vector3(0.34f, 0.14f, 0.24f), Jeans);

            Torso = Joint(Hips, "Torso", new Vector3(0f, 0.10f, 0f));
            Part(Torso, PrimitiveType.Capsule, "Chest", new Vector3(0f, 0.22f, 0f),
                new Vector3(0.40f, 0.26f, 0.26f), Shirt);
            // Shirt stripe + backpack for a friendly, readable silhouette.
            Part(Torso, PrimitiveType.Capsule, "ShirtStripe", new Vector3(0f, 0.30f, 0.005f),
                new Vector3(0.41f, 0.05f, 0.27f), White);
            Part(Torso, PrimitiveType.Cube, "Backpack", new Vector3(0f, 0.24f, -0.20f),
                new Vector3(0.30f, 0.38f, 0.14f), Accent);
            Part(Torso, PrimitiveType.Cube, "BackpackPocket", new Vector3(0f, 0.16f, -0.285f),
                new Vector3(0.20f, 0.18f, 0.04f), Shirt);

            Head = Joint(Torso, "Head", new Vector3(0f, 0.52f, 0f));
            Part(Head, PrimitiveType.Capsule, "Neck", new Vector3(0f, -0.03f, 0f),
                new Vector3(0.11f, 0.06f, 0.11f), Skin);
            Part(Head, PrimitiveType.Sphere, "Face", new Vector3(0f, 0.13f, 0f),
                new Vector3(0.27f, 0.30f, 0.27f), Skin);
            // Hair cap: flattened sphere sitting high and slightly back.
            Part(Head, PrimitiveType.Sphere, "Hair", new Vector3(0f, 0.20f, -0.025f),
                new Vector3(0.29f, 0.24f, 0.29f), Hair);
            // Simple friendly face (front is +Z).
            Part(Head, PrimitiveType.Sphere, "EyeLeft", new Vector3(-0.055f, 0.15f, 0.125f),
                new Vector3(0.035f, 0.045f, 0.02f), Dark);
            Part(Head, PrimitiveType.Sphere, "EyeRight", new Vector3(0.055f, 0.15f, 0.125f),
                new Vector3(0.035f, 0.045f, 0.02f), Dark);
            Part(Head, PrimitiveType.Sphere, "Nose", new Vector3(0f, 0.10f, 0.14f),
                new Vector3(0.04f, 0.05f, 0.04f), Skin);
            Part(Head, PrimitiveType.Sphere, "EarLeft", new Vector3(-0.14f, 0.13f, 0f),
                new Vector3(0.04f, 0.07f, 0.05f), Skin);
            Part(Head, PrimitiveType.Sphere, "EarRight", new Vector3(0.14f, 0.13f, 0f),
                new Vector3(0.04f, 0.07f, 0.05f), Skin);

            LeftShoulder = BuildArm(Torso, "Left", -1f, out Transform leftElbow);
            RightShoulder = BuildArm(Torso, "Right", 1f, out Transform rightElbow);
            LeftElbow = leftElbow;
            RightElbow = rightElbow;

            LeftHip = BuildLeg(Hips, "Left", -1f, out Transform leftKnee);
            RightHip = BuildLeg(Hips, "Right", 1f, out Transform rightKnee);
            LeftKnee = leftKnee;
            RightKnee = rightKnee;
        }

        private Transform BuildArm(Transform parent, string side, float sign, out Transform elbow)
        {
            Transform shoulder = Joint(parent, side + "Shoulder",
                new Vector3(sign * 0.24f, 0.42f, 0f));
            // Sleeve ball + upper arm (shirt), forearm + hand (skin).
            Part(shoulder, PrimitiveType.Sphere, side + "Sleeve", Vector3.zero,
                new Vector3(0.15f, 0.15f, 0.15f), Shirt);
            Part(shoulder, PrimitiveType.Capsule, side + "UpperArm",
                new Vector3(sign * 0.02f, -0.15f, 0f), new Vector3(0.11f, 0.15f, 0.11f), Shirt);

            elbow = Joint(shoulder, side + "Elbow", new Vector3(sign * 0.03f, -0.30f, 0f));
            Part(elbow, PrimitiveType.Capsule, side + "Forearm",
                new Vector3(0f, -0.13f, 0f), new Vector3(0.095f, 0.13f, 0.095f), Skin);
            Part(elbow, PrimitiveType.Sphere, side + "Hand",
                new Vector3(0f, -0.29f, 0f), new Vector3(0.09f, 0.11f, 0.09f), Skin);
            return shoulder;
        }

        private Transform BuildLeg(Transform parent, string side, float sign, out Transform knee)
        {
            Transform hip = Joint(parent, side + "Hip",
                new Vector3(sign * 0.11f, -0.04f, 0f));
            Part(hip, PrimitiveType.Capsule, side + "Thigh",
                new Vector3(0f, -0.20f, 0f), new Vector3(0.15f, 0.20f, 0.15f), Jeans);

            knee = Joint(hip, side + "Knee", new Vector3(0f, -0.42f, 0f));
            Part(knee, PrimitiveType.Capsule, side + "Shin",
                new Vector3(0f, -0.19f, 0f), new Vector3(0.12f, 0.19f, 0.12f), Jeans);
            // Shoe pointing forward (+Z).
            Part(knee, PrimitiveType.Cube, side + "Shoe",
                new Vector3(0f, -0.42f, 0.05f), new Vector3(0.13f, 0.09f, 0.27f), Accent);
            Part(knee, PrimitiveType.Cube, side + "Sole",
                new Vector3(0f, -0.465f, 0.05f), new Vector3(0.14f, 0.03f, 0.28f), White);
            return hip;
        }

        private static Transform Joint(Transform parent, string name, Vector3 localPosition)
        {
            GameObject joint = new GameObject(name);
            joint.transform.SetParent(parent, false);
            joint.transform.localPosition = localPosition;
            return joint.transform;
        }

        private void Part(Transform parent, PrimitiveType type, string name,
            Vector3 localPosition, Vector3 localScale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;

            Collider collider = part.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = _materials.Get(color);
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
        }
    }
}
