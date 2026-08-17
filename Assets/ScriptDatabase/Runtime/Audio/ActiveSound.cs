namespace Game.Audio
{
    using UnityEngine;

    /// <summary>
    /// A sound currently owned by a pooled <see cref="AudioSource"/>. Remembers the volume the
    /// sound was authored with, so channel and master volume changes can be re-applied on top of
    /// it without the original value being lost.
    /// </summary>
    public class ActiveSound
    {
        public ActiveSound(AudioSource source, SoundType type, SoundChannel channel, float baseVolume)
        {
            Source = source;
            Type = type;
            Channel = channel;
            BaseVolume = baseVolume;
        }

        public AudioSource Source { get; }
        public SoundType Type { get; }
        public SoundChannel Channel { get; }
        public float BaseVolume { get; }

        public bool IsActive { get; private set; } = true;

        public bool IsPlaying => IsActive && Source != null && Source.isPlaying;

        public void ApplyVolume(float channelVolume)
        {
            if (Source != null)
                Source.volume = BaseVolume * channelVolume;
        }

        public void Stop()
        {
            if (Source != null)
                Source.Stop();

            IsActive = false;
        }
    }
}
