namespace Game.Utilities
{
    using UnityEngine;
    using Random = UnityEngine.Random;

    /// <summary>
    /// Shorthands around <see cref="UnityEngine.Random"/> for the shapes that come up constantly
    /// in gameplay code: ranges packed into a vector, symmetric noise and weighted coin flips.
    /// </summary>
    public static class RandomUtils
    {
        /// <summary>Inclusive integer range, where <c>x</c> is the minimum and <c>y</c> the maximum.</summary>
        public static int Range(Vector2Int range) => Random.Range(range.x, range.y + 1);

        /// <summary>Float range, where <c>x</c> is the minimum and <c>y</c> the maximum.</summary>
        public static float Range(Vector2 range) => Random.Range(range.x, range.y);

        /// <summary>Uniform noise in [-1, 1].</summary>
        public static float PlusMinusOne() => Random.value * 2f - 1f;

        public static Vector2 PlusMinusOneV2() => new Vector2(PlusMinusOne(), PlusMinusOne());

        public static Vector3 PlusMinusOneV3() => new Vector3(PlusMinusOne(), PlusMinusOne(), PlusMinusOne());

        /// <summary>Every component uniform in [0, 1].</summary>
        public static Vector2 ValueV2() => new Vector2(Random.value, Random.value);

        /// <inheritdoc cref="ValueV2"/>
        public static Vector3 ValueV3() => new Vector3(Random.value, Random.value, Random.value);

        /// <summary>Uniformly distributed direction on the unit circle.</summary>
        public static Vector2 OnUnitCircle()
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);

            return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
        }

        public static bool Bool() => Random.Range(0, 2) != 0;

        /// <summary>Coin flip biased by weight — the odds of <c>true</c> are <c>trueWeight / (falseWeight + trueWeight)</c>.</summary>
        public static bool Bool(float falseWeight, float trueWeight) =>
            Random.Range(0f, falseWeight + trueWeight) > falseWeight;

        /// <summary>One of the supplied options, uniformly.</summary>
        public static T Pick<T>(params T[] options) => options[Random.Range(0, options.Length)];
    }
}
