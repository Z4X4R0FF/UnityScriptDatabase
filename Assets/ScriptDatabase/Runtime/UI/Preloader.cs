namespace Game.UI
{
    using System.Collections;
    using UnityEngine;
    using UnityEngine.Serialization;

    /// <summary>
    /// Stepped spinner for loading indicators. Rotates in discrete ticks rather than continuously,
    /// which reads as intentional at low frame rates instead of looking like a stutter.
    /// </summary>
    public class Preloader : MonoBehaviour
    {
        [SerializeField] private int _angleByTick = 45;
        [SerializeField] private float _tickDuration = 0.1f;
        [FormerlySerializedAs("_rotateOnStart")]
        [SerializeField] private bool _rotateOnEnable = true;

        [Tooltip("Keep spinning while the game is paused — a loading screen usually runs at timeScale 0.")]
        [SerializeField] private bool _useUnscaledTime = true;

        private Coroutine _rotation;

        private void OnEnable()
        {
            if (_rotateOnEnable)
                SetRotating(true);
        }

        private void OnDisable() => SetRotating(false);

        public void SetRotating(bool rotating)
        {
            if (_rotation != null)
            {
                StopCoroutine(_rotation);
                _rotation = null;
            }

            if (rotating && isActiveAndEnabled)
                _rotation = StartCoroutine(Rotate());
        }

        private IEnumerator Rotate()
        {
            // Both instructions are allocated once and reused. WaitForSeconds is stateless, while
            // WaitForSecondsRealtime latches its deadline and has to be reset before every reuse.
            var scaledWait = new WaitForSeconds(_tickDuration);
            var realtimeWait = new WaitForSecondsRealtime(_tickDuration);

            while (true)
            {
                transform.rotation *= Quaternion.Euler(0f, 0f, _angleByTick);

                if (!_useUnscaledTime)
                {
                    yield return scaledWait;
                    continue;
                }

                realtimeWait.Reset();
                yield return realtimeWait;
            }
        }
    }
}
