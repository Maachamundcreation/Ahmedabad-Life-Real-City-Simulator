using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// Drives the sun (directional light) and ambient light from GameClock.
    /// Gradients are defined in code so the cycle works before any art
    /// assets exist; tune the key colours here as the city art improves.
    /// Lives in the game scene, not in the persistent managers.
    /// </summary>
    public class DayNightController : MonoBehaviour
    {
        [SerializeField] private Light sun;
        [SerializeField] private float maxSunIntensity = 1.25f;
        [SerializeField] private float minSunIntensity = 0.05f;

        private Gradient _sunColor;
        private Gradient _ambientColor;
        private bool _subscribed;

        public void SetSun(Light value)
        {
            sun = value;
        }

        private void Awake()
        {
            BuildGradients();
            if (sun == null)
            {
                sun = FindFirstObjectByType<Light>();
            }
        }

        private void Start()
        {
            if (GameClock.Instance != null)
            {
                GameClock.Instance.TimeOfDayChanged += ApplyTimeOfDay;
                _subscribed = true;
                ApplyTimeOfDay(GameClock.Instance.TimeOfDay01);
            }
        }

        private void OnDestroy()
        {
            if (_subscribed && GameClock.Instance != null)
            {
                GameClock.Instance.TimeOfDayChanged -= ApplyTimeOfDay;
            }
        }

        public void ApplyTimeOfDay(float timeOfDay01)
        {
            float t = Mathf.Repeat(timeOfDay01, 1f);

            // Sun angle: 06:00 sunrise at horizon, 12:00 overhead,
            // 18:00 sunset, below horizon at night.
            float sunAngle = t * 360f - 90f;
            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(sunAngle, -30f, 0f);
                float daylight = Mathf.Clamp01(Mathf.Sin(t * Mathf.PI * 2f - Mathf.PI * 0.5f) * 0.5f + 0.5f);
                // Sharpen the curve so midday is bright and night is truly dark.
                daylight = Mathf.Pow(daylight, 1.4f);
                sun.intensity = Mathf.Lerp(minSunIntensity, maxSunIntensity, daylight);
                sun.color = _sunColor.Evaluate(t);
                sun.shadows = daylight > 0.08f ? LightShadows.Soft : LightShadows.None;
            }

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = _ambientColor.Evaluate(t);
        }

        private void BuildGradients()
        {
            _sunColor = new Gradient();
            _sunColor.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.25f, 0.32f, 0.55f), 0f),    // midnight
                    new GradientColorKey(new Color(1f, 0.55f, 0.30f), 0.25f),     // 06:00 sunrise
                    new GradientColorKey(new Color(1f, 0.96f, 0.88f), 0.5f),      // noon
                    new GradientColorKey(new Color(1f, 0.50f, 0.28f), 0.75f),     // 18:00 sunset
                    new GradientColorKey(new Color(0.25f, 0.32f, 0.55f), 1f)      // midnight
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

            _ambientColor = new Gradient();
            _ambientColor.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.10f, 0.12f, 0.22f), 0f),
                    new GradientColorKey(new Color(0.45f, 0.38f, 0.34f), 0.25f),
                    new GradientColorKey(new Color(0.62f, 0.66f, 0.72f), 0.5f),
                    new GradientColorKey(new Color(0.42f, 0.34f, 0.32f), 0.75f),
                    new GradientColorKey(new Color(0.10f, 0.12f, 0.22f), 1f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        }
    }
}
