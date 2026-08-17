namespace Game.Utilities
{
    using System;

    public interface IEmitter
    {
        void SetTime(double time, double deltaTime);
        bool CanEmit(double delay);
        void Emit(double delay);
    }

    /// <summary>
    /// Sub-frame emission scheduler. A frame is a budget of <c>deltaTime</c> seconds; every
    /// emission spends <c>delay</c> seconds of it, so several emissions can happen within one
    /// frame and the leftover time carries over instead of being rounded away.
    /// </summary>
    /// <example>
    /// <code>
    /// _emitter.SetTime(Time.timeAsDouble, Time.deltaTime);
    /// while (_emitter.CanEmit(_spawnInterval))
    /// {
    ///     _emitter.Emit(_spawnInterval);
    ///     Spawn();
    /// }
    /// </code>
    /// </example>
    public struct Emitter : IEmitter
    {
        private double _time;
        private double _deltaTime;
        private double _frameTimeRemained;
        private double _timeLastEmit;

        /// <summary>Time already spent by emissions in the current frame.</summary>
        public double AccumulatedTime => _timeLastEmit - _time;

        public void SetTime(double time, double deltaTime)
        {
            _time = time;

            _deltaTime = deltaTime;
            _frameTimeRemained = deltaTime;
        }

        public bool CanEmit(double delay) => _frameTimeRemained - AccumulatedTime >= delay;

        public void Emit(double delay)
        {
            double consumption = Math.Max(0.0, delay + AccumulatedTime);

            _frameTimeRemained = _deltaTime - consumption;
            _timeLastEmit = _time + consumption;
        }
    }
}
