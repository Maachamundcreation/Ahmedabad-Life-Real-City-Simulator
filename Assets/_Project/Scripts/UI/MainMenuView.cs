
using System;
using AhmedabadLife.Player;
using AhmedabadLife.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace AhmedabadLife.UI
{
    /// <summary>
    /// Builds the main menu and settings panel in code (built-in font, no
    /// art assets needed) and reports user actions through events.
    /// MainMenuController owns all behaviour; this class only draws.
    /// </summary>
    public class MainMenuView : MonoBehaviour
    {
        public event Action ContinueClicked;
        public event Action NewGameClicked;
        public event Action ProfessionClicked;
        public event Action QuitClicked;
        public event Action<int> QualityChanged;
        public event Action<int> TargetFpsChanged;
        public event Action<float> MasterVolumeChanged;
        public event Action<float> MusicVolumeChanged;
        public event Action<float> SfxVolumeChanged;
        public event Action<float> SensitivityChanged;
        public event Action<bool> VibrationChanged;

        private Button _continueButton;
        private Text _professionLabel;
        private GameObject _menuPanel;
        private GameObject _settingsPanel;
        private Slider _qualitySlider;
        private Slider _fpsSlider;
        private Slider _masterSlider;
        private Slider _musicSlider;
        private Slider _sfxSlider;
        private Slider _sensitivitySlider;
        private Toggle _vibrationToggle;
        private Text _qualityValue;
        private Text _fpsValue;
        private bool _built;
        private bool _refreshing;

        private void Awake()
        {
            Build();
        }

        public void SetContinueEnabled(bool enabled)
        {
            Build();
            _continueButton.interactable = enabled;
        }

        public void SetProfession(ProfessionType profession)
        {
            Build();
            _professionLabel.text = "Profession: " + FormatProfession(profession);
        }

        public void ShowSettings(bool show)
        {
            Build();
            _settingsPanel.SetActive(show);
            _menuPanel.SetActive(!show);
        }

        public void RefreshSettings(GameSettings settings)
        {
            Build();
            _refreshing = true;
            _qualitySlider.maxValue = Mathf.Max(0, QualitySettings.names.Length - 1);
            _qualitySlider.value = settings.qualityLevel;
            _fpsSlider.value = settings.targetFrameRate;
            _masterSlider.value = settings.masterVolume;
            _musicSlider.value = settings.musicVolume;
            _sfxSlider.value = settings.sfxVolume;
            _sensitivitySlider.value = settings.lookSensitivity;
            _vibrationToggle.isOn = settings.vibrationEnabled;
            UpdateValueLabels(settings);
            _refreshing = false;
        }

        public static string FormatProfession(ProfessionType profession)
        {
            switch (profession)
            {
                case ProfessionType.AutoRickshawDriver: return "Auto Rickshaw Driver";
                case ProfessionType.DeliveryRider: return "Delivery Rider";
                case ProfessionType.ShopOwner: return "Shop Owner";
                case ProfessionType.PoliceOfficer: return "Police Officer";
                case ProfessionType.Doctor: return "Doctor";
                case ProfessionType.BusinessOwner: return "Business Owner";
                default: return profession.ToString();
            }
        }

        private void UpdateValueLabels(GameSettings settings)
        {
            int quality = Mathf.Clamp(settings.qualityLevel, 0, QualitySettings.names.Length - 1);
            _qualityValue.text = QualitySettings.names[quality];
            _fpsValue.text = settings.targetFrameRate + " FPS";
        }

        private void Build()
        {
            if (_built)
            {
                return;
            }

            _built = true;
            GameObject canvas = UiFactory.CreateCanvas("MainMenuCanvas", 0);
            canvas.transform.SetParent(transform, false);

            RectTransform background = UiFactory.CreatePanel(canvas.transform, "Background",
                new Color(0.05f, 0.08f, 0.12f, 1f));
            RectTransform safeArea = UiFactory.CreatePanel(background, "SafeArea", Color.clear);
            safeArea.gameObject.AddComponent<SafeAreaFitter>();

            Text title = UiFactory.CreateText(safeArea, "Title", "Ahmedabad Life", 92,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(1400f, 120f));

            Text subtitle = UiFactory.CreateText(safeArea, "Subtitle", "Real City Simulator", 44,
                TextAnchor.MiddleCenter, UiFactory.AccentColor);
            UiFactory.SetRect(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -160f), new Vector2(1000f, 70f));

            BuildMenuPanel(safeArea);
            BuildSettingsPanel(safeArea);
            ShowSettings(false);
        }

        private void BuildMenuPanel(Transform parent)
        {
            RectTransform panel = UiFactory.CreatePanel(parent, "MenuPanel", Color.clear);
            _menuPanel = panel.gameObject;

            _continueButton = CreateMenuButton(panel, "ContinueButton", "Continue", 170f,
                () => ContinueClicked?.Invoke());
            CreateMenuButton(panel, "NewGameButton", "New Game", 60f,
                () => NewGameClicked?.Invoke());

            Button professionButton = CreateMenuButton(panel, "ProfessionButton", "Profession: Unemployed", -50f,
                () => ProfessionClicked?.Invoke());
            _professionLabel = professionButton.GetComponentInChildren<Text>();

            CreateMenuButton(panel, "SettingsButton", "Settings", -160f,
                () => ShowSettings(true));
            CreateMenuButton(panel, "QuitButton", "Quit", -270f,
                () => QuitClicked?.Invoke());
        }

        private Button CreateMenuButton(Transform parent, string name, string label, float y,
            UnityEngine.Events.UnityAction onClick)
        {
            Button button = UiFactory.CreateButton(parent, name, label, onClick);
            UiFactory.SetRect((RectTransform)button.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(560f, 90f));
            return button;
        }

        private void BuildSettingsPanel(Transform parent)
        {
            RectTransform panel = UiFactory.CreatePanel(parent, "SettingsPanel", UiFactory.PanelColor);
            UiFactory.SetRect(panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), new Vector2(980f, 760f));
            _settingsPanel = panel.gameObject;

            Text heading = UiFactory.CreateText(panel, "Heading", "Settings", 56,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(heading.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(600f, 80f));

            float rowY = -140f;
            _qualitySlider = CreateSettingsSlider(panel, "Quality", ref rowY, 0f,
                Mathf.Max(0, QualitySettings.names.Length - 1), true, out _qualityValue);
            _qualitySlider.onValueChanged.AddListener(value =>
            {
                if (!_refreshing) QualityChanged?.Invoke(Mathf.RoundToInt(value));
            });

            _fpsSlider = CreateSettingsSlider(panel, "Target FPS", ref rowY, 30f, 120f, true, out _fpsValue);
            _fpsSlider.onValueChanged.AddListener(value =>
            {
                if (!_refreshing) TargetFpsChanged?.Invoke(Mathf.RoundToInt(value));
            });

            _masterSlider = CreateSettingsSlider(panel, "Master Volume", ref rowY, 0f, 1f, false, out _);
            _masterSlider.onValueChanged.AddListener(value =>
            {
                if (!_refreshing) MasterVolumeChanged?.Invoke(value);
            });

            _musicSlider = CreateSettingsSlider(panel, "Music Volume", ref rowY, 0f, 1f, false, out _);
            _musicSlider.onValueChanged.AddListener(value =>
            {
                if (!_refreshing) MusicVolumeChanged?.Invoke(value);
            });

            _sfxSlider = CreateSettingsSlider(panel, "SFX Volume", ref rowY, 0f, 1f, false, out _);
            _sfxSlider.onValueChanged.AddListener(value =>
            {
                if (!_refreshing) SfxVolumeChanged?.Invoke(value);
            });

            _sensitivitySlider = CreateSettingsSlider(panel, "Look Sensitivity", ref rowY, 0.2f, 3f, false, out _);
            _sensitivitySlider.onValueChanged.AddListener(value =>
            {
                if (!_refreshing) SensitivityChanged?.Invoke(value);
            });

            Text vibrationLabel = UiFactory.CreateText(panel, "VibrationLabel", "Vibration", 36,
                TextAnchor.MiddleLeft, UiFactory.TextColor);
            UiFactory.SetRect(vibrationLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(60f, rowY), new Vector2(360f, 60f));

            _vibrationToggle = UiFactory.CreateToggle(panel, "VibrationToggle", true);
            UiFactory.SetRect((RectTransform)_vibrationToggle.transform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(460f, rowY - 5f), new Vector2(60f, 60f));
            _vibrationToggle.onValueChanged.AddListener(value =>
            {
                if (!_refreshing) VibrationChanged?.Invoke(value);
            });

            Button backButton = UiFactory.CreateButton(panel, "BackButton", "Back", () => ShowSettings(false));
            UiFactory.SetRect((RectTransform)backButton.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(360f, 80f));
        }

        private Slider CreateSettingsSlider(Transform parent, string label, ref float rowY,
            float minValue, float maxValue, bool wholeNumbers, out Text valueLabel)
        {
            Text labelText = UiFactory.CreateText(parent, label + "Label", label, 36,
                TextAnchor.MiddleLeft, UiFactory.TextColor);
            UiFactory.SetRect(labelText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(60f, rowY), new Vector2(360f, 60f));

            Slider slider = UiFactory.CreateSlider(parent, label + "Slider", minValue, maxValue, wholeNumbers);
            UiFactory.SetRect((RectTransform)slider.transform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(440f, rowY - 5f), new Vector2(360f, 50f));

            valueLabel = UiFactory.CreateText(parent, label + "Value", string.Empty, 32,
                TextAnchor.MiddleLeft, UiFactory.AccentColor);
            UiFactory.SetRect(valueLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(820f, rowY), new Vector2(220f, 60f));

            rowY -= 78f;
            return slider;
        }
    }
}
