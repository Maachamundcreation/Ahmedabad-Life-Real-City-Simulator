
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace AhmedabadLife.UI
{
    /// <summary>
    /// Builds simple uGUI elements in code with Unity's built-in font, so
    /// menus work before any art assets exist. Replace with designed
    /// prefabs later; the controllers do not depend on the visuals.
    /// </summary>
    public static class UiFactory
    {
        public static readonly Color PanelColor = new Color(0.07f, 0.09f, 0.13f, 0.92f);
        public static readonly Color ButtonColor = new Color(0.13f, 0.45f, 0.38f, 1f);
        public static readonly Color AccentColor = new Color(0.98f, 0.62f, 0.16f, 1f);
        public static readonly Color TextColor = Color.white;

        public static Font GetFont()
        {
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        public static GameObject CreateCanvas(string name, int sortingOrder)
        {
            GameObject canvasObject = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            return canvasObject;
        }

        public static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
        }

        public static Image CreateImage(Transform parent, string name, Color color)
        {
            GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(parent, false);
            Image image = imageObject.GetComponent<Image>();
            image.color = color;
            return image;
        }

        public static RectTransform CreatePanel(Transform parent, string name, Color color)
        {
            Image image = CreateImage(parent, name, color);
            RectTransform rect = image.rectTransform;
            SetRect(rect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            return rect;
        }

        public static Text CreateText(Transform parent, string name, string content, int fontSize,
            TextAnchor alignment, Color color)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            Text text = textObject.GetComponent<Text>();
            text.font = GetFont();
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }

        public static Button CreateButton(Transform parent, string name, string label, UnityAction onClick)
        {
            Image image = CreateImage(parent, name, ButtonColor);
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            if (onClick != null)
            {
                button.onClick.AddListener(onClick);
            }

            Text labelText = CreateText(image.transform, "Label", label, 40, TextAnchor.MiddleCenter, TextColor);
            SetRect(labelText.rectTransform, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            return button;
        }

        public static Slider CreateSlider(Transform parent, string name, float minValue, float maxValue, bool wholeNumbers)
        {
            GameObject sliderObject = new GameObject(name, typeof(RectTransform), typeof(Slider));
            sliderObject.transform.SetParent(parent, false);
            Slider slider = sliderObject.GetComponent<Slider>();
            slider.minValue = minValue;
            slider.maxValue = maxValue;
            slider.wholeNumbers = wholeNumbers;
            slider.direction = Slider.Direction.LeftToRight;

            Image background = CreateImage(sliderObject.transform, "Background", new Color(0.25f, 0.28f, 0.33f, 1f));
            SetRect(background.rectTransform, new Vector2(0f, 0.35f), new Vector2(1f, 0.65f),
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(sliderObject.transform, false);
            RectTransform fillAreaRect = (RectTransform)fillArea.transform;
            SetRect(fillAreaRect, new Vector2(0f, 0.35f), new Vector2(1f, 0.65f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-20f, 0f));

            Image fill = CreateImage(fillArea.transform, "Fill", AccentColor);
            SetRect(fill.rectTransform, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(sliderObject.transform, false);
            RectTransform handleAreaRect = (RectTransform)handleArea.transform;
            SetRect(handleAreaRect, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-20f, 0f));

            Image handle = CreateImage(handleArea.transform, "Handle", Color.white);
            SetRect(handle.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(36f, 36f));

            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            return slider;
        }

        public static Toggle CreateToggle(Transform parent, string name, bool isOn)
        {
            GameObject toggleObject = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            toggleObject.transform.SetParent(parent, false);
            Toggle toggle = toggleObject.GetComponent<Toggle>();

            Image background = CreateImage(toggleObject.transform, "Background", new Color(0.25f, 0.28f, 0.33f, 1f));
            SetRect(background.rectTransform, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            Image checkmark = CreateImage(background.transform, "Checkmark", AccentColor);
            SetRect(checkmark.rectTransform, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f),
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            toggle.targetGraphic = background;
            toggle.graphic = checkmark;
            toggle.isOn = isOn;
            return toggle;
        }
    }
}
