namespace Game.Utilities
{
    using UnityEngine;

    /// <summary>
    /// Fills the gaps in <see cref="Mathf"/>: double precision clamping and vector-wide
    /// angle damping.
    /// </summary>
    public static class MathUtils
    {
        /// <summary>
        /// Per-axis <see cref="Mathf.SmoothDampAngle(float,float,ref float,float)"/>, for damping
        /// euler angles without the shortest-path artefacts of damping them as plain floats.
        /// </summary>
        public static Vector3 SmoothDampAngle(Vector3 current, Vector3 target, ref Vector3 velocity, float smoothTime) =>
            new Vector3(
                Mathf.SmoothDampAngle(current.x, target.x, ref velocity.x, smoothTime),
                Mathf.SmoothDampAngle(current.y, target.y, ref velocity.y, smoothTime),
                Mathf.SmoothDampAngle(current.z, target.z, ref velocity.z, smoothTime)
            );

        public static int Dot(Vector2Int a, Vector2Int b) => a.x * b.x + a.y * b.y;

        /// <summary><see cref="Mathf.Clamp01"/> without the round trip through <see cref="float"/>.</summary>
        public static double Clamp01(double value) => Clamp(value, 0.0, 1.0);

        /// <summary><see cref="Mathf.Clamp(float,float,float)"/> without the round trip through <see cref="float"/>.</summary>
        public static double Clamp(double value, double min, double max) =>
            value < min ? min :
            value > max ? max :
            value;
    }
}
