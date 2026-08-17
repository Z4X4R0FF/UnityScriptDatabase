namespace Game.Audio
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Serialization;

    /// <summary>
    /// How a single <see cref="SoundType"/> should sound. Several clips can be listed for one
    /// sound; one is picked at random on every play, which keeps repeated sounds from fatiguing.
    /// </summary>
    [Serializable]
    public class SoundConfig
    {
        [FormerlySerializedAs("clips")]
        public List<AudioClip> Clips = new();

        [FormerlySerializedAs("loop")]
        public bool Loop;

        public SoundChannel Channel = SoundChannel.Sfx;

        [FormerlySerializedAs("overriddenVolume")]
        [Range(0f, 1f)] public float Volume = 1f;

        [FormerlySerializedAs("overriddenPitch")]
        [Range(0.1f, 3f)] public float Pitch = 1f;

        public bool HasClips => Clips != null && Clips.Count > 0;
    }
}
