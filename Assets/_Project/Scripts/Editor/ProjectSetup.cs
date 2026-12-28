
using System.Collections.Generic;
using System.IO;
using AhmedabadLife.Core;
using AhmedabadLife.Input;
using AhmedabadLife.Player;
using AhmedabadLife.Scenes;
using AhmedabadLife.UI;
using AhmedabadLife.World;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AhmedabadLife.Editor
{
    /// <summary>
    /// One-click project setup, run by the cloud build / editor phase
    /// (the owner works phone-only and never runs this). Creates the three
    /// scenes with the correct objects/components and registers them in
    /// Build Settings in order: Bootstrap, MainMenu, Game_Ahmedabad.
    /// Menu: Ahmedabad Life > Setup > ...
    /// </summary>
    public static class ProjectSetup
    {
        private const string ScenesFolder = "Assets/_Project/Scenes";

        [MenuItem("Ahmedabad Life/Setup/Create All Scenes")]
        public static void CreateAllScenes()
        {
            if (!EditorUtility.DisplayDialog("Create All Scenes",
                    "This creates Bootstrap, MainMenu and Game_Ahmedabad scenes in "
                    + ScenesFolder + " (existing files with those names are overwritten) "
                    + "and adds them to Build Settings. Continue?",
                    "Create", "Cancel"))
            {
                return;
            }

            EnsureFolder(ScenesFolder);
            CreateBootstrapScene();
            CreateMainMenuScene();
            CreateGameScene();
            RegisterScenesInBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Ahmedabad Life",
                "Scenes created and added to Build Settings.\n\n"
                + "Open Assets/_Project/Scenes/Bootstrap.unity and press Play.",
                "OK");
            Debug.Log("[ProjectSetup] Bootstrap, MainMenu and Game_Ahmedabad scenes created.");
        }

        [MenuItem("Ahmedabad Life/Setup/Apply Recommended Player Settings")]
        public static void ApplyRecommendedPlayerSettings()
        {
            PlayerSettings.productName = "Ahmedabad Life";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            AssetDatabase.SaveAssets();
            Debug.Log("[ProjectSetup] Player settings applied: landscape, IL2CPP, ARM64, "
                      + "min API 24, target API automatic. Set your own Company Name and "
                      + "Package Name in Edit > Project Settings > Player before publishing.");
            EditorUtility.DisplayDialog("Ahmedabad Life",
                "Recommended player settings applied.\n\n"
                + "Still to set yourself in Edit > Project Settings > Player:\n"
                + "- Company Name\n"
                + "- Android Package Name (example: com.yourname.ahmedabadlife)",
                "OK");
        }

        [MenuItem("Ahmedabad Life/Setup/Validate Project")]
        public static void ValidateProject()
        {
            List<string> problems = new List<string>();
            string[] expectedScenes = { SceneNames.Bootstrap, SceneNames.MainMenu, SceneNames.GameAhmedabad };

            foreach (string sceneName in expectedScenes)
            {
                string path = ScenePath(sceneName);
                if (!File.Exists(path))
                {
                    problems.Add("Missing scene: " + path + " (run Ahmedabad Life > Setup > Create All Scenes)");
                }
            }

            EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;
            for (int i = 0; i < expectedScenes.Length; i++)
            {
                string expectedPath = ScenePath(expectedScenes[i]);
                if (i >= buildScenes.Length || buildScenes[i].path != expectedPath || !buildScenes[i].enabled)
                {
                    problems.Add("Build Settings entry " + i + " should be enabled scene " + expectedPath);
                }
            }

            string[] expectedScripts =
            {
                "Assets/_Project/Scripts/Core/GameBootstrap.cs",
                "Assets/_Project/Scripts/Core/GameManager.cs",
                "Assets/_Project/Scripts/Scenes/SceneLoader.cs",
                "Assets/_Project/Scripts/Save/SaveSystem.cs",
                "Assets/_Project/Scripts/Settings/SettingsManager.cs",
                "Assets/_Project/Scripts/Input/MobileInputManager.cs",
                "Assets/_Project/Scripts/Player/PlayerController.cs",
                "Assets/_Project/Scripts/Player/PlayerNeeds.cs",
                "Assets/_Project/Scripts/UI/MainMenuController.cs",
                "Assets/_Project/Scripts/UI/HudController.cs",
                "Assets/_Project/Scripts/World/GameClock.cs",
                "Assets/_Project/Scripts/World/DayNightController.cs",
                "Assets/_Project/Scripts/World/AreaManager.cs",
                "Assets/_Project/Scripts/Economy/EconomyManager.cs",
                "Assets/_Project/Scripts/Jobs/JobManager.cs",
                "Assets/_Project/Scripts/Jobs/JobCatalog.cs"
            };

            foreach (string scriptPath in expectedScripts)
            {
                if (AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath) == null)
                {
                    problems.Add("Missing script: " + scriptPath);
                }
            }

            if (problems.Count == 0)
            {
                Debug.Log("[ProjectSetup] Validation passed: scenes, build order and core scripts are present.");
                EditorUtility.DisplayDialog("Ahmedabad Life", "Validation passed. Everything is in place.", "OK");
            }
            else
            {
                string report = string.Join("\n", problems);
                Debug.LogWarning("[ProjectSetup] Validation problems:\n" + report);
                EditorUtility.DisplayDialog("Ahmedabad Life", "Problems found:\n\n" + report, "OK");
            }
        }

        private static string ScenePath(string sceneName)
        {
            return ScenesFolder + "/" + sceneName + ".unity";
        }

        private static void RegisterScenesInBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath(SceneNames.Bootstrap), true),
                new EditorBuildSettingsScene(ScenePath(SceneNames.MainMenu), true),
                new EditorBuildSettingsScene(ScenePath(SceneNames.GameAhmedabad), true)
            };
        }

        private static void CreateBootstrapScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject bootstrap = new GameObject("GameBootstrap");
            bootstrap.AddComponent<GameBootstrap>();

            CreateCamera(new Vector3(0f, 1f, -10f), Quaternion.identity);
            CreateDirectionalLight();

            EditorSceneManager.SaveScene(scene, ScenePath(SceneNames.Bootstrap));
        }

        private static void CreateMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera(new Vector3(0f, 2f, -10f), Quaternion.identity);
            CreateDirectionalLight();
            CreateEventSystem();

            GameObject menu = new GameObject("MainMenu");
            menu.AddComponent<MainMenuView>();
            menu.AddComponent<MainMenuController>();

            EditorSceneManager.SaveScene(scene, ScenePath(SceneNames.MainMenu));
        }

        private static void CreateGameScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Light sun = CreateDirectionalLight();
            DayNightController dayNight = sun.gameObject.AddComponent<DayNightController>();
            dayNight.SetSun(sun);
            CreateEventSystem();
            CreatePlaceholderGroundAndBuildings();
            CreateLifeInteractables();
            CreateAreaSpawnPoint();

            GameObject player = CreatePlayer();
            GameObject cameraObject = CreateCamera(new Vector3(0f, 4f, -7f), Quaternion.Euler(18f, 0f, 0f));
            ThirdPersonCameraController cameraController =
                cameraObject.AddComponent<ThirdPersonCameraController>();
            cameraController.SetTarget(player.transform);

            PlayerController playerController = player.GetComponent<PlayerController>();
            playerController.SetViewCamera(cameraObject.transform);
            player.GetComponent<PlayerInteractor>().SetViewCamera(cameraObject.transform);

            CreateHud();

            EditorSceneManager.SaveScene(scene, ScenePath(SceneNames.GameAhmedabad));
        }

        private static GameObject CreatePlayer()
        {
            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0.1f, 0f);

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.stepOffset = 0.3f;

            player.AddComponent<PlayerStats>();
            player.AddComponent<PlayerNeeds>();
            player.AddComponent<PlayerController>();
            player.AddComponent<PlayerInteractor>();

            // Placeholder body so movement is visible before a real character exists.
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body_Placeholder";
            body.transform.SetParent(player.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);
            Object.DestroyImmediate(body.GetComponent<CapsuleCollider>());

            return player;
        }

        private static void CreatePlaceholderGroundAndBuildings()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground_Placeholder";
            ground.transform.localScale = new Vector3(10f, 1f, 10f); // 100m x 100m test area

            Vector3[] buildingPositions =
            {
                new Vector3(-12f, 0f, 14f), new Vector3(12f, 0f, 18f),
                new Vector3(-16f, 0f, -6f), new Vector3(16f, 0f, -10f),
                new Vector3(0f, 0f, 28f)
            };

            for (int i = 0; i < buildingPositions.Length; i++)
            {
                float height = 6f + i * 2f;
                GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
                building.name = "Building_Placeholder_" + (i + 1);
                building.transform.position = buildingPositions[i] + Vector3.up * (height * 0.5f);
                building.transform.localScale = new Vector3(6f, height, 6f);
            }
        }

        private static void CreateHud()
        {
            GameObject canvas = UiFactory.CreateCanvas("HUD", 0);

            RectTransform safeArea = UiFactory.CreatePanel(canvas.transform, "SafeArea", Color.clear);
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            // Look area first so joystick/buttons drawn after it win touches.
            Image lookArea = UiFactory.CreateImage(safeArea, "TouchLookArea", new Color(0f, 0f, 0f, 0f));
            UiFactory.SetRect(lookArea.rectTransform, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            lookArea.gameObject.AddComponent<TouchLookArea>();

            CreateJoystick(safeArea);
            CreateActionButton(safeArea, "JumpButton", "Jump", MobileButtonAction.Jump, new Vector2(-140f, 140f));
            CreateActionButton(safeArea, "InteractButton", "Use", MobileButtonAction.Interact, new Vector2(-320f, 220f));
            CreateActionButton(safeArea, "RunButton", "Run", MobileButtonAction.Run, new Vector2(-140f, 340f));

            Text prompt = UiFactory.CreateText(safeArea, "InteractPrompt", string.Empty, 44,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(prompt.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(1000f, 70f));

            Button pauseButton = UiFactory.CreateButton(safeArea, "PauseButton", "II", null);
            UiFactory.SetRect((RectTransform)pauseButton.transform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-40f, -40f), new Vector2(90f, 90f));

            GameObject hud = new GameObject("HudController");
            HudController hudController = hud.AddComponent<HudController>();
            hudController.SetPromptText(prompt);
            hudController.SetPauseButton(pauseButton);
        }

        private static void CreateJoystick(Transform parent)
        {
            Image background = UiFactory.CreateImage(parent, "VirtualJoystick",
                new Color(1f, 1f, 1f, 0.18f));
            UiFactory.SetRect(background.rectTransform, Vector2.zero, Vector2.zero,
                new Vector2(0.5f, 0.5f), new Vector2(230f, 230f), new Vector2(280f, 280f));

            Image handle = UiFactory.CreateImage(background.transform, "Handle",
                new Color(1f, 1f, 1f, 0.45f));
            UiFactory.SetRect(handle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(120f, 120f));

            background.gameObject.AddComponent<VirtualJoystick>();
        }

        private static void CreateActionButton(Transform parent, string name, string label,
            MobileButtonAction action, Vector2 offsetFromBottomRight)
        {
            Image image = UiFactory.CreateImage(parent, name, new Color(1f, 1f, 1f, 0.25f));
            UiFactory.SetRect(image.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(0.5f, 0.5f), offsetFromBottomRight, new Vector2(150f, 150f));

            Text labelText = UiFactory.CreateText(image.transform, "Label", label, 36,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(labelText.rectTransform, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            MobileButton button = image.gameObject.AddComponent<MobileButton>();
            button.Action = action;
        }

        private static GameObject CreateCamera(Vector3 position, Quaternion rotation)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = position;
            cameraObject.transform.rotation = rotation;

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.farClipPlane = 500f;
            cameraObject.AddComponent<AudioListener>();
            return cameraObject;
        }

        private static Light CreateDirectionalLight()
        {
            GameObject lightObject = new GameObject("Directional Light");
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            return light;
        }

        /// <summary>
        /// Placeholder life-system objects near spawn: job board, food stall
        /// and bed, as coloured primitives with floating labels. Real
        /// Ahmedabad props replace these in the art phase.
        /// </summary>
        private static void CreateLifeInteractables()
        {
            GameObject jobBoard = CreatePlaceholderBox("JobBoard_Placeholder",
                new Vector3(3f, 1f, 4f), new Vector3(1.8f, 2f, 0.3f),
                "Placeholder_JobBoard", new Color(0.15f, 0.35f, 0.85f));
            jobBoard.AddComponent<JobBoardInteractable>();
            CreateLabel(jobBoard.transform, "JOB BOARD", new Vector3(0f, 1.5f, 0f));

            GameObject foodStall = CreatePlaceholderBox("FoodStall_Placeholder",
                new Vector3(-3f, 1f, 4f), new Vector3(2.2f, 2f, 1.2f),
                "Placeholder_FoodStall", new Color(0.95f, 0.50f, 0.12f));
            FoodStallInteractable stall = foodStall.AddComponent<FoodStallInteractable>();
            stall.Configure("Food Stall", 60, 45f);
            CreateLabel(foodStall.transform, "FOOD STALL", new Vector3(0f, 1.5f, 0f));

            GameObject bed = CreatePlaceholderBox("Bed_Placeholder",
                new Vector3(0f, 0.4f, -4f), new Vector3(1.4f, 0.8f, 2.4f),
                "Placeholder_Bed", new Color(0.20f, 0.70f, 0.35f));
            bed.AddComponent<BedInteractable>();
            CreateLabel(bed.transform, "BED - SLEEP", new Vector3(0f, 1.2f, 0f));
        }

        private static GameObject CreatePlaceholderBox(string name, Vector3 position,
            Vector3 scale, string materialName, Color color)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.position = position;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = GetOrCreateMaterial(materialName, color);
            return box;
        }

        private static void CreateLabel(Transform parent, string text, Vector3 localPosition)
        {
            GameObject labelObject = new GameObject("Label");
            labelObject.transform.SetParent(parent, false);
            labelObject.transform.localPosition = localPosition;
            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.text = text;
            label.fontSize = 64;
            label.characterSize = 0.08f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = Color.white;
        }

        private static Material GetOrCreateMaterial(string materialName, Color color)
        {
            EnsureFolder("Assets/_Project/Materials");
            string path = "Assets/_Project/Materials/" + materialName + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                {
                    shader = Shader.Find("Standard");
                }

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void CreateAreaSpawnPoint()
        {
            GameObject spawn = new GameObject("Spawn_Maninagar");
            spawn.transform.position = new Vector3(0f, 0.1f, 0f);
            AreaSpawnPoint spawnPoint = spawn.AddComponent<AreaSpawnPoint>();
            spawnPoint.Configure(CityAreaId.Maninagar);
        }

        private static void CreateEventSystem()
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private static void EnsureFolder(string folderPath)
        {
            string[] parts = folderPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}
