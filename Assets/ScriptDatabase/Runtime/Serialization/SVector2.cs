namespace Game.Serialization
{
    using System;
    using UnityEngine;

    /// <summary>
    /// Binary-serializable stand-in for <see cref="Vector2"/>, which is not marked
    /// <see cref="SerializableAttribute"/> and therefore cannot go into a save file directly.
    /// Implicit conversions make it a drop-in at the boundary.
    /// </summary>
    [Serializable]
    public struct SVector2
    {
        public float x;
        public float y;

        public SVector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public static implicit operator Vector2(SVector2 v) => new Vector2(v.x, v.y);
        public static implicit operator SVector2(Vector2 v) => new SVector2(v.x, v.y);

        public override string ToString() => $"({x}, {y})";
    }
}
