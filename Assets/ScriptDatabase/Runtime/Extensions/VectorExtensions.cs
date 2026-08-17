namespace Game.Extensions
{
    using UnityEngine;

    /// <summary>
    /// Component-wise helpers, swizzles and non-destructive "With*" setters for Unity vector types.
    /// </summary>
    public static class VectorExtensions
    {
        #region Rounding

        public static Vector2Int RoundToInt(this Vector2 v) =>
            new Vector2Int(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y));

        public static Vector2Int FloorToInt(this Vector2 v) =>
            new Vector2Int(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y));

        public static Vector2Int CeilToInt(this Vector2 v) =>
            new Vector2Int(Mathf.CeilToInt(v.x), Mathf.CeilToInt(v.y));

        public static Vector3Int FloorToInt(this Vector3 v) =>
            new Vector3Int(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y), Mathf.FloorToInt(v.z));

        #endregion

        #region Component-wise math

        public static Vector2 Abs(this Vector2 v) => new Vector2(Mathf.Abs(v.x), Mathf.Abs(v.y));
        public static Vector3 Abs(this Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
        public static Vector2Int Abs(this Vector2Int v) => new Vector2Int(Mathf.Abs(v.x), Mathf.Abs(v.y));

        public static Vector2 Sign(this Vector2 v) => new Vector2(Mathf.Sign(v.x), Mathf.Sign(v.y));
        public static Vector2 Sign(this Vector2Int v) => new Vector2(Mathf.Sign(v.x), Mathf.Sign(v.y));

        public static Vector2 Clamp01(this Vector2 v) => new Vector2(Mathf.Clamp01(v.x), Mathf.Clamp01(v.y));

        /// <summary>Reciprocal of every component. Components equal to zero yield infinity.</summary>
        public static Vector3 OneDiv(this Vector3 v) => new Vector3(1f / v.x, 1f / v.y, 1f / v.z);

        public static Vector2Int Mod(this Vector2Int v, int mod) => new Vector2Int(v.x % mod, v.y % mod);

        public static float Sum(this Vector2 v) => v.x + v.y;
        public static int Sum(this Vector2Int v) => v.x + v.y;
        public static float Min(this Vector2 v) => Mathf.Min(v.x, v.y);
        public static float Max(this Vector2 v) => Mathf.Max(v.x, v.y);

        /// <summary>Rectangle area described by the vector, i.e. <c>x * y</c>.</summary>
        public static int Area(this Vector2Int v) => v.x * v.y;

        /// <summary>Center of the grid cell whose lower-left corner is <paramref name="v"/>.</summary>
        public static Vector2 MapCellCenter(this Vector2Int v) => v + Vector2.one / 2f;

        #endregion

        #region Comparison

        /// <summary>Per-component <see cref="System.IComparable"/> result: -1, 0 or 1 for each axis.</summary>
        public static Vector2Int CompareTo(this Vector2 a, Vector2 b) =>
            new Vector2Int(a.x.CompareTo(b.x), a.y.CompareTo(b.y));

        /// <inheritdoc cref="CompareTo(UnityEngine.Vector2,UnityEngine.Vector2)"/>
        public static Vector2Int CompareTo(this Vector2Int a, Vector2Int b) =>
            new Vector2Int(a.x.CompareTo(b.x), a.y.CompareTo(b.y));

        public static Vector2Int CompareToZero(this Vector2 v) => v.CompareTo(Vector2.zero);
        public static Vector2Int CompareToZero(this Vector2Int v) => v.CompareTo(Vector2Int.zero);

        #endregion

        #region Rotation

        public static Vector2Int Swap(this Vector2Int v) => new Vector2Int(v.y, v.x);

        public static Vector2Int RotatedCw90(this Vector2Int v) => v.Rotated90(true);
        public static Vector2Int RotatedCcw90(this Vector2Int v) => v.Rotated90(false);

        public static Vector2Int Rotated90(this Vector2Int v, bool clockWise) =>
            new Vector2Int(v.y, -v.x) * (clockWise ? 1 : -1);

        public static Vector2 Rotated90(this Vector2 v, bool clockWise = true) =>
            new Vector2(v.y, -v.x) * (clockWise ? 1 : -1);

        /// <summary>In-place variant of <see cref="Rotated90(UnityEngine.Vector2Int,bool)"/>.</summary>
        public static Vector2Int Rotate90(ref this Vector2Int v, bool clockWise) => v = v.Rotated90(clockWise);

        #endregion

        #region Swizzles

        public static Vector2 yx(this Vector2 v) => new Vector2(v.y, v.x);
        public static Vector2 xz(this Vector3 v) => new Vector2(v.x, v.z);
        public static Vector2 xz(this Vector4 v) => new Vector2(v.x, v.z);
        public static Vector2Int xy(this Vector3Int v) => new Vector2Int(v.x, v.y);

        public static Vector3 x0y(this Vector2 v) => new Vector3(v.x, 0f, v.y);
        public static Vector3Int x0y(this Vector2Int v) => new Vector3Int(v.x, 0, v.y);
        public static Vector3Int x1y(this Vector2Int v) => new Vector3Int(v.x, 1, v.y);
        public static Vector3Int xy0(this Vector2Int v) => new Vector3Int(v.x, v.y, 0);

        public static Vector4 xyz1(this Vector3 v) => new Vector4(v.x, v.y, v.z, 1f);

        #endregion

        #region With

        public static Vector2 WithX(this Vector2 v, float x) => new Vector2(x, v.y);
        public static Vector2 WithY(this Vector2 v, float y) => new Vector2(v.x, y);

        public static Vector2Int WithX(this Vector2Int v, int x) => new Vector2Int(x, v.y);
        public static Vector2Int WithY(this Vector2Int v, int y) => new Vector2Int(v.x, y);

        public static Vector3 WithX(this Vector3 v, float x) => new Vector3(x, v.y, v.z);
        public static Vector3 WithY(this Vector3 v, float y) => new Vector3(v.x, y, v.z);
        public static Vector3 WithZ(this Vector3 v, float z) => new Vector3(v.x, v.y, z);

        public static Vector3 WithXY(this Vector3 v, float x, float y) => new Vector3(x, y, v.z);
        public static Vector3 WithXY(this Vector3 v, Vector2 xy) => v.WithXY(xy.x, xy.y);
        public static Vector3 WithXZ(this Vector3 v, Vector3 xz) => new Vector3(xz.x, v.y, xz.z);

        public static Vector3Int WithY(this Vector3Int v, int y) => new Vector3Int(v.x, y, v.z);
        public static Vector3Int WithXZ(this Vector3Int v, Vector2Int xz) => new Vector3Int(xz.x, v.y, xz.y);

        #endregion
    }
}
