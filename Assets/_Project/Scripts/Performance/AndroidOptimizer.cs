
using AhmedabadLife.Core;
using AhmedabadLife.Settings;
using UnityEngine;

namespace AhmedabadLife.Performance
{
    /// <summary>
    /// Android performance foundation: keeps the screen awake during play,
    /// picks a sensible first-launch quality from device memory, applies
    /// the resolution scale, and logs device info in development builds.
    /// Frame rate and quality level themselves live in SettingsManager.
    /// </summary>
    public class AndroidOptimizer : SingletonMonoBehaviour<AndroidOptimizer>
    {
        private float _appliedResolutionScale = -1f;

        protected override void OnSingletonAwake()
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            if (SettingsManager.Instance != null && SettingsManager.Instance.IsFirstLaunch)
            {
                int suggested = SuggestedQualityLevel();
                SettingsManager.Instance.UpdateSettings(settings =>
                {
                    settings.qualityLevel = suggested;
                    settings.resolutionScale = ResolutionScaleForQuality(suggested);
                });
            }

            ApplyResolutionScale();

            if (Debug.isDebugBuild)
            {
                Debug.Log("[AndroidOptimizer] Device: " + SystemInfo.deviceModel
                          + " | RAM: " + SystemInfo.systemMemorySize + " MB"
                          + " | GPU: " + SystemInfo.graphicsDeviceName
                          + " | Quality: " + QualitySettings.names[QualitySettings.GetQualityLevel()]);
            }
        }

        private void Start()
        {
            if (SettingsManager.Instance != null)
            {
                SettingsManager.Instance.SettingsChanged += OnSettingsChanged;
            }
        }

        protected override void OnDestroy()
        {
            if (SettingsManager.Instance != null)
            {
                SettingsManager.Instance.SettingsChanged -= OnSettingsChanged;
            }

            base.OnDestroy();
        }

        /// <summary>Quality index suggested from device RAM, clamped to available levels.</summary>
        public static int SuggestedQualityLevel()
        {
            int memoryMb = SystemInfo.systemMemorySize;
            int suggested;
            if (memoryMb < 3000)
            {
                suggested = 0;
            }
            else if (memoryMb < 6000)
            {
                suggested = 1;
            }
            else if (memoryMb < 8000)
            {
                suggested = 2;
            }
            else
            {
                suggested = 3;
            }

            return Mathf.Clamp(suggested, 0, QualitySettings.names.Length - 1);
        }

        public static float ResolutionScaleForQuality(int qualityLevel)
        {
            if (qualityLevel <= 0)
            {
                return 0.7f;
            }

            if (qualityLevel == 1)
            {
                return 0.85f;
            }

            return 1f;
        }

        private void OnSettingsChanged(GameSettings settings)
        {
            ApplyResolutionScale();
        }

        private void ApplyResolutionScale()
        {
            if (Application.isEditor || SettingsManager.Instance == null)
            {
                return;
            }

            float scale = SettingsManager.Instance.Settings.resolutionScale;
            if (Mathf.Approximately(scale, _appliedResolutionScale))
            {
                return;
            }

            _appliedResolutionScale = scale;
            Resolution native = Screen.currentResolution;
            int width = Mathf.Max(640, Mathf.RoundToInt(native.width * scale));
            int height = Mathf.Max(360, Mathf.RoundToInt(native.height * scale));
            Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow);
        }
    }
}
