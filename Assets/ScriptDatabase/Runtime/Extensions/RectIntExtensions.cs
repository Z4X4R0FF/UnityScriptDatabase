namespace Game.Extensions
{
    using UnityEngine;

    /// <summary>
    /// Grid-friendly <see cref="RectInt"/> operations that Unity does not ship with.
    /// </summary>
    public static class RectIntExtensions
    {
        /// <summary>
        /// Overlapping area of two rectangles. The result has a negative size when the
        /// rectangles do not intersect, so check <see cref="RectInt.width"/>/<see cref="RectInt.height"/>
        /// before using it.
        /// </summary>
        public static RectInt Intersection(this RectInt rect, RectInt other)
        {
            Vector2Int min = Vector2Int.Max(rect.min, other.min);
            Vector2Int max = Vector2Int.Min(rect.max, other.max);

            return new RectInt(min, max - min);
        }

        public static RectInt Shrink(this RectInt r, int shrink = 1) => r.Grow(-shrink);

        public static RectInt Grow(this RectInt r, int extent = 1) => r.Grow(Vector2Int.one * extent);

        public static RectInt Grow(this RectInt r, int extentX, int extentY) =>
            r.Grow(new Vector2Int(extentX, extentY));

        public static RectInt Grow(this RectInt r, Vector2Int extent) => r.Grow(extent, extent);

        /// <summary>Expands the rectangle by a separate amount on the min and max sides.</summary>
        public static RectInt Grow(this RectInt r, Vector2Int extentMin, Vector2Int extentMax) =>
            new RectInt(r.min - extentMin, r.size + extentMin + extentMax);
    }
}
