namespace Game.Diagnostics
{
    using TMPro;
    using UnityEngine;

    /// <summary>
    /// On-screen frame rate readout, averaged over a sliding window so the number stays readable
    /// instead of flickering with every frame spike.
    /// </summary>
    /// <remarks>
    /// Uses unscaled delta time, so pausing the game does not make the counter read zero.
    /// </remarks>
    public class FpsCounter : MonoBehaviour
    {
        private const int SampleCount = 30;

        [SerializeField] private TextMeshProUGUI _text;

        private readonly float[] _samples = new float[SampleCount];

        private int _sampleIndex;
        private int _filledSamples;
        private int _displayedFps = -1;

        private void Update()
        {
            AddSample(Time.unscaledDeltaTime);

            int fps = Mathf.RoundToInt(1f / AverageDeltaTime());

            // Assigning the same text still rebuilds the mesh, and ToString allocates —
            // both are skipped while the value holds steady.
            if (fps == _displayedFps)
                return;

            _displayedFps = fps;

            if (_text != null)
                _text.SetText("{0}", fps);
        }

        private void AddSample(float deltaTime)
        {
            _samples[_sampleIndex] = deltaTime;
            _sampleIndex = (_sampleIndex + 1) % SampleCount;

            if (_filledSamples < SampleCount)
                _filledSamples++;
        }

        private float AverageDeltaTime()
        {
            float total = 0f;

            for (int i = 0; i < _filledSamples; i++)
                total += _samples[i];

            return total / _filledSamples;
        }
    }
}
