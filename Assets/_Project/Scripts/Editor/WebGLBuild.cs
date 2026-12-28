using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AhmedabadLife.Editor
{
    /// <summary>
    /// CI entry point for the GitHub Pages WebGL build.
    /// Called by GameCI unity-builder via:
    ///   buildMethod: AhmedabadLife.Editor.WebGLBuild.BuildWebGL
    ///   customParameters: -buildOutput build/WebGL
    /// Generates the scenes (they are not committed), assigns a URP asset,
    /// applies WebGL player settings suitable for GitHub Pages, and builds.
    /// Exits non-zero in batch mode when the build fails so CI reports it.
    /// </summary>
    public static class WebGLBuild
    {
        private const string DefaultOutputPath = "build/WebGL";
        private const string SettingsFolder = "Assets/_Project/Settings";
        private const string UrpAssetPath = SettingsFolder + "/AhmedabadLife_URP.asset";
        private const string UrpRendererPath = SettingsFolder + "/AhmedabadLife_URP_Renderer.asset";

        private static readonly string[] ScenePaths =
        {
            "Assets/_Project/Scenes/Bootstrap.unity",
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/Game_Ahmedabad.unity"
        };

        public static void BuildWebGL()
        {
            try
            {
                string outputPath = ResolveOutputPath();
                Debug.Log("[WebGLBuild] Output path: " + outputPath);

                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(
                        BuildTargetGroup.WebGL, BuildTarget.WebGL))
                {
                    Fail("Could not switch active build target to WebGL. "
                         + "Is the WebGL Build Support module installed in the CI image?");
                    return;
                }

                ApplyPlayerSettings();
                EnsureUrpAssetAssigned();
                ProjectSetup.CreateAllScenesForBuild();

                foreach (string scenePath in ScenePaths)
                {
                    if (!File.Exists(scenePath))
                    {
                        Fail("Scene was not generated: " + scenePath);
                        return;
                    }
                }

                if (Directory.Exists(outputPath))
                {
                    Directory.Delete(outputPath, true);
                }

                Directory.CreateDirectory(outputPath);

                BuildPlayerOptions options = new BuildPlayerOptions
                {
                    scenes = ScenePaths,
                    locationPathName = outputPath,
                    targetGroup = BuildTargetGroup.WebGL,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;
                Debug.Log("[WebGLBuild] Result: " + summary.result
                          + " | size: " + summary.totalSize + " bytes"
                          + " | time: " + summary.totalTime
                          + " | errors: " + summary.totalErrors
                          + " | warnings: " + summary.totalWarnings);

                if (summary.result != BuildResult.Succeeded)
                {
                    Fail("WebGL build did not succeed: " + summary.result);
                    return;
                }

                string indexPath = Path.Combine(outputPath, "index.html");
                if (!File.Exists(indexPath))
                {
                    Fail("Build succeeded but index.html is missing at " + indexPath);
                    return;
                }

                Debug.Log("[WebGLBuild] WebGL build succeeded: " + indexPath);
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(0);
                }
            }
            catch (Exception exception)
            {
                Fail("WebGL build threw an exception: " + exception);
            }
        }

        private static void ApplyPlayerSettings()
        {
            PlayerSettings.companyName = "Maachamundcreation";
            PlayerSettings.productName = "Ahmedabad Life: Real City Simulator";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.runInBackground = true;

            // The game code uses the legacy Input API (touch + keyboard
            // fallback), so Active Input Handling must include it.
            PlayerSettings.activeInputHandler = ActiveInputHandler.Both;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            // GitHub Pages cannot send Content-Encoding headers, so Unity's
            // pre-compressed files need the JavaScript decompression
            // fallback (.unityweb). Gzip + fallback keeps the download
            // small for mobile data while still loading on Pages.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.nameFilesAsHashes = false;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;

            AssetDatabase.SaveAssets();
        }

        private static void EnsureUrpAssetAssigned()
        {
            EnsureFolder(SettingsFolder);

            UniversalRendererData rendererData =
                AssetDatabase.LoadAssetAtPath<UniversalRendererData>(UrpRendererPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, UrpRendererPath);
            }

            UniversalRenderPipelineAsset urpAsset =
                AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpAssetPath);
            if (urpAsset == null)
            {
                urpAsset = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                AssetDatabase.CreateAsset(urpAsset, UrpAssetPath);
            }

            // Wire the renderer into the pipeline asset (the renderer list
            // has no public setter, so use SerializedObject).
            SerializedObject serialized = new SerializedObject(urpAsset);
            SerializedProperty rendererList = serialized.FindProperty("m_RendererDataList");
            if (rendererList != null)
            {
                rendererList.arraySize = 1;
                rendererList.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
                SerializedProperty defaultRenderer = serialized.FindProperty("m_DefaultRendererIndex");
                if (defaultRenderer != null)
                {
                    defaultRenderer.intValue = 0;
                }

                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            // Mobile-friendly defaults; in-game quality settings can lower
            // these further at runtime.
            urpAsset.renderScale = 1.0f;
            urpAsset.msaaSampleCount = 2;
            urpAsset.supportsHDR = false;
            urpAsset.shadowDistance = 60f;
            EditorUtility.SetDirty(urpAsset);

            GraphicsSettings.defaultRenderPipeline = urpAsset;

            int currentQuality = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urpAsset;
            }

            QualitySettings.SetQualityLevel(currentQuality, false);
            AssetDatabase.SaveAssets();
            Debug.Log("[WebGLBuild] URP asset assigned: " + UrpAssetPath);
        }

        private static string ResolveOutputPath()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-buildOutput" || args[i] == "-customBuildPath")
                {
                    return args[i + 1];
                }
            }

            string fromEnvironment = Environment.GetEnvironmentVariable("BUILD_PATH");
            if (!string.IsNullOrEmpty(fromEnvironment))
            {
                return fromEnvironment;
            }

            return DefaultOutputPath;
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folderPath).Replace('\\', '/');
            string folderName = Path.GetFileName(folderPath);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, folderName);
        }

        private static void Fail(string message)
        {
            Debug.LogError("[WebGLBuild] " + message);
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(1);
            }
            else
            {
                throw new InvalidOperationException(message);
            }
        }
    }
}
