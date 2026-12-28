using AhmedabadLife.Core;
using AhmedabadLife.Economy;
using AhmedabadLife.Jobs;
using AhmedabadLife.Player;
using AhmedabadLife.Vehicles;
using AhmedabadLife.World;
using UnityEngine;
using UnityEngine.UI;

namespace AhmedabadLife.UI
{
    /// <summary>
    /// In-game HUD behaviour: life status (clock/money/needs), toast
    /// feedback, job board panel, interact prompt and the pause menu.
    /// Views (HudStatusView, JobPanelView) only draw; this wires events.
    /// The editor setup tool creates the canvas, joystick, and buttons.
    /// </summary>
    public class HudController : MonoBehaviour
    {
        [SerializeField] private Text promptText;
        [SerializeField] private Button pauseButton;

        private GameObject _pausePanel;
        private PlayerInteractor _interactor;
        private PlayerStats _stats;
        private JobBoardInteractable _jobBoard;
        private HudStatusView _statusView;
        private JobPanelView _jobPanelView;
        private MinimapView _minimapView;
        private MobileControlsView _controlsView;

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
            BuildMobileControls();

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

            BuildStatusAndJobPanels();
            BuildMinimap();
            SubscribeToSystems();
            RefreshStatus();

            BuildPausePanel();
            _pausePanel.SetActive(false);
            _statusView.ShowToast("Joystick: move  |  Hold RUN: run  |  Drag screen: look");
        }

        private void OnDestroy()
        {
            if (_interactor != null)
            {
                _interactor.PromptChanged -= OnPromptChanged;
            }

            if (_jobBoard != null)
            {
                _jobBoard.Opened -= OpenJobPanel;
            }

            if (GameClock.Instance != null)
            {
                GameClock.Instance.MinuteChanged -= OnMinuteChanged;
                GameClock.Instance.DayChanged -= OnDayChanged;
            }

            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.TransactionCompleted -= OnTransactionCompleted;
                EconomyManager.Instance.InsufficientFunds -= OnInsufficientFunds;
            }

            if (JobManager.Instance != null)
            {
                JobManager.Instance.JobAccepted -= OnJobAccepted;
                JobManager.Instance.JobCompleted -= OnJobCompleted;
                JobManager.Instance.JobCancelled -= OnJobCancelled;
            }

            VehicleController.DrivingStateChanged -= OnDrivingStateChanged;

            if (_stats != null)
            {
                _stats.HealthChanged -= OnStatChanged;
                _stats.HungerChanged -= OnStatChanged;
                _stats.EnergyChanged -= OnStatChanged;
                _stats.MoneyChanged -= OnMoneyChanged;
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

        public void OpenJobPanel()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PauseGame();
            }

