
using System;
using System.Collections;
using System.Collections.Generic;
using AhmedabadLife.Core;
using AhmedabadLife.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AhmedabadLife.Scenes
{
    /// <summary>
    /// Async scene loading with a progress overlay. Double-loads are ignored.
    /// Additive load/unload is ready for streaming Ahmedabad area by area:
    /// each city area will be its own scene loaded on top of Game_Ahmedabad.
    /// </summary>
    public class SceneLoader : SingletonMonoBehaviour<SceneLoader>
    {
        public bool IsLoading { get; private set; }

        public event Action<string> LoadStarted;
        public event Action<float> ProgressChanged;
        public event Action<string> LoadCompleted;

        private LoadingScreenView _loadingView;
        private readonly HashSet<string> _loadedAdditiveScenes = new HashSet<string>();

        protected override void OnSingletonAwake()
        {
            GameObject canvas = UiFactory.CreateCanvas("[LoadingScreen]", 1000);
            DontDestroyOnLoad(canvas);
            _loadingView = canvas.AddComponent<LoadingScreenView>();
            _loadingView.Hide();
        }

        public void LoadScene(string sceneName)
        {
            if (IsLoading || string.IsNullOrEmpty(sceneName))
            {
                return;
            }

            StartCoroutine(LoadSceneRoutine(sceneName));
        }

        public void LoadAreaAdditive(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName) || _loadedAdditiveScenes.Contains(sceneName))
            {
                return;
            }

            StartCoroutine(LoadAdditiveRoutine(sceneName));
        }

        public void UnloadArea(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName) || !_loadedAdditiveScenes.Contains(sceneName))
            {
                return;
            }

            StartCoroutine(UnloadAdditiveRoutine(sceneName));
        }

        public bool IsAreaLoaded(string sceneName)
        {
            return _loadedAdditiveScenes.Contains(sceneName);
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            IsLoading = true;
            LoadStarted?.Invoke(sceneName);
            _loadingView.Show();

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            if (operation == null)
            {
                Debug.LogError("[SceneLoader] Scene not found in Build Settings: " + sceneName);
                _loadingView.Hide();
                IsLoading = false;
                yield break;
            }

            operation.allowSceneActivation = false;
            while (operation.progress < 0.9f)
            {
                ReportProgress(operation.progress / 0.9f);
                yield return null;
            }

            ReportProgress(1f);
            operation.allowSceneActivation = true;

            while (!operation.isDone)
            {
                yield return null;
            }

            _loadedAdditiveScenes.Clear();
            _loadingView.Hide();
            IsLoading = false;
            LoadCompleted?.Invoke(sceneName);
        }

        private IEnumerator LoadAdditiveRoutine(string sceneName)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            if (operation == null)
            {
                Debug.LogError("[SceneLoader] Additive scene not found in Build Settings: " + sceneName);
                yield break;
            }

            while (!operation.isDone)
            {
                yield return null;
            }

            _loadedAdditiveScenes.Add(sceneName);
            LoadCompleted?.Invoke(sceneName);
        }

        private IEnumerator UnloadAdditiveRoutine(string sceneName)
        {
            AsyncOperation operation = SceneManager.UnloadSceneAsync(sceneName);
            if (operation == null)
            {
                _loadedAdditiveScenes.Remove(sceneName);
                yield break;
            }

            while (!operation.isDone)
            {
                yield return null;
            }

            _loadedAdditiveScenes.Remove(sceneName);
        }

        private void ReportProgress(float progress01)
        {
            float clamped = Mathf.Clamp01(progress01);
            _loadingView.SetProgress(clamped);
            ProgressChanged?.Invoke(clamped);
        }
    }
}
