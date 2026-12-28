
using AhmedabadLife.Core;
using AhmedabadLife.Player;
using AhmedabadLife.Save;
using AhmedabadLife.Settings;
using UnityEngine;

namespace AhmedabadLife.UI
{
    /// <summary>
    /// Behaviour behind the main menu: continue / new game with a chosen
    /// profession, settings wiring, and quit. The view only draws.
    /// </summary>
    [RequireComponent(typeof(MainMenuView))]
    public class MainMenuController : MonoBehaviour
    {
        private MainMenuView _view;
        private ProfessionType _selectedProfession = ProfessionType.Unemployed;

        private void Awake()
        {
            GameBootstrap.EnsureManagers();
            _view = GetComponent<MainMenuView>();
        }

        private void Start()
        {
            Time.timeScale = 1f;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.MainMenu);
            }

            _view.ContinueClicked += OnContinueClicked;
            _view.NewGameClicked += OnNewGameClicked;
            _view.ProfessionClicked += OnProfessionClicked;
            _view.QuitClicked += OnQuitClicked;
            _view.QualityChanged += OnQualityChanged;
            _view.TargetFpsChanged += OnTargetFpsChanged;
            _view.MasterVolumeChanged += value => UpdateSetting(s => s.masterVolume = value);
            _view.MusicVolumeChanged += value => UpdateSetting(s => s.musicVolume = value);
            _view.SfxVolumeChanged += value => UpdateSetting(s => s.sfxVolume = value);
            _view.SensitivityChanged += value => UpdateSetting(s => s.lookSensitivity = value);
            _view.VibrationChanged += value => UpdateSetting(s => s.vibrationEnabled = value);

            _view.SetContinueEnabled(SaveSystem.Exists(SaveSystem.DefaultSlot));
            _view.SetProfession(_selectedProfession);
            if (SettingsManager.Instance != null)
            {
                _view.RefreshSettings(SettingsManager.Instance.Settings);
            }
        }

        private void OnContinueClicked()
        {
            if (GameManager.Instance != null && !GameManager.Instance.ContinueGame())
            {
                _view.SetContinueEnabled(false);
            }
        }

        private void OnNewGameClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartNewGame("Player", _selectedProfession);
            }
        }

        private void OnProfessionClicked()
        {
            int count = System.Enum.GetValues(typeof(ProfessionType)).Length;
            int next = ((int)_selectedProfession + 1) % count;
            _selectedProfession = (ProfessionType)next;
            _view.SetProfession(_selectedProfession);
        }

        private void OnQuitClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.QuitGame();
            }
        }

        private void OnQualityChanged(int qualityLevel)
        {
            UpdateSetting(settings =>
            {
                settings.qualityLevel = qualityLevel;
                settings.resolutionScale = Performance.AndroidOptimizer.ResolutionScaleForQuality(qualityLevel);
            });
        }

        private void OnTargetFpsChanged(int fps)
        {
            // Snap to common refresh rates so the slider feels deliberate.
            int[] steps = { 30, 60, 90, 120 };
            int snapped = steps[0];
            foreach (int step in steps)
            {
                if (Mathf.Abs(step - fps) < Mathf.Abs(snapped - fps))
                {
                    snapped = step;
                }
            }

            UpdateSetting(settings => settings.targetFrameRate = snapped);
        }

        private void UpdateSetting(System.Action<GameSettings> change)
        {
            if (SettingsManager.Instance == null)
            {
                return;
            }

            SettingsManager.Instance.UpdateSettings(change);
            _view.RefreshSettings(SettingsManager.Instance.Settings);
        }
    }
}
