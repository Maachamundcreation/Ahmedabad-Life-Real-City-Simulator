
using UnityEngine;

namespace AhmedabadLife.Core
{
    /// <summary>
    /// Base class for persistent manager components. The first instance wins,
    /// duplicates destroy themselves, and the object survives scene loads.
    /// </summary>
    public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : SingletonMonoBehaviour<T>
    {
        public static T Instance { get; private set; }

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = (T)this;
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
            OnSingletonAwake();
        }

        /// <summary>Called once, after this instance has become the singleton.</summary>
        protected virtual void OnSingletonAwake()
        {
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
