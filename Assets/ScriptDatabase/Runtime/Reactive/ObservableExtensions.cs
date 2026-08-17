namespace Game.Reactive
{
    using R3;
    using R3.Triggers;
    using UnityEngine;

    public static class ObservableExtensions
    {
        /// <summary>
        /// Completes the stream when <paramref name="target"/> is disabled. Unlike <c>AddTo</c>,
        /// which lives until the component is destroyed, this makes a subscription follow the
        /// component's enabled state.
        /// </summary>
        public static Observable<T> TakeUntilDisable<T>(this Observable<T> source, MonoBehaviour target) =>
            source.TakeUntil(target.OnDisableAsObservable());
    }
}
