namespace Game.Extensions
{
    using UnityEngine;

    public static class NumericExtensions
    {
        /// <summary>
        /// Modulo that always returns a non-negative result, unlike the C# <c>%</c> operator.
        /// </summary>
        /// <remarks>https://stackoverflow.com/questions/1082917/mod-of-negative-number-is-melting-my-brain</remarks>
        public static int Mod(this int x, int m) => (x % m + m) % m;

        public static int ToInt(this bool value) => value ? 1 : 0;

        /// <summary>
        /// How much of <paramref name="total"/> a consumer with the given <paramref name="capacity"/>
        /// can take. The result keeps the sign of <paramref name="total"/>, so it can be subtracted
        /// from it directly.
        /// </summary>
        public static float Consume(this float total, float capacity)
        {
            float sign = Mathf.Sign(total);
            float magnitude = Mathf.Min(capacity, Mathf.Abs(total));

            return sign * magnitude;
        }

        /// <inheritdoc cref="Consume(float,float)"/>
        public static Vector3 Consume(this Vector3 total, Vector3 capacity) =>
            new Vector3(
                total.x.Consume(capacity.x),
                total.y.Consume(capacity.y),
                total.z.Consume(capacity.z)
            );
    }
}
