namespace Game.UI
{
    using System;
    using R3;
    using UnityEngine;
    using UnityEngine.Events;
    using UnityEngine.UI;

    /// <summary>
    /// Fires an event once a button is tapped a number of times in quick succession — the usual
    /// way to hide a debug menu behind a logo that players will not trip over by accident.
    /// </summary>
    public class MultiTapTrigger : MonoBehaviour
    {
        [SerializeField] private int _times = 10;
        [SerializeField] private float _resetTime = 0.5f;
        [SerializeField] private Button _button;
        [SerializeField] private UnityEvent _event;

        private int _counter;

        private void Start()
        {
            if (_button == null)
            {
                Debug.LogError($"{nameof(MultiTapTrigger)} on {name} has no button assigned", this);
                return;
            }

            _button.OnClickAsObservable()
                .SelectMany(_ => TapWindow())
                .Switch()
                .Subscribe(OnTapOrReset)
                .AddTo(this);
        }

        /// <summary>
        /// A tap emits <c>false</c> immediately and then <c>true</c> once the window expires.
        /// Feeding these through <c>Switch</c> means the next tap cancels the pending reset.
        /// </summary>
        private Observable<Observable<bool>> TapWindow() =>
            Observable.Concat(
                Observable.Return(Observable.Return(false)),
                // Delay runs on unscaled time, so the combo still works while the game is paused.
                Observable.Return(Observable.Return(true).Delay(TimeSpan.FromSeconds(_resetTime)))
            );

        private void OnTapOrReset(bool isReset)
        {
            if (isReset)
            {
                _counter = 0;
                return;
            }

            _counter++;

            if (_counter < _times)
                return;

            _counter = 0;
            _event.Invoke();
        }
    }
}
