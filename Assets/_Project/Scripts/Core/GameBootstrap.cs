
using AhmedabadLife.Audio;
using AhmedabadLife.Input;
using AhmedabadLife.Performance;
using AhmedabadLife.Scenes;
using AhmedabadLife.Settings;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AhmedabadLife.Core
{
    /// <summary>
    /// Entry point. The Bootstrap scene contains only this component; it
    /// creates every persistent manager in a fixed order, then loads the
    /// main menu. EnsureManagers is also called by menu/player code so
    /// pressing Play directly in MainMenu or Game_Ahmedabad still works
    /// during development.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            EnsureManagers();
        }

        private void Start()
        {
            if (SceneManager.GetActiveScene().name == SceneNames.Bootstrap
                && GameManager.Instance != null)
            {
                GameManager.Instance.LoadMainMenu();
            }
        }

        public static void EnsureManagers()
        {
            if (GameManager.Instance != null)
            {
                return;
            }

            GameObject root = new GameObject("[Managers]");
            // Order matters: settings first (others read them), then flow,
            // scenes, input, audio, and finally device optimization.
            root.AddComponent<SettingsManager>();
            root.AddComponent<GameManager>();
            root.AddComponent<SceneLoader>();
            root.AddComponent<MobileInputManager>();
            root.AddComponent<AudioManager>();
            root.AddComponent<AndroidOptimizer>();
        }
    }
}
