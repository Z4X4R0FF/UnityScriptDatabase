namespace Game.Extensions
{
    using UnityEngine;

    public static class TransformExtensions
    {
        public static void SetXY(this Transform transform, Vector2 xy) =>
            transform.position = transform.position.WithXY(xy);

        public static void SetZ(this Transform transform, float z) =>
            transform.position = transform.position.WithZ(z);

        /// <summary>
        /// Destroys every direct child. Iterates backwards because <see cref="Object.Destroy"/>
        /// is deferred but the hierarchy is re-indexed as children are removed.
        /// </summary>
        public static void DestroyChildren(this Transform transform)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Object.Destroy(transform.GetChild(i).gameObject);
        }

        /// <summary>Edit-time counterpart of <see cref="DestroyChildren"/>.</summary>
        public static void DestroyChildrenImmediate(this Transform transform)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }
}
