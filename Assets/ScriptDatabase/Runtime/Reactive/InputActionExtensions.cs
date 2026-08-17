namespace Game.Reactive
{
    using R3;
    using UnityEngine.InputSystem;

    /// <summary>
    /// Bridges the Input System's C# events to R3 streams, so input can be composed with the rest
    /// of the reactive pipeline instead of being handled in callbacks.
    /// </summary>
    /// <remarks>https://github.com/neuecc/UniRx/issues/481</remarks>
    public static class InputActionExtensions
    {
        /// <summary>Emits every time the action is performed.</summary>
        public static Observable<InputAction.CallbackContext> PerformedAsObservable(this InputAction action) =>
            Observable.FromEvent<InputAction.CallbackContext>(
                h => action.performed += h,
                h => action.performed -= h
            );

        /// <summary>Emits <c>true</c> when the action is performed and <c>false</c> when it is cancelled.</summary>
        public static Observable<bool> AsObservable(this InputAction action) =>
            Observable.Merge(
                Observable
                    .FromEvent<InputAction.CallbackContext>(
                        h => action.performed += h,
                        h => action.performed -= h
                    )
                    .Select(_ => true),
                Observable
                    .FromEvent<InputAction.CallbackContext>(
                        h => action.canceled += h,
                        h => action.canceled -= h
                    )
                    .Select(_ => false)
            );
    }
}
