namespace Game.Audio
{
    using System;
    using UnityEngine;

    /// <summary>
    /// A volume ramp applied on top of a sound's mixed volume, as a multiplier in [0, 1].
    /// </summary>
    /// <remarks>
    /// Fading a multiplier rather than the source's volume directly is what lets the master and
    /// channel sliders keep working mid-fade: the manager still owns the final value and simply
    /// scales it by whatever the ramp currently is.
    /// </remarks>
    internal sealed class VolumeFade
    {
        private readonly float _from;
        private readonly float _to;
        private readonly float _duration;
        private readonly float _delay;
        private readonly Action _onCompleted;

        private float _elapsed;
        private int _direction = 1;

        /// <param name="delay">Holds at <paramref name="from"/> before the ramp starts.</param>
        /// <param name="onCompleted">Invoked when the ramp reaches <paramref name="to"/>, but not when it is rewound.</param>
        public VolumeFade(ActiveSound sound, float from, float to, float duration, float delay = 0f,
            Action onCompleted = null)
        {
            Sound = sound;

            _from = from;
            _to = to;
            _duration = Mathf.Max(duration, Mathf.Epsilon);
            _delay = Mathf.Max(delay, 0f);
            _onCompleted = onCompleted;

            Multiplier = from;
        }

        public ActiveSound Sound { get; }

        public float Multiplier { get; private set; }

        public bool IsFinished { get; private set; }

        /// <summary>Whether the ramp finished by reaching its target, as opposed to being rewound.</summary>
        public bool ReachedTarget { get; private set; }

        /// <summary>Flips the direction, so a fade-out in flight turns back into a fade-in.</summary>
        public void Reverse() => _direction = -_direction;

        public void Tick(float deltaTime)
        {
            if (IsFinished)
                return;

            _elapsed += deltaTime * _direction;

            float total = _delay + _duration;

            if (_elapsed >= total)
            {
                _elapsed = total;
                Finish(reachedTarget: true);
            }
            else if (_elapsed <= 0f)
            {
                _elapsed = 0f;
                Finish(reachedTarget: false);
            }

            float progress = Mathf.Clamp01((_elapsed - _delay) / _duration);

            Multiplier = Mathf.LerpUnclamped(_from, _to, InOutSine(progress));
        }

        public void InvokeCompleted()
        {
            if (ReachedTarget)
                _onCompleted?.Invoke();
        }

        private void Finish(bool reachedTarget)
        {
            IsFinished = true;
            ReachedTarget = reachedTarget;
        }

        /// <summary>
        /// Sine ease in and out. A linear volume ramp is audible as a hard start and stop, this one is not.
        /// </summary>
        private static float InOutSine(float t) => 0.5f * (1f - Mathf.Cos(Mathf.PI * t));
    }
}
