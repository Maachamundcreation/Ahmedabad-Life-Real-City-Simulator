
using System.Collections.Generic;
using System.IO;
using AhmedabadLife.Areas.Nikol;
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

            CreateAllScenesForBuild();

            EditorUtility.DisplayDialog("Ahmedabad Life",
                "Scenes created and added to Build Settings.\n\n"
                + "Open Assets/_Project/Scenes/Bootstrap.unity and press Play.",
                "OK");
        }

        /// <summary>
        /// Dialog-free scene creation for CI / batch mode (WebGLBuild).
        /// EditorUtility.DisplayDialog cannot be used in batch mode, so the
        /// cloud build calls this entry point instead of the menu item.
        /// </summary>
        public static void CreateAllScenesForBuild()
        {
            EnsureFolder(ScenesFolder);
            CreateBootstrapScene();
            CreateMainMenuScene();
            CreateGameScene();
            RegisterScenesInBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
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
                "Assets/_Project/Scripts/Jobs/JobCatalog.cs",
                "Assets/_Project/Scripts/Areas/Nikol/NikolAreaBuilder.cs",
                "Assets/_Project/Scripts/Areas/Nikol/NikolLayout.cs",
                "Assets/_Project/Scripts/Vehicles/VehicleController.cs",
                "Assets/_Project/Scripts/Vehicles/VehicleFactory.cs",
                "Assets/_Project/Scripts/UI/MinimapView.cs",
                "Assets/_Project/Scripts/Player/PlayerCharacterModel.cs",
                "Assets/_Project/Scripts/Player/PlayerCharacterAnimator.cs",
                "Assets/_Project/Scripts/Player/LocomotionMath.cs",
                "Assets/_Project/Scripts/Input/VirtualJoystick.cs",
                "Assets/_Project/Scripts/Input/TouchLookArea.cs",
                "Assets/_Project/Scripts/Input/MobileButton.cs",
                "Assets/_Project/Scripts/UI/MobileControlsView.cs"
            };

            CityAreaDefinition firstArea = CityAreaCatalog.FirstArea;
            if (firstArea == null || firstArea.id != CityAreaId.Nikol || !firstArea.isBuilt)
            {
                problems.Add("First playable area must be Nikol (built); check CityAreaCatalog.");
            }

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
            // Nikol, the first playable area, builds itself procedurally at
            // runtime (roads, buildings, shops, vehicles, interactables,
            // spawn point) — no placeholder geometry in the scene.
            GameObject nikol = new GameObject("NikolArea");
            nikol.AddComponent<NikolAreaBuilder>();

            GameObject player = CreatePlayer();
            GameObject cameraObject = CreateCamera(NikolLayout.PlayerSpawn + new Vector3(0f, 4f, -7f), Quaternion.Euler(18f, 0f, 0f));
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
            player.transform.position = NikolLayout.PlayerSpawn;

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.stepOffset = 0.3f;

            player.AddComponent<PlayerStats>();
            player.AddComponent<PlayerNeeds>();
            player.AddComponent<PlayerController>();
            player.AddComponent<PlayerInteractor>();

            // Procedural stylized character (built at runtime from
            // primitives, animated procedurally — no external assets).
            GameObject character = new GameObject("CharacterModel");
            character.transform.SetParent(player.transform, false);
            character.AddComponent<PlayerCharacterModel>();
            character.AddComponent<PlayerCharacterAnimator>();

            return player;
        }

        private static GameObject CreateCamera(Vector3 position, Quaternion rotation)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = position;
            cameraObject.transform.rotation = rotation;
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 60f;
            camera.nearClipPlane = 0.15f;
            camera.farClipPlane = 400f;
            cameraObject.AddComponent<AudioListener>();
            return cameraObject;
        }

        private static Light CreateDirectionalLight()
        {
            GameObject lightObject = new GameObject("Directional Light");
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
            return light;
        }

        private static void CreateHud()
        {
            // HudController builds status, minimap, job panel, pause menu
            // and the mobile controls (floating joystick, RUN/JUMP/USE
            // buttons, look area) in code at runtime.
            GameObject hud = new GameObject("HUD");
            hud.AddComponent<HudController>();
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
