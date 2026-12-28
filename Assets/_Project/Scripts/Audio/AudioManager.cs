
using System.Collections.Generic;
using AhmedabadLife.Core;
using AhmedabadLife.Settings;
using UnityEngine;

namespace AhmedabadLife.Audio
{
    /// <summary>
    /// Music player plus a small pool of one-shot SFX sources, so sounds
    /// never allocate during gameplay. Volumes follow SettingsManager.
    /// </summary>
    public class AudioManager : SingletonMonoBehaviour<AudioManager>
    {
        private const int SfxPoolSize = 8;

        private AudioSource _musicSource;
        private readonly List<AudioSource> _sfxSources = new List<AudioSource>();

        protected override void OnSingletonAwake()
        {
            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;

            for (int i = 0; i < SfxPoolSize; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                _sfxSources.Add(source);
            }

            ApplyVolumes();
        }

        private void Start()
        {
            if (SettingsManager.Instance != null)
            {
                SettingsManager.Instance.SettingsChanged += OnSettingsChanged;
                ApplyVolumes();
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

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (clip == null)
            {
                return;
            }

            _musicSource.clip = clip;
            _musicSource.loop = loop;
            _musicSource.Play();
        }

        public void StopMusic()
        {
            _musicSource.Stop();
        }

        public void PlaySfx(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null)
            {
                return;
            }

            foreach (AudioSource source in _sfxSources)
            {
                if (!source.isPlaying)
                {
                    source.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
                    return;
                }
            }

            // Pool busy: reuse the first source rather than dropping the sound.
            _sfxSources[0].PlayOneShot(clip, Mathf.Clamp01(volumeScale));
        }

        private void OnSettingsChanged(GameSettings settings)
        {
            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            GameSettings settings = SettingsManager.Instance != null
                ? SettingsManager.Instance.Settings
                : new GameSettings();

            if (_musicSource != null)
            {
                _musicSource.volume = settings.masterVolume * settings.musicVolume;
            }

            foreach (AudioSource source in _sfxSources)
            {
                source.volume = settings.masterVolume * settings.sfxVolume;
            }
        }
    }
}
