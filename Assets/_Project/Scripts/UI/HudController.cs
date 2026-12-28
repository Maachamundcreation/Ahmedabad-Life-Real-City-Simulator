
using AhmedabadLife.Core;
using AhmedabadLife.Player;
using UnityEngine;
using UnityEngine.UI;

namespace AhmedabadLife.UI
{
    /// <summary>
    /// In-game HUD behaviour: interact prompt text and the pause menu
    /// (resume / save / main menu). The editor setup tool creates the
    /// canvas, joystick, and buttons; this component wires the logic.
    /// </summary>
    public class HudController : MonoBehaviour
    {
        [SerializeField] private Text promptText;
        [SerializeField] private Button pauseButton;

        private GameObject _pausePanel;
        private PlayerInteractor _interactor;

        public void SetPromptText(Text value)
        {
            promptText = value;
        }

        public void SetPauseButton(Button value)
        {
            pauseButton = value;
        }

        private void Start()
        {
            GameBootstrap.EnsureManagers();

            if (promptText != null)
            {
                promptText.text = string.Empty;
            }

            _interactor = FindFirstObjectByType<PlayerInteractor>();
            if (_interactor != null)
            {
                _interactor.PromptChanged += OnPromptChanged;
            }

            if (pauseButton != null)
            {
                pauseButton.onClick.AddListener(ShowPauseMenu);
            }

            BuildPausePanel();
            _pausePanel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_interactor != null)
            {
                _interactor.PromptChanged -= OnPromptChanged;
            }
        }

        public void ShowPauseMenu()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PauseGame();
            }

            _pausePanel.SetActive(true);
        }

        public void HidePauseMenu()
        {
            _pausePanel.SetActive(false);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResumeGame();
            }
        }

        private void OnPromptChanged(string prompt)
        {
            if (promptText != null)
            {
                promptText.text = prompt;
            }
        }

        private void BuildPausePanel()
        {
            GameObject canvas = UiFactory.CreateCanvas("PauseCanvas", 500);
            canvas.transform.SetParent(transform, false);

            RectTransform panel = UiFactory.CreatePanel(canvas.transform, "PausePanel", UiFactory.PanelColor);
            _pausePanel = panel.gameObject;

            Text heading = UiFactory.CreateText(panel, "Heading", "Paused", 64,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(heading.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, 260f), new Vector2(700f, 90f));

            CreatePauseButton(panel, "ResumeButton", "Resume", 130f, HidePauseMenu);
            CreatePauseButton(panel, "SaveButton", "Save Game", 20f, () =>
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SaveCurrentGame();
                }
            });
            CreatePauseButton(panel, "MainMenuButton", "Main Menu", -90f, () =>
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SaveCurrentGame();
                    GameManager.Instance.LoadMainMenu();
                }
            });
        }

        private void CreatePauseButton(Transform parent, string name, string label, float y,
            UnityEngine.Events.UnityAction onClick)
        {
            Button button = UiFactory.CreateButton(parent, name, label, onClick);
            UiFactory.SetRect((RectTransform)button.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(520f, 90f));
        }
    }
}
