namespace Game.Audio
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Serialization;

    /// <summary>
    /// Authoring asset for <see cref="AudioManager"/>: the sound table plus pooling and default
    /// volume settings.
    /// </summary>
    /// <remarks>
    /// The table is a list rather than a dictionary because Unity's serializer does not handle
    /// dictionaries — a serialized <c>Dictionary</c> field silently comes back empty at runtime.
    /// <see cref="AudioManager"/> builds the lookup once on startup.
    /// </remarks>
    [CreateAssetMenu(fileName = "AudioConfig", menuName = "Configs/Audio")]
    public class AudioConfig : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public SoundType Type;
            public SoundConfig Config = new();
        }

        [Header("Sounds")]
        [SerializeField] private List<Entry> _sounds = new();

        [Header("Pooling")]
        [Tooltip("Sources created up front, before any sound is requested.")]
        [FormerlySerializedAs("InitialPoolSize")]
        [SerializeField, Min(0)] private int _initialPoolSize = 10;

        [Tooltip("Hard cap on simultaneously playing sources.")]
        [FormerlySerializedAs("MaxPoolSize")]
        [SerializeField, Min(1)] private int _maxPoolSize = 20;

        [Header("Spatial")]
        [Tooltip("Rolloff distance applied to sounds played at a world position.")]
        [SerializeField, Min(0f)] private float _maxDistance3D = 50f;

        [Header("Default volume")]
        [FormerlySerializedAs("DefaultMasterVolume")]
        [SerializeField, Range(0f, 1f)] private float _defaultMasterVolume = 1f;

        [FormerlySerializedAs("DefaultMusicVolume")]
        [SerializeField, Range(0f, 1f)] private float _defaultMusicVolume = 0.7f;

        [FormerlySerializedAs("DefaultSfxVolume")]
        [SerializeField, Range(0f, 1f)] private float _defaultSfxVolume = 1f;

        [FormerlySerializedAs("DefaultUIVolume")]
        [SerializeField, Range(0f, 1f)] private float _defaultUiVolume = 1f;

        public IReadOnlyList<Entry> Sounds => _sounds;

        public int InitialPoolSize => _initialPoolSize;
        public int MaxPoolSize => _maxPoolSize;
        public float MaxDistance3D => _maxDistance3D;

        public float DefaultMasterVolume => _defaultMasterVolume;
        public float DefaultMusicVolume => _defaultMusicVolume;
        public float DefaultSfxVolume => _defaultSfxVolume;
        public float DefaultUiVolume => _defaultUiVolume;

        public float DefaultVolumeOf(SoundChannel channel) =>
            channel switch
            {
                SoundChannel.Music => _defaultMusicVolume,
                SoundChannel.Ui => _defaultUiVolume,
                _ => _defaultSfxVolume,
            };

        private void OnValidate()
        {
            if (_maxPoolSize < _initialPoolSize)
                _maxPoolSize = _initialPoolSize;
        }
    }
}
