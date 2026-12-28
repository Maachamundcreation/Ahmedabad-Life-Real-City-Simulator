using UnityEngine;
using UnityEngine.UI;

namespace AhmedabadLife.UI
{
    /// <summary>
    /// Top-of-screen life status: day/clock, money, health/hunger/energy
    /// bars and a toast line. Pure view: HudController feeds it values.
    /// Bars are plain images whose width is set directly, so no sprites
    /// are needed.
    /// </summary>
    public class HudStatusView : MonoBehaviour
    {
        private const float BarWidth = 340f;
        private const float BarHeight = 26f;

        private Text _clockText;
        private Text _moneyText;
        private Text _toastText;
        private Image _healthFill;
        private Image _hungerFill;
        private Image _energyFill;
        private float _toastSecondsLeft;

        public void Build(Transform parent)
        {
            RectTransform panel = UiFactory.CreatePanel(parent, "StatusPanel",
                new Color(0.05f, 0.07f, 0.10f, 0.55f));
            UiFactory.SetRect(panel, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(30f, -30f), new Vector2(560f, 250f));

            _clockText = CreateLine(panel, "ClockText", "Day 1  08:00", 44, -18f);
            _moneyText = CreateLine(panel, "MoneyText", "Rs. 500", 44, -76f);

            _healthFill = CreateBar(panel, "Health", new Color(0.85f, 0.25f, 0.25f, 1f), -140f);
            _hungerFill = CreateBar(panel, "Hunger", new Color(0.95f, 0.60f, 0.15f, 1f), -176f);
            _energyFill = CreateBar(panel, "Energy", new Color(0.25f, 0.70f, 0.90f, 1f), -212f);

            _toastText = UiFactory.CreateText(parent, "ToastText", string.Empty, 48,
                TextAnchor.MiddleCenter, UiFactory.AccentColor);
            UiFactory.SetRect(_toastText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(1400f, 70f));
        }

        private void Update()
        {
            if (_toastSecondsLeft <= 0f || _toastText == null)
            {
                return;
            }

            _toastSecondsLeft -= Time.unscaledDeltaTime;
            if (_toastSecondsLeft <= 0f)
            {
                _toastText.text = string.Empty;
            }
        }

        public void SetClock(string dayAndTime)
        {
            if (_clockText != null)
            {
                _clockText.text = dayAndTime;
            }
        }

        public void SetMoney(long rupees)
        {
            if (_moneyText != null)
            {
                _moneyText.text = "Rs. " + rupees.ToString("N0");
            }
        }

        public void SetStats(float health01, float hunger01, float energy01)
        {
            SetBar(_healthFill, health01);
            SetBar(_hungerFill, hunger01);
            SetBar(_energyFill, energy01);
        }

        public void ShowToast(string message)
        {
            if (_toastText == null)
            {
                return;
            }

            _toastText.text = message;
            _toastSecondsLeft = 3.5f;
        }

        private Text CreateLine(Transform parent, string name, string content, int fontSize, float y)
        {
            Text text = UiFactory.CreateText(parent, name, content, fontSize,
                TextAnchor.MiddleLeft, UiFactory.TextColor);
            UiFactory.SetRect(text.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(24f, y), new Vector2(520f, 54f));
            return text;
        }

        private Image CreateBar(Transform parent, string label, Color fillColor, float y)
        {
            Text labelText = UiFactory.CreateText(parent, label + "Label", label, 30,
                TextAnchor.MiddleLeft, UiFactory.TextColor);
            UiFactory.SetRect(labelText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(24f, y), new Vector2(140f, BarHeight));

            Image background = UiFactory.CreateImage(parent, label + "BarBackground",
                new Color(0.20f, 0.22f, 0.26f, 0.9f));
            UiFactory.SetRect(background.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(170f, y), new Vector2(BarWidth, BarHeight));

            Image fill = UiFactory.CreateImage(background.transform, label + "BarFill", fillColor);
            UiFactory.SetRect(fill.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f), Vector2.zero, new Vector2(BarWidth, BarHeight));
            return fill;
        }

        private static void SetBar(Image fill, float value01)
        {
            if (fill == null)
            {
                return;
            }

            RectTransform rect = fill.rectTransform;
            rect.sizeDelta = new Vector2(BarWidth * Mathf.Clamp01(value01), BarHeight);
        }
    }
}
