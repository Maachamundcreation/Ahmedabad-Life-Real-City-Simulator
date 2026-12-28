using AhmedabadLife.Input;
using UnityEngine;
using UnityEngine.UI;

namespace AhmedabadLife.UI
{
    /// <summary>
    /// Builds the phone controls in code (zero-budget, no art assets):
    /// full-screen look-drag area behind everything, floating joystick
    /// zone bottom-left, and big round RUN (hold) / JUMP / USE buttons
    /// bottom-right, plus interact prompt and pause button. Layout uses
    /// the 1920x1080 reference canvas and a safe-area root, and avoids
    /// the status panel (top-left) and minimap (top-right).
    /// </summary>
    public class MobileControlsView : MonoBehaviour
    {
        public Text PromptText { get; private set; }
        public Button PauseButton { get; private set; }

        private static Sprite _circleSprite;

        public void Build(Transform parent)
        {
            GameObject canvasObject = UiFactory.CreateCanvas("ControlsCanvas", 50);
            canvasObject.transform.SetParent(parent, false);

            GameObject safeRoot = new GameObject("SafeArea", typeof(RectTransform));
            safeRoot.transform.SetParent(canvasObject.transform, false);
            RectTransform safeRect = (RectTransform)safeRoot.transform;
            UiFactory.SetRect(safeRect, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            safeRoot.AddComponent<SafeAreaFitter>();
            Transform root = safeRoot.transform;

            // 1) Look area first (behind): button/joystick touches are
            //    captured by those controls and never rotate the camera.
            Image lookArea = UiFactory.CreateImage(root, "TouchLookArea",
                new Color(0f, 0f, 0f, 0f));
            UiFactory.SetRect(lookArea.rectTransform, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            lookArea.raycastTarget = true;
            lookArea.gameObject.AddComponent<TouchLookArea>();

            BuildJoystick(root);
            BuildActionButtons(root);

            PromptText = UiFactory.CreateText(root, "PromptText", string.Empty, 46,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(PromptText.rectTransform, new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 70f), new Vector2(1000f, 70f));

            PauseButton = UiFactory.CreateButton(root, "PauseButton", "II", null);
            UiFactory.SetRect((RectTransform)PauseButton.transform, new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-30f, -30f), new Vector2(110f, 90f));
        }

        private void BuildJoystick(Transform root)
        {
            // Invisible floating-stick zone, bottom-left.
            Image zone = UiFactory.CreateImage(root, "JoystickZone",
                new Color(0f, 0f, 0f, 0f));
            UiFactory.SetRect(zone.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(0f, 0f), Vector2.zero, new Vector2(820f, 640f));
            zone.raycastTarget = true;

            Image baseImage = CreateCircle(zone.transform, "JoystickBase",
                new Color(1f, 1f, 1f, 0.22f), 240f);
            UiFactory.SetRect(baseImage.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(0.5f, 0.5f), new Vector2(230f, 230f), new Vector2(240f, 240f));
            baseImage.raycastTarget = false;

            Image handle = CreateCircle(baseImage.transform, "Handle",
                new Color(1f, 1f, 1f, 0.85f), 110f);
            UiFactory.SetRect(handle.rectTransform, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(110f, 110f));
            handle.raycastTarget = false;

            VirtualJoystick joystick = zone.gameObject.AddComponent<VirtualJoystick>();
            joystick.Configure(baseImage.rectTransform, handle.rectTransform);
        }

        private void BuildActionButtons(Transform root)
        {
            // Big thumb targets, bottom-right, clear of the minimap above.
            CreateActionButton(root, "UseButton", "USE", MobileButtonAction.Interact,
                new Vector2(-150f, 170f), 190f, UiFactory.AccentColor);
            CreateActionButton(root, "JumpButton", "JUMP", MobileButtonAction.Jump,
                new Vector2(-380f, 130f), 160f, UiFactory.ButtonColor);
            CreateActionButton(root, "RunButton", "RUN", MobileButtonAction.Run,
                new Vector2(-170f, 400f), 160f, new Color(0.16f, 0.42f, 0.72f, 0.92f));
        }

        private void CreateActionButton(Transform root, string name, string label,
            MobileButtonAction action, Vector2 anchoredPosition, float size, Color color)
        {
            Image image = CreateCircle(root, name, color, size);
            UiFactory.SetRect(image.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(0.5f, 0.5f), anchoredPosition, new Vector2(size, size));
            image.raycastTarget = true;

            MobileButton button = image.gameObject.AddComponent<MobileButton>();
            button.Action = action;

            Text text = UiFactory.CreateText(image.transform, "Label", label, 44,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(text.rectTransform, Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        }

        private static Image CreateCircle(Transform parent, string name, Color color, float size)
        {
            Image image = UiFactory.CreateImage(parent, name, color);
            image.sprite = CircleSprite();
            image.type = Image.Type.Simple;
            image.preserveAspect = true;
            return image;
        }

        /// <summary>One shared procedurally generated circle sprite.</summary>
        private static Sprite CircleSprite()
        {
            if (_circleSprite != null)
            {
                return _circleSprite;
            }

            const int size = 128;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float centre = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - centre + 0.5f;
                    float dy = y - centre + 0.5f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(centre - distance);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            _circleSprite = Sprite.Create(texture,
                new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
            return _circleSprite;
        }
    }
}
