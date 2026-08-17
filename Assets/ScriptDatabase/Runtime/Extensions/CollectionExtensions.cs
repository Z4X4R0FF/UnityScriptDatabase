namespace Game.Extensions
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    public static class CollectionExtensions
    {
        // UnityEngine.Random is spelled out below: the Random<T> members declared here shadow any
        // shorter alias, so an unqualified "Random.Range" would bind to a method group instead.

        #region Random access

        public static int RandomIndex<T>(this IReadOnlyList<T> list) => UnityEngine.Random.Range(0, list.Count);

        public static T Random<T>(this IReadOnlyList<T> list) => list[list.RandomIndex()];

        /// <summary>
        /// Uniformly picks one element from a sequence of unknown length in a single pass
        /// (reservoir sampling), without materialising it into a list.
        /// </summary>
        public static T Random<T>(this IEnumerable<T> source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            using IEnumerator<T> iterator = source.GetEnumerator();

            if (!iterator.MoveNext())
                throw new InvalidOperationException("Sequence contains no elements");

            T current = iterator.Current;
            int count = 1;

            while (iterator.MoveNext())
            {
                count++;

                // Keep the newest element with probability 1/count.
                if (UnityEngine.Random.Range(0, count) == 0)
                    current = iterator.Current;
            }

            return current;
        }

        /// <summary>
        /// Index chosen with probability proportional to its weight. Non-positive and NaN weights
        /// are skipped, an infinite weight wins outright. Returns -1 for an empty or all-zero list.
        /// </summary>
        /// <remarks>Adapted from https://forum.unity.com/threads/random-numbers-with-a-weighted-chance.442190/ </remarks>
        public static int GetRandomWeightedIndex(this IReadOnlyList<float> weights)
        {
            if (weights == null || weights.Count == 0)
                return -1;

            float total = 0f;

            for (int i = 0; i < weights.Count; i++)
            {
                float w = weights[i];

                if (float.IsPositiveInfinity(w))
                    return i;

                if (w > 0f && !float.IsNaN(w))
                    total += w;
            }

            if (total <= 0f)
                return -1;

            float threshold = UnityEngine.Random.value * total;
            float sum = 0f;

            for (int i = 0; i < weights.Count; i++)
            {
                float w = weights[i];

                if (float.IsNaN(w) || w <= 0f)
                    continue;

                sum += w;

                if (sum >= threshold)
                    return i;
            }

            return -1;
        }

        #endregion

        #region Mutation

        /// <summary>
        /// Removes the element at <paramref name="index"/> by swapping in the last one.
        /// O(1), but does not preserve order.
        /// </summary>
        public static T Pop<T>(this IList<T> list, int index)
        {
            int lastIndex = list.Count - 1;
            T item = list[index];

            list[index] = list[lastIndex];
            list.RemoveAt(lastIndex);

            return item;
        }

        public static T PopRandom<T>(this IList<T> list) => list.Pop(UnityEngine.Random.Range(0, list.Count));

        /// <summary><see cref="Pop{T}"/> without returning the removed element.</summary>
        public static void SwapRemoveAt<T>(this IList<T> list, int index) => list.Pop(index);

        /// <summary>In-place Fisher-Yates shuffle.</summary>
        public static void Shuffle<T>(this IList<T> list)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                int j = UnityEngine.Random.Range(i, list.Count);

                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        #endregion

        #region Lookup

        /// <summary>Indexes the list treating it as a ring buffer. Negative indices are supported.</summary>
        public static T GetCycled<T>(this IReadOnlyList<T> list, int index) =>
            list[(index % list.Count + list.Count) % list.Count];

        public static T ElementAtOrDefault<T>(this IReadOnlyList<T> list, int index, T defaultValue) =>
            index >= 0 && index < list.Count ? list[index] : defaultValue;

        /// <summary>
        /// Element with the largest <paramref name="selector"/> value.
        /// Returns <c>default</c> for an empty sequence.
        /// </summary>
        public static T MaxElem<T>(this IEnumerable<T> source, Func<T, float> selector)
        {
            T maxElem = default;
            float maxVal = float.NegativeInfinity;

            foreach (T elem in source)
            {
                float val = selector(elem);

                if (val <= maxVal)
                    continue;

                maxVal = val;
                maxElem = elem;
            }

            return maxElem;
        }

        #endregion
    }
}
