namespace Game.Reactive
{
    using R3;
    using UnityEngine;

    /// <summary>
    /// Turns the collision messages of a rigidbody into observable streams, so the reacting logic
    /// does not have to live on the colliding <see cref="GameObject"/>.
    /// </summary>
    /// <remarks>
    /// Collision messages are delivered to the <see cref="Rigidbody"/>'s game object, so attach
    /// this next to the rigidbody rather than next to the colliders.
    /// </remarks>
    public class CollisionObserver : MonoBehaviour
    {
        private readonly Subject<Collision> _collisionEntered = new();
        private readonly Subject<Collision> _collisionExited = new();

        public Observable<Collision> CollisionEntered => _collisionEntered;
        public Observable<Collision> CollisionExited => _collisionExited;

        private void OnCollisionEnter(Collision other) => _collisionEntered.OnNext(other);

        private void OnCollisionExit(Collision other) => _collisionExited.OnNext(other);

        private void OnDestroy()
        {
            _collisionEntered.Dispose();
            _collisionExited.Dispose();
        }
    }
}
