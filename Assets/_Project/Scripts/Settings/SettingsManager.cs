
using System;
using System.IO;
using AhmedabadLife.Core;
using UnityEngine;

namespace AhmedabadLife.Settings
{
    /// <summary>
    /// Loads, applies, and persists GameSettings. Other systems react through
    /// the SettingsChanged event instead of polling.
    /// </summary>
    public class SettingsManager : SingletonMonoBehaviour<SettingsManager>
    {
        public GameSettings Settings { get; private set; } = new GameSettings();

        /// <summary>True when no settings file existed yet (first launch).</summary>
        public bool IsFirstLaunch { get; private set; }

        public event Action<GameSettings> SettingsChanged;

        private string SettingsPath
        {
            get { return Path.Combine(Application.persistentDataPath, "settings.json"); }
        }

        protected override void OnSingletonAwake()
        {
            Load();
            Apply();
        }

        public void UpdateSettings(Action<GameSettings> change)
        {
            if (change == null)
            {
                return;
            }

            change(Settings);
            Settings.ClampValues();
            Apply();
            Save();
            SettingsChanged?.Invoke(Settings);
        }

        public void ResetToDefaults()
        {
            Settings = new GameSettings();
            Apply();
            Save();
            SettingsChanged?.Invoke(Settings);
        }

        public void Apply()
        {
            Settings.ClampValues();

            int maxQuality = QualitySettings.names.Length - 1;
            QualitySettings.SetQualityLevel(Mathf.Clamp(Settings.qualityLevel, 0, maxQuality), true);
            Application.targetFrameRate = Settings.targetFrameRate;
            AudioListener.volume = Settings.masterVolume;
        }

        private void Load()
        {
            IsFirstLaunch = !File.Exists(SettingsPath);
            if (IsFirstLaunch)
            {
                Settings = new GameSettings();
                return;
            }

            try
            {
                GameSettings parsed = JsonUtility.FromJson<GameSettings>(File.ReadAllText(SettingsPath));
                Settings = parsed ?? new GameSettings();
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[SettingsManager] Settings file unreadable, using defaults: " + exception.Message);
                Settings = new GameSettings();
            }

            Settings.ClampValues();
        }

        private void Save()
        {
            try
            {
                File.WriteAllText(SettingsPath, JsonUtility.ToJson(Settings, true));
                IsFirstLaunch = false;
            }
            catch (Exception exception)
            {
                Debug.LogError("[SettingsManager] Could not save settings: " + exception.Message);
            }
        }
    }
}
