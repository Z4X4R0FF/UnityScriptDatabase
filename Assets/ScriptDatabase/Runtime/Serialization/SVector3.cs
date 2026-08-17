namespace Game.Serialization
{
    using System;
    using UnityEngine;

    /// <inheritdoc cref="SVector2"/>
    [Serializable]
    public struct SVector3
    {
        public float x;
        public float y;
        public float z;

        public SVector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static implicit operator Vector3(SVector3 v) => new Vector3(v.x, v.y, v.z);
        public static implicit operator SVector3(Vector3 v) => new SVector3(v.x, v.y, v.z);

        public override string ToString() => $"({x}, {y}, {z})";
    }
}
