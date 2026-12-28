using System;
using System.Collections.Generic;
using AhmedabadLife.Jobs;
using UnityEngine;
using UnityEngine.UI;

namespace AhmedabadLife.UI
{
    /// <summary>
    /// Job board panel: lists jobs available to the player's profession with
    /// Accept buttons, shows the active job with progress and Cancel.
    /// Rebuilt each time it opens or the job state changes.
    /// </summary>
    public class JobPanelView : MonoBehaviour
    {
        public event Action<string> AcceptClicked;
        public event Action CancelJobClicked;
        public event Action CloseClicked;

        private GameObject _panel;
        private RectTransform _listRoot;
        private Text _activeJobText;

        public bool IsOpen { get { return _panel != null && _panel.activeSelf; } }

        public void Build(Transform parent)
        {
            RectTransform panel = UiFactory.CreatePanel(parent, "JobPanel", UiFactory.PanelColor);
            _panel = panel.gameObject;

            Text heading = UiFactory.CreateText(panel, "Heading", "Job Board", 60,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(heading.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(900f, 80f));

            _activeJobText = UiFactory.CreateText(panel, "ActiveJobText", string.Empty, 40,
                TextAnchor.MiddleCenter, UiFactory.AccentColor);
            UiFactory.SetRect(_activeJobText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(1500f, 60f));

            GameObject listObject = new GameObject("JobList", typeof(RectTransform));
            listObject.transform.SetParent(panel, false);
            _listRoot = (RectTransform)listObject.transform;
            UiFactory.SetRect(_listRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -200f), new Vector2(1500f, 620f));

            Button closeButton = UiFactory.CreateButton(panel, "CloseButton", "Close",
                () => CloseClicked?.Invoke());
            UiFactory.SetRect((RectTransform)closeButton.transform, new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f),
                new Vector2(420f, 90f));

            _panel.SetActive(false);
        }

        public void Show(IReadOnlyList<JobDefinition> availableJobs, JobDefinition activeJob,
            float activeProgress01, float activeRemainingMinutes)
        {
            if (_panel == null)
            {
                return;
            }

            _panel.SetActive(true);
            Refresh(availableJobs, activeJob, activeProgress01, activeRemainingMinutes);
        }

        public void Hide()
        {
            if (_panel != null)
            {
                _panel.SetActive(false);
            }
        }

        public void Refresh(IReadOnlyList<JobDefinition> availableJobs, JobDefinition activeJob,
            float activeProgress01, float activeRemainingMinutes)
        {
            if (_listRoot == null)
            {
                return;
            }

            for (int i = _listRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(_listRoot.GetChild(i).gameObject);
            }

            if (activeJob != null)
            {
                _activeJobText.text = "Working: " + activeJob.title
                                      + "  (" + Mathf.RoundToInt(activeProgress01 * 100f) + "%, "
                                      + Mathf.CeilToInt(activeRemainingMinutes) + " min left)";
                CreateRow("Cancel current job", "No payment if you stop now.", "Cancel",
                    () => CancelJobClicked?.Invoke(), 0);
                return;
            }

            _activeJobText.text = "Choose a job:";
            int row = 0;
            foreach (JobDefinition job in availableJobs)
            {
                string jobId = job.id;
                string detail = job.description
                                + "  |  Rs." + job.rewardRupees
                                + "  |  " + Mathf.RoundToInt(job.durationGameMinutes) + " min";
                CreateRow(job.title, detail, "Accept", () => AcceptClicked?.Invoke(jobId), row);
                row++;
            }

            if (row == 0)
            {
                CreateRow("No jobs available", "Try again after choosing a profession.", string.Empty, null, 0);
            }
        }

        private void CreateRow(string title, string detail, string buttonLabel,
            UnityEngine.Events.UnityAction onClick, int rowIndex)
        {
            float y = -rowIndex * 118f;

            Text titleText = UiFactory.CreateText(_listRoot, "JobTitle" + rowIndex, title, 42,
                TextAnchor.MiddleLeft, UiFactory.TextColor);
            UiFactory.SetRect(titleText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(10f, y), new Vector2(1050f, 50f));

            Text detailText = UiFactory.CreateText(_listRoot, "JobDetail" + rowIndex, detail, 32,
                TextAnchor.MiddleLeft, new Color(0.80f, 0.84f, 0.90f, 1f));
            UiFactory.SetRect(detailText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(10f, y - 52f), new Vector2(1050f, 46f));

            if (!string.IsNullOrEmpty(buttonLabel) && onClick != null)
            {
                Button button = UiFactory.CreateButton(_listRoot, "JobButton" + rowIndex, buttonLabel, onClick);
                UiFactory.SetRect((RectTransform)button.transform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                    new Vector2(1f, 1f), new Vector2(-10f, y), new Vector2(300f, 92f));
            }
        }
    }
}