            RefreshJobPanel(show: true);
        }

        public void CloseJobPanel()
        {
            _jobPanelView.Hide();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResumeGame();
            }
        }

        private void BuildMobileControls()
        {
            if (promptText != null && pauseButton != null)
            {
                return; // scene already provides controls
            }

            _controlsView = gameObject.AddComponent<MobileControlsView>();
            _controlsView.Build(transform);
            if (promptText == null)
            {
                promptText = _controlsView.PromptText;
            }

            if (pauseButton == null)
            {
                pauseButton = _controlsView.PauseButton;
            }
        }

        private void BuildStatusAndJobPanels()
        {
            GameObject statusCanvas = UiFactory.CreateCanvas("StatusCanvas", 100);
            statusCanvas.transform.SetParent(transform, false);
            _statusView = statusCanvas.AddComponent<HudStatusView>();
            _statusView.Build(statusCanvas.transform);

            GameObject jobCanvas = UiFactory.CreateCanvas("JobCanvas", 400);
            jobCanvas.transform.SetParent(transform, false);
            _jobPanelView = jobCanvas.AddComponent<JobPanelView>();
            _jobPanelView.Build(jobCanvas.transform);
            _jobPanelView.AcceptClicked += OnAcceptJobClicked;
            _jobPanelView.CancelJobClicked += OnCancelJobClicked;
            _jobPanelView.CloseClicked += CloseJobPanel;
        }

        private void SubscribeToSystems()
        {
            _stats = FindFirstObjectByType<PlayerStats>();
            if (_stats != null)
            {
                _stats.HealthChanged += OnStatChanged;
                _stats.HungerChanged += OnStatChanged;
                _stats.EnergyChanged += OnStatChanged;
                _stats.MoneyChanged += OnMoneyChanged;
            }

            _jobBoard = FindFirstObjectByType<JobBoardInteractable>();
            if (_jobBoard != null)
            {
                _jobBoard.Opened += OpenJobPanel;
            }

            if (GameClock.Instance != null)
            {
                GameClock.Instance.MinuteChanged += OnMinuteChanged;
                GameClock.Instance.DayChanged += OnDayChanged;
            }

            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.TransactionCompleted += OnTransactionCompleted;
                EconomyManager.Instance.InsufficientFunds += OnInsufficientFunds;
            }

            if (JobManager.Instance != null)
            {
                JobManager.Instance.JobAccepted += OnJobAccepted;
                JobManager.Instance.JobCompleted += OnJobCompleted;
                JobManager.Instance.JobCancelled += OnJobCancelled;
            }

            VehicleController.DrivingStateChanged += OnDrivingStateChanged;
        }

        private void BuildMinimap()
        {
            GameObject minimapCanvas = UiFactory.CreateCanvas("MinimapCanvas", 90);
            minimapCanvas.transform.SetParent(transform, false);
            _minimapView = minimapCanvas.AddComponent<MinimapView>();
            _minimapView.Build(minimapCanvas.transform);
        }

        private void OnDrivingStateChanged(VehicleController vehicle, bool isDriving)
        {
            if (_statusView == null || vehicle == null)
            {
                return;
            }

            _statusView.ShowToast(isDriving
                ? "Driving " + vehicle.DisplayName + " — joystick drive, hold RUN brake, USE exit"
                : "You got out of the " + vehicle.DisplayName);
            if (promptText != null)
            {
                promptText.text = isDriving ? "Use: Exit vehicle (stop first)" : string.Empty;
            }
        }

        private void RefreshStatus()
        {
            if (GameClock.Instance != null)
            {
                _statusView.SetClock(GameClock.Instance.FormattedDayAndTime);
            }

            if (_stats != null)
            {
                _statusView.SetMoney(_stats.Money);
                _statusView.SetStats(
                    _stats.Health / PlayerStats.MaxStatValue,
                    _stats.Hunger / PlayerStats.MaxStatValue,
                    _stats.Energy / PlayerStats.MaxStatValue);
            }
        }

        private void RefreshJobPanel(bool show)
        {
            JobManager jobs = JobManager.Instance;
            if (jobs == null)
            {
                return;
            }

            if (show)
            {
                _jobPanelView.Show(jobs.AvailableJobs(), jobs.ActiveJob,
                    jobs.ActiveJobProgress01, jobs.ActiveJobRemainingMinutes);
            }
            else if (_jobPanelView.IsOpen)
            {
                _jobPanelView.Refresh(jobs.AvailableJobs(), jobs.ActiveJob,
                    jobs.ActiveJobProgress01, jobs.ActiveJobRemainingMinutes);
            }
        }

        private void OnPromptChanged(string prompt)
        {
            if (promptText != null)
            {
                promptText.text = prompt;
            }
        }

        private void OnMinuteChanged(int day, int hour, int minute)
        {
            if (GameClock.Instance != null)
            {
                _statusView.SetClock(GameClock.Instance.FormattedDayAndTime);
            }
        }

        private void OnDayChanged(int day)
        {
            _statusView.ShowToast("Day " + day + " in Ahmedabad");
        }

        private void OnStatChanged(float value)
        {
            RefreshStatus();
        }

        private void OnMoneyChanged(long money)
        {
            _statusView.SetMoney(money);
        }

        private void OnTransactionCompleted(long signedAmount, string reason, long newBalance)
        {
            string sign = signedAmount >= 0 ? "+" : "-";
            long amount = signedAmount >= 0 ? signedAmount : -signedAmount;
            string message = sign + "Rs." + amount.ToString("N0");
            if (!string.IsNullOrEmpty(reason))
            {
                message += "  (" + reason + ")";
            }

            _statusView.ShowToast(message);
            _statusView.SetMoney(newBalance);
        }

        private void OnInsufficientFunds(long amountWanted, string reason)
        {
            _statusView.ShowToast("Not enough money. Need Rs." + amountWanted.ToString("N0") + ".");
        }

        private void OnAcceptJobClicked(string jobId)
        {
            if (JobManager.Instance != null && JobManager.Instance.AcceptJob(jobId))
            {
                CloseJobPanel();
            }
        }

        private void OnCancelJobClicked()
        {
            if (JobManager.Instance != null)
            {
                JobManager.Instance.CancelActiveJob();
            }

            RefreshJobPanel(show: false);
        }

        private void OnJobAccepted(JobDefinition job)
        {
            _statusView.ShowToast("Job started: " + job.title);
        }

        private void OnJobCompleted(JobDefinition job, long rewardRupees)
        {
            _statusView.ShowToast("Job done: " + job.title + "  +Rs." + rewardRupees.ToString("N0"));
            RefreshJobPanel(show: false);
        }

        private void OnJobCancelled(JobDefinition job)
        {
            _statusView.ShowToast("Job cancelled: " + job.title);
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
                    _statusView.ShowToast("Game saved.");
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
