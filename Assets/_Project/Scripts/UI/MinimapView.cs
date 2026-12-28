using AhmedabadLife.Player;
using AhmedabadLife.Vehicles;
using UnityEngine;
using UnityEngine.UI;

namespace AhmedabadLife.UI
{
    /// <summary>
    /// Simple top-down minimap: a low-resolution orthographic camera above
    /// the player (or the vehicle being driven) renders into a
    /// RenderTexture shown in the HUD corner. North is always up.
    /// Performance: 256x256 texture, no shadows/post on the map camera,
    /// far plane just past the ground. The map camera has no
    /// AudioListener, so the main camera keeps audio.
    /// </summary>
    public class MinimapView : MonoBehaviour
    {
        private const int TextureSize = 256;
        private const float ViewHeight = 90f;      // camera altitude
        private const float OrthographicSize = 42f; // half of visible width

        private Camera _mapCamera;
        private RenderTexture _texture;
        private Transform _player;
        private RectTransform _playerArrow;

        public void Build(Transform parent)
        {
            _texture = new RenderTexture(TextureSize, TextureSize, 16);
            _texture.name = "MinimapTexture";

            GameObject cameraObject = new GameObject("MinimapCamera");
            cameraObject.transform.SetParent(transform, false);
            _mapCamera = cameraObject.AddComponent<Camera>();
            _mapCamera.orthographic = true;
            _mapCamera.orthographicSize = OrthographicSize;
            _mapCamera.nearClipPlane = 1f;
            _mapCamera.farClipPlane = ViewHeight + 30f;
            _mapCamera.clearFlags = CameraClearFlags.SolidColor;
            _mapCamera.backgroundColor = new Color(0.16f, 0.22f, 0.16f);
            _mapCamera.targetTexture = _texture;
            _mapCamera.allowHDR = false;
            _mapCamera.allowMSAA = false;
            // Render after the main camera; depth only orders cameras.
            _mapCamera.depth = 10f;

            // Border + map image, top-right under the pause button.
            Image border = UiFactory.CreateImage(parent, "MinimapBorder",
                new Color(0.05f, 0.07f, 0.10f, 0.85f));
            UiFactory.SetRect(border.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-30f, -150f), new Vector2(316f, 356f));
            border.raycastTarget = false;

            GameObject mapObject = new GameObject("MinimapImage", typeof(RectTransform), typeof(RawImage));
            mapObject.transform.SetParent(border.transform, false);
            RawImage mapImage = mapObject.GetComponent<RawImage>();
            mapImage.texture = _texture;
            mapImage.raycastTarget = false;
            UiFactory.SetRect(mapImage.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(300f, 300f));

            // Player arrow in the centre; rotates with facing.
            Image arrow = UiFactory.CreateImage(mapObject.transform, "PlayerArrow",
                UiFactory.AccentColor);
            UiFactory.SetRect(arrow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(18f, 26f));
            arrow.raycastTarget = false;
            _playerArrow = arrow.rectTransform;

            Text label = UiFactory.CreateText(border.transform, "MinimapLabel", "NIKOL  N^", 34,
                TextAnchor.MiddleCenter, UiFactory.TextColor);
            UiFactory.SetRect(label.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 6f), new Vector2(300f, 40f));
        }

        private void LateUpdate()
        {
            Transform focus = GetFocus();
            if (focus == null || _mapCamera == null)
            {
                return;
            }

            _mapCamera.transform.position = new Vector3(
                focus.position.x, ViewHeight, focus.position.z);
            // Look straight down with north (+Z) at the top of the map.
            _mapCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            if (_playerArrow != null)
            {
                float yaw = focus.eulerAngles.y;
                _playerArrow.localRotation = Quaternion.Euler(0f, 0f, -yaw);
            }
        }

        private Transform GetFocus()
        {
            if (VehicleController.CurrentDriven != null)
            {
                return VehicleController.CurrentDriven.transform;
            }

            if (_player == null)
            {
                PlayerController player = FindFirstObjectByType<PlayerController>();
                if (player != null)
                {
                    _player = player.transform;
                }
            }

            return _player;
        }

        private void OnDestroy()
        {
            if (_mapCamera != null)
            {
                _mapCamera.targetTexture = null;
            }

            if (_texture != null)
            {
                _texture.Release();
                Destroy(_texture);
            }
        }
    }
}
