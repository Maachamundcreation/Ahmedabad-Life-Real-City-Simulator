
using UnityEngine;
using UnityEngine.UI;

namespace AhmedabadLife.UI
{
    /// <summary>Full-screen loading overlay owned by SceneLoader.</summary>
    public class LoadingScreenView : MonoBehaviour
    {
        private Slider _progressSlider;
        private Text _percentText;
        private bool _built;

        private void Awake()
        {
            Build();
        }

        public void Show()
        {
            Build();
            gameObject.SetActive(true);
            SetProgress(0f);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void SetProgress(float progress01)
        {
            Build();
            float clamped = Mathf.Clamp01(progress01);
            if (_progressSlider != null)
            {
                _progressSlider.value = clamped;
            }

            if (_percentText != null)
            {
                _percentText.text = Mathf.RoundToInt(clamped * 100f) + "%";
            }
        }

        private void Build()
        {
            if (_built)
            {
                return;
            }

            _built = true;
            RectTransform panel = UiFactory.CreatePanel(transform, "Panel", UiFactory.PanelColor);

            Text title = UiFactory.CreateText(panel, "Title", "Ahmedabad Life", 64,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(900f, 100f));

            _progressSlider = UiFactory.CreateSlider(panel, "Progress", 0f, 1f, false);
            _progressSlider.interactable = false;
            UiFactory.SetRect((RectTransform)_progressSlider.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(800f, 50f));

            _percentText = UiFactory.CreateText(panel, "Percent", "0%", 40,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(_percentText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, -80f), new Vector2(300f, 60f));
        }
    }
}
