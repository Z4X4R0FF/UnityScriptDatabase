namespace Game.Audio
{
    using System;
    using System.Collections.Generic;
    using Game.Core;
    using Game.Extensions;
    using Game.Reactive;
    using R3;
    using UnityEngine;
    using UnityEngine.Audio;

    /// <summary>
    /// Pooled audio playback driven by an <see cref="AudioConfig"/> asset.
    /// </summary>
    /// <remarks>
    /// Sources are recycled through a fixed-size pool so that playing a sound never allocates a
    /// <see cref="GameObject"/> mid-gameplay. Volume is a product of the master level, the level of
    /// the sound's <see cref="SoundChannel"/> and any running <see cref="VolumeFade"/>, all exposed
    /// as observables so a settings screen can bind to them directly.
    /// </remarks>
    public class AudioManager : Singleton<AudioManager>, IAudioManager
    {
        #region Inspector

        [Header("Audio")]
        [SerializeField] private AudioMixerGroup _mixerGroup;
        [SerializeField] private AudioConfig _audioConfig;

        [Tooltip("Played once the manager is initialised. Leave as None to start silent.")]
        [SerializeField] private SoundType _playOnStart = SoundType.None;

        [Tooltip("Keep fades running while the game is paused — audio usually should not freeze with timeScale.")]
        [SerializeField] private bool _fadeInUnscaledTime = true;

        #endregion

        #region Fields

        private readonly Dictionary<SoundType, SoundConfig> _configs = new();
        private readonly List<ActiveSound> _activeSounds = new();

        private readonly Dictionary<SoundType, VolumeFade> _activeFades = new();
        private readonly List<SoundType> _finishedFades = new();

        private readonly Queue<AudioSource> _pool = new();
        private readonly HashSet<AudioSource> _pooled = new();

        private readonly CompositeDisposable _disposables = new();

        private readonly ReactiveProperty<float> _masterVolume = new(1f);
        private readonly ReactiveProperty<float> _musicVolume = new(1f);
        private readonly ReactiveProperty<float> _sfxVolume = new(1f);
        private readonly ReactiveProperty<float> _uiVolume = new(1f);
        private readonly ReactiveProperty<bool> _musicEnabled = new(true);
        private readonly ReactiveProperty<bool> _soundEnabled = new(true);

        private Transform _sourceRoot;
        private int _createdSourceCount;

        #endregion

        #region Properties

        public ReadOnlyReactiveProperty<float> MasterVolume => _masterVolume;
        public ReadOnlyReactiveProperty<float> MusicVolume => _musicVolume;
        public ReadOnlyReactiveProperty<float> SfxVolume => _sfxVolume;
        public ReadOnlyReactiveProperty<float> UiVolume => _uiVolume;
        public ReadOnlyReactiveProperty<bool> MusicEnabled => _musicEnabled;
        public ReadOnlyReactiveProperty<bool> SoundEnabled => _soundEnabled;

        #endregion

        #region MonoBehaviour

        private void Start()
        {
            if (_audioConfig == null)
            {
                Debug.LogError($"{nameof(AudioManager)} has no {nameof(AudioConfig)} assigned", this);
                enabled = false;
                return;
            }

            CreateSourceRoot();
            LoadSoundConfigs();
            LoadVolumeSettings();
            WarmUpPool();

            Observable
                .EveryUpdate()
                .Subscribe(_ => TickFades(_fadeInUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime))
                .AddTo(_disposables);

            if (_playOnStart != SoundType.None)
                PlaySound(_playOnStart);
        }

        protected override void OnDestroy()
        {
            _disposables.Dispose();
            StopAllSounds();
            DrainPool();

            base.OnDestroy();
        }

        #endregion

        #region Playback

        public void PlaySound(SoundType type, Vector3? position = null, float pitchModifier = 1f,
            float volumeModifier = 1f)
        {
            if (!_configs.TryGetValue(type, out SoundConfig config))
            {
                Debug.LogWarning($"Sound {type} is missing from {nameof(AudioConfig)}", this);
                return;
            }

            if (!config.HasClips)
            {
                Debug.LogWarning($"Sound {type} has no clips assigned", this);
                return;
            }

            // Music is exclusive: a new track replaces the running one instead of layering on it.
            if (config.Channel == SoundChannel.Music)
                StopChannel(SoundChannel.Music);

            AudioSource source = RentAudioSource();

            if (source == null)
                return;

            SetupAudioSource(source, config, position, pitchModifier);

            var activeSound = new ActiveSound(source, type, config.Channel, config.Volume * volumeModifier);

            _activeSounds.Add(activeSound);
            ApplyVolume(activeSound);

            source.Play();

            if (!config.Loop)
                ReleaseWhenFinished(activeSound);
        }

        public void PlaySoundWithFade(SoundType type, float fadeIn, Vector3? position = null,
            float pitchModifier = 1f, float volumeModifier = 1f)
        {
            PlaySound(type, position, pitchModifier, volumeModifier);

            if (fadeIn <= 0f)
                return;

            ActiveSound sound = GetActiveSound(type);

            if (sound == null)
                return;

            StartFade(new VolumeFade(sound, from: 0f, to: 1f, duration: fadeIn));
        }

        public void StopSound(SoundType type, bool stopAll = false)
        {
            KillFade(type);

            for (int i = _activeSounds.Count - 1; i >= 0; i--)
            {
                ActiveSound sound = _activeSounds[i];

                if (sound.Type != type || !sound.IsActive)
                    continue;

                Release(sound);

                if (!stopAll)
                    return;
            }
        }

        public void StopAllSounds()
        {
            _activeFades.Clear();

            for (int i = _activeSounds.Count - 1; i >= 0; i--)
                Release(_activeSounds[i]);

            _activeSounds.Clear();
        }

        public void PauseAllSounds()
        {
            foreach (ActiveSound sound in _activeSounds)
            {
                if (sound.IsActive && sound.Source != null)
                    sound.Source.Pause();
            }
        }

        public void ResumeAllSounds()
        {
            foreach (ActiveSound sound in _activeSounds)
            {
                if (sound.IsActive && sound.Source != null)
                    sound.Source.UnPause();
            }
        }

        public bool IsSoundPlaying(SoundType type)
        {
            foreach (ActiveSound sound in _activeSounds)
            {
                if (sound.Type == type && sound.IsPlaying)
                    return true;
            }

            return false;
        }

        #endregion

        #region Fading

        public void FadeOutSound(SoundType type, float duration, bool thenStop = false)
        {
            ActiveSound sound = GetActiveSound(type);

            if (sound == null || !sound.IsPlaying)
                return;

            StartFade(new VolumeFade(
                sound,
                from: CurrentMultiplier(sound),
                to: 0f,
                duration: duration,
                onCompleted: thenStop ? (Action)(() => StopSound(type)) : null));
        }

        public void ReverseSoundFade(SoundType type)
        {
            if (_activeFades.TryGetValue(type, out VolumeFade fade))
                fade.Reverse();
        }

        public void CrossfadeSounds(SoundType fromType, SoundType toType, float fadeDuration,
            bool delayFadeOut = false)
        {
            ActiveSound fromSound = GetActiveSound(fromType);

            PlaySoundWithFade(toType, fadeDuration);

            if (fromSound == null || !fromSound.IsPlaying)
                return;

            StartFade(new VolumeFade(
                fromSound,
                from: CurrentMultiplier(fromSound),
                to: 0f,
                duration: fadeDuration,
                delay: delayFadeOut ? fadeDuration : 0f,
                onCompleted: () => StopSound(fromType)));
        }

        private void StartFade(VolumeFade fade)
        {
            _activeFades[fade.Sound.Type] = fade;
            ApplyVolume(fade.Sound);
        }

        private void KillFade(SoundType type) => _activeFades.Remove(type);

        private void TickFades(float deltaTime)
        {
            if (_activeFades.Count == 0)
                return;

            _finishedFades.Clear();

            foreach (KeyValuePair<SoundType, VolumeFade> pair in _activeFades)
            {
                pair.Value.Tick(deltaTime);
                ApplyVolume(pair.Value.Sound);

                if (pair.Value.IsFinished)
                    _finishedFades.Add(pair.Key);
            }

            // Completion callbacks stop sounds, which mutates the dictionary — so they only run
            // once iteration is over.
            foreach (SoundType type in _finishedFades)
            {
                if (!_activeFades.TryGetValue(type, out VolumeFade fade))
                    continue;

                _activeFades.Remove(type);
                fade.InvokeCompleted();
            }
        }

        /// <summary>The fade multiplier currently applied to a sound, or 1 when it is not fading.</summary>
        private float CurrentMultiplier(ActiveSound sound) =>
            _activeFades.TryGetValue(sound.Type, out VolumeFade fade) && fade.Sound == sound
                ? fade.Multiplier
                : 1f;

        #endregion

        #region Volume

        public void ToggleSound(bool enable) => _soundEnabled.Value = enable;

        public void ToggleMusic(bool enable) => _musicEnabled.Value = enable;

        public void SetChannelVolume(SoundChannel channel, float volume)
        {
            volume = Mathf.Clamp01(volume);

            switch (channel)
            {
                case SoundChannel.Music:
                    _musicVolume.Value = volume;
                    break;
                case SoundChannel.Ui:
                    _uiVolume.Value = volume;
                    break;
                default:
                    _sfxVolume.Value = volume;
                    break;
            }
        }

        private void LoadVolumeSettings()
        {
            _masterVolume.Value = _audioConfig.DefaultMasterVolume;
            _musicVolume.Value = _audioConfig.DefaultMusicVolume;
            _sfxVolume.Value = _audioConfig.DefaultSfxVolume;
            _uiVolume.Value = _audioConfig.DefaultUiVolume;

            _masterVolume.Subscribe(_ => ApplyVolumeToAll()).AddTo(_disposables);
            _musicVolume.Subscribe(_ => ApplyVolumeToAll()).AddTo(_disposables);
            _sfxVolume.Subscribe(_ => ApplyVolumeToAll()).AddTo(_disposables);
            _uiVolume.Subscribe(_ => ApplyVolumeToAll()).AddTo(_disposables);

            // Muting is modelled as "volume goes to zero", so a mute toggle and a volume slider
            // cannot end up disagreeing about what the player should hear.
            _soundEnabled
                .Subscribe(enabled => _masterVolume.Value = enabled ? _audioConfig.DefaultMasterVolume : 0f)
                .AddTo(_disposables);

            _musicEnabled
                .Subscribe(enabled => _musicVolume.Value = enabled ? _audioConfig.DefaultMusicVolume : 0f)
                .AddTo(_disposables);
        }

        private void ApplyVolumeToAll()
        {
            foreach (ActiveSound sound in _activeSounds)
            {
                if (sound.IsActive)
                    ApplyVolume(sound);
            }
        }

        private void ApplyVolume(ActiveSound sound) =>
            sound.ApplyVolume(_masterVolume.CurrentValue * ChannelVolume(sound.Channel) * CurrentMultiplier(sound));

        private float ChannelVolume(SoundChannel channel) =>
            channel switch
            {
                SoundChannel.Music => _musicVolume.CurrentValue,
                SoundChannel.Ui => _uiVolume.CurrentValue,
                _ => _sfxVolume.CurrentValue,
            };

        #endregion

        #region Pooling

        private void CreateSourceRoot()
        {
            _sourceRoot = new GameObject("AudioSources").transform;
            _sourceRoot.SetParent(transform, worldPositionStays: false);
        }

        private void WarmUpPool()
        {
            for (int i = 0; i < _audioConfig.InitialPoolSize; i++)
                _pool.Enqueue(Track(CreateAudioSource()));
        }

        private AudioSource CreateAudioSource()
        {
            var go = new GameObject($"AudioSource_{_createdSourceCount++}");
            go.transform.SetParent(_sourceRoot, worldPositionStays: false);

            AudioSource source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;

            return source;
        }

        private AudioSource Track(AudioSource source)
        {
            _pooled.Add(source);
            return source;
        }

        private AudioSource RentAudioSource()
        {
            while (_pool.Count > 0)
            {
                AudioSource source = _pool.Dequeue();
                _pooled.Remove(source);

                if (source != null)
                    return source;
            }

            if (_activeSounds.Count < _audioConfig.MaxPoolSize)
                return CreateAudioSource();

            Debug.LogWarning($"Audio source limit of {_audioConfig.MaxPoolSize} reached, sound dropped", this);
            return null;
        }

        /// <summary>Stops a sound, hands its source back to the pool and forgets the sound.</summary>
        private void Release(ActiveSound sound)
        {
            // Drop the fade only if it belongs to this exact sound — another instance of the same
            // type may still be fading on a different source.
            if (_activeFades.TryGetValue(sound.Type, out VolumeFade fade) && fade.Sound == sound)
                _activeFades.Remove(sound.Type);

            sound.Stop();

            AudioSource source = sound.Source;

            if (source != null)
            {
                source.clip = null;

                if (_pooled.Add(source))
                    _pool.Enqueue(source);
            }

            _activeSounds.Remove(sound);
        }

        private void DrainPool()
        {
            while (_pool.Count > 0)
            {
                AudioSource source = _pool.Dequeue();

                if (source != null)
                    Destroy(source.gameObject);
            }

            _pooled.Clear();
        }

        #endregion

        #region Private

        private void LoadSoundConfigs()
        {
            _configs.Clear();

            foreach (AudioConfig.Entry entry in _audioConfig.Sounds)
            {
                if (!_configs.TryAdd(entry.Type, entry.Config))
                    Debug.LogWarning($"Duplicate sound {entry.Type} in {_audioConfig.name}, ignoring the later one",
                        _audioConfig);
            }
        }

        private void SetupAudioSource(AudioSource source, SoundConfig config, Vector3? position, float pitchModifier)
        {
            source.outputAudioMixerGroup = _mixerGroup;
            source.clip = config.Clips.Random();
            source.pitch = config.Pitch * pitchModifier;
            source.loop = config.Loop;

            bool is3D = position.HasValue;

            source.spatialBlend = is3D ? 1f : 0f;

            if (is3D)
            {
                source.transform.position = position.Value;
                source.rolloffMode = AudioRolloffMode.Logarithmic;
                source.maxDistance = _audioConfig.MaxDistance3D;
            }
            else
            {
                source.transform.localPosition = Vector3.zero;
            }
        }

        /// <summary>
        /// Returns the source once the clip is over. Playback length scales with pitch, so a
        /// pitched-up sound must be reclaimed sooner than the clip's nominal length.
        /// </summary>
        private void ReleaseWhenFinished(ActiveSound sound)
        {
            float pitch = Mathf.Abs(sound.Source.pitch);
            float clipLength = sound.Source.clip.length;
            float lifetime = pitch > Mathf.Epsilon ? clipLength / pitch : clipLength;

            Observable
                .Timer(TimeSpan.FromSeconds(lifetime))
                .TakeUntilDisable(this)
                .Subscribe(_ =>
                {
                    if (sound.IsActive)
                        Release(sound);
                })
                .AddTo(_disposables);
        }

        private void StopChannel(SoundChannel channel)
        {
            for (int i = _activeSounds.Count - 1; i >= 0; i--)
            {
                ActiveSound sound = _activeSounds[i];

                if (sound.Channel == channel && sound.IsActive)
                    Release(sound);
            }
        }

        /// <summary>Newest still-playing instance of a sound, since that is the one a fade should act on.</summary>
        private ActiveSound GetActiveSound(SoundType type)
        {
            for (int i = _activeSounds.Count - 1; i >= 0; i--)
            {
                ActiveSound sound = _activeSounds[i];

                if (sound.Type == type && sound.IsActive && sound.Source != null)
                    return sound;
            }

            return null;
        }

        #endregion
    }
}
