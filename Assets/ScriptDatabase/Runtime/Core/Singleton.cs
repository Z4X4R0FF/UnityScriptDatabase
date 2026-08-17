namespace Game.Core
{
    using System;
    using UnityEngine;

    /// <summary>
    /// Base class for scene-bound single-instance components.
    /// </summary>
    /// <remarks>
    /// Unity's API is main-thread only, so this type is deliberately not thread safe.
    /// If <see cref="Instance"/> is requested while no instance exists in the scene, one is
    /// created on the fly — which means a missing prefab shows up as a component with default
    /// values rather than as a null reference exception.
    /// </remarks>
    public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        #region Inspector

        [Header("Singleton")]
        [SerializeField] private bool _initializeOnAwake = true;
        [SerializeField] private bool _dontDestroyOnLoad = true;

        #endregion

        #region Fields

        private static T _instance;
        private static bool _applicationIsQuitting;

        /// <summary>Raised right after an instance claims the slot. Cleared instances do not raise it.</summary>
        public static event Action<T> OnInstanceInitialized;

        #endregion

        #region Properties

        public static T Instance
        {
            get
            {
                if (!Application.isPlaying || _applicationIsQuitting)
                    return null;

                if (_instance != null)
                    return _instance;

                _instance = FindAnyObjectByType<T>();

                if (_instance != null)
                    return _instance;

                var singletonObject = new GameObject(typeof(T).Name);

                _instance = singletonObject.AddComponent<T>();
                DontDestroyOnLoad(singletonObject);

                return _instance;
            }
        }

        public static bool HasInstance => _instance != null;

        #endregion

        #region MonoBehaviour

        protected virtual void Awake()
        {
            if (_initializeOnAwake)
                Initialize();
        }

        protected virtual void OnDestroy()
        {
            // Only the object that actually owns the slot may clear it. A duplicate destroying
            // itself in Initialize() must not wipe the live instance.
            if (_instance == this)
                _instance = null;
        }

        protected virtual void OnApplicationQuit()
        {
            _applicationIsQuitting = true;
        }

        #endregion

        #region Private methods

        private void Initialize()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this as T;

            if (_dontDestroyOnLoad)
                DontDestroyOnLoad(gameObject);

            OnInstanceInitialized?.Invoke(_instance);
        }

        #endregion

        #region Protected methods

        /// <summary>Drops the cached instance. Mainly useful when entering play mode with domain reload disabled.</summary>
        protected static void ResetInstance()
        {
            _applicationIsQuitting = false;
            _instance = null;
        }

        #endregion
    }
}
