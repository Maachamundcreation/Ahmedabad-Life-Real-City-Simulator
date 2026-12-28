
using System;
using UnityEngine;

namespace AhmedabadLife.Settings
{
    /// <summary>Player-facing settings, persisted as JSON by SettingsManager.</summary>
    [Serializable]
    public class GameSettings
    {
        [Range(0, 10)] public int qualityLevel = 2;
        public int targetFrameRate = 60;
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float musicVolume = 0.8f;
        [Range(0f, 1f)] public float sfxVolume = 1f;
        [Range(0.2f, 3f)] public float lookSensitivity = 1f;
        public bool vibrationEnabled = true;
        [Range(0.5f, 1f)] public float resolutionScale = 1f;

        public void ClampValues()
        {
            qualityLevel = Mathf.Max(0, qualityLevel);
            targetFrameRate = Mathf.Clamp(targetFrameRate, 30, 120);
            masterVolume = Mathf.Clamp01(masterVolume);
            musicVolume = Mathf.Clamp01(musicVolume);
            sfxVolume = Mathf.Clamp01(sfxVolume);
            lookSensitivity = Mathf.Clamp(lookSensitivity, 0.2f, 3f);
            resolutionScale = Mathf.Clamp(resolutionScale, 0.5f, 1f);
        }
    }
}
