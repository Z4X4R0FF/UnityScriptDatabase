namespace Game.Audio
{
    using R3;
    using UnityEngine;

    public interface IAudioManager
    {
        ReadOnlyReactiveProperty<float> MasterVolume { get; }
        ReadOnlyReactiveProperty<float> MusicVolume { get; }
        ReadOnlyReactiveProperty<float> SfxVolume { get; }
        ReadOnlyReactiveProperty<float> UiVolume { get; }
        ReadOnlyReactiveProperty<bool> MusicEnabled { get; }
        ReadOnlyReactiveProperty<bool> SoundEnabled { get; }

        /// <param name="position">World position for a 3D sound, or <c>null</c> to play it in 2D.</param>
        void PlaySound(SoundType type, Vector3? position = null, float pitchModifier = 1f, float volumeModifier = 1f);

        void PlaySoundWithFade(SoundType type, float fadeIn, Vector3? position = null,
            float pitchModifier = 1f, float volumeModifier = 1f);

        /// <param name="stopAll">Stops every instance of the sound instead of only the newest one.</param>
        void StopSound(SoundType type, bool stopAll = false);

        void StopAllSounds();
        void PauseAllSounds();
        void ResumeAllSounds();

        void FadeOutSound(SoundType type, float duration, bool thenStop = false);

        /// <summary>Plays a running fade backwards, for example to cancel a fade-out that is still in flight.</summary>
        void ReverseSoundFade(SoundType type);

        /// <param name="delayFadeOut">Holds the outgoing sound at full volume until the incoming one has faded in.</param>
        void CrossfadeSounds(SoundType fromType, SoundType toType, float fadeDuration, bool delayFadeOut = false);

        void ToggleSound(bool enable);
        void ToggleMusic(bool enable);

        void SetChannelVolume(SoundChannel channel, float volume);

        bool IsSoundPlaying(SoundType type);
    }
}
