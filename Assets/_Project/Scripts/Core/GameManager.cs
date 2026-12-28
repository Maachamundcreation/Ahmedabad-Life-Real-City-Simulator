
using System;
using AhmedabadLife.Economy;
using AhmedabadLife.Jobs;
using AhmedabadLife.Player;
using AhmedabadLife.Save;
using AhmedabadLife.Scenes;
using AhmedabadLife.World;
using UnityEngine;

namespace AhmedabadLife.Core
{
    /// <summary>
    /// Owns the high-level game flow: state, pause, new game / continue,
    /// playtime, and saving the registered player's life. Multiplayer will
    /// later sit beside this class; single-player flow stays unchanged.
    /// </summary>
    public class GameManager : SingletonMonoBehaviour<GameManager>
    {
        public GameState CurrentState { get; private set; } = GameState.Boot;
        public SaveData CurrentSave { get; private set; }
        public bool ShouldApplySaveOnSpawn { get; private set; }

        public event Action<GameState, GameState> StateChanged;

        private PlayerController _player;

        private void Start()
        {
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadStarted += OnSceneLoadStarted;
            }
        }

        protected override void OnDestroy()
        {
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadStarted -= OnSceneLoadStarted;
            }

            base.OnDestroy();
        }

        private void Update()
        {
            if (CurrentState == GameState.Playing && CurrentSave != null)
            {
                CurrentSave.playTimeSeconds += Time.deltaTime;
            }
        }

        public void SetState(GameState newState)
        {
            if (CurrentState == newState)
            {
                return;
            }

            GameState previous = CurrentState;
            CurrentState = newState;
            StateChanged?.Invoke(previous, newState);
        }

        public void StartNewGame(string playerName, ProfessionType profession)
        {
            CurrentSave = SaveData.CreateNew(playerName, profession);
            ApplySaveToManagers(CurrentSave);
            SaveSystem.Save(CurrentSave, SaveSystem.DefaultSlot);
            ShouldApplySaveOnSpawn = true;
            LoadGameScene();
        }

        public bool ContinueGame()
        {
            if (!SaveSystem.Load(SaveSystem.DefaultSlot, out SaveData data))
            {
                Debug.LogWarning("[GameManager] Continue pressed but no readable save exists.");
                return false;
            }

            CurrentSave = data;
            ApplySaveToManagers(CurrentSave);
            ShouldApplySaveOnSpawn = true;
            LoadGameScene();
            return true;
        }

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(SceneNames.MainMenu);
            }
        }

        public void PauseGame()
        {
            if (CurrentState != GameState.Playing)
            {
                return;
            }

            Time.timeScale = 0f;
            SetState(GameState.Paused);
        }

        public void ResumeGame()
        {
            if (CurrentState != GameState.Paused)
            {
                return;
            }

            Time.timeScale = 1f;
            SetState(GameState.Playing);
        }

        public void RegisterPlayer(PlayerController player)
        {
            _player = player;

            if (player == null)
            {
                return;
            }

            PlayerNeeds needs = player.GetComponent<PlayerNeeds>();
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.RegisterPlayer(player.Stats);
            }

            if (JobManager.Instance != null)
            {
                JobManager.Instance.RegisterPlayer(player.Stats, needs);
            }
        }

        public void ClearPendingSpawn()
        {
            ShouldApplySaveOnSpawn = false;
        }

        /// <summary>Writes the current life (stats, money, position) to the save slot.</summary>
        public bool SaveCurrentGame()
        {
            if (CurrentSave == null)
            {
                return false;
            }

            if (_player != null)
            {
                _player.Stats.WriteToSaveData(CurrentSave);
                CurrentSave.playerPosition = SerializableVector3.FromVector3(_player.transform.position);
                CurrentSave.playerYaw = _player.transform.eulerAngles.y;
            }

            if (GameClock.Instance != null)
            {
                GameClock.Instance.WriteToSaveData(CurrentSave);
            }

            if (JobManager.Instance != null)
            {
                JobManager.Instance.WriteToSaveData(CurrentSave);
            }

            if (AreaManager.Instance != null)
            {
                AreaManager.Instance.WriteToSaveData(CurrentSave);
            }

            return SaveSystem.Save(CurrentSave, SaveSystem.DefaultSlot);
        }

        public void QuitGame()
        {
            SaveCurrentGame();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>Pushes clock/job/area state from a save into the persistent managers.</summary>
        private void ApplySaveToManagers(SaveData data)
        {
            if (GameClock.Instance != null)
            {
                GameClock.Instance.ApplySaveData(data);
            }

            if (JobManager.Instance != null)
            {
                JobManager.Instance.ApplySaveData(data);
            }

            if (AreaManager.Instance != null)
            {
                AreaManager.Instance.ApplySaveData(data);
            }
        }

        private void LoadGameScene()
        {
            Time.timeScale = 1f;
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(SceneNames.GameAhmedabad);
            }
        }

        private void OnSceneLoadStarted(string sceneName)
        {
            SetState(GameState.Loading);
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && CurrentState == GameState.Playing)
            {
                SaveCurrentGame();
            }
        }
    }
}
