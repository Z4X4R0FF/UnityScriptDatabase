namespace Game.Utilities
{
    using System.Collections.Generic;
    using UnityEngine;
    using Random = UnityEngine.Random;

    public static class SpawnUtils
    {
        /// <summary>
        /// Picks a point in a ring segment around <paramref name="center"/> that keeps at least
        /// <paramref name="minDistance"/> from every point already in <paramref name="previousPositions"/>.
        /// The chosen point is appended to that list, so repeated calls spread out.
        /// </summary>
        /// <param name="minAngle">Lower bound of the sector, in degrees around the Y axis, relative to the center's forward.</param>
        /// <param name="maxAngle">Upper bound of the sector.</param>
        /// <param name="flip">Measures the sector from backward instead of forward.</param>
        /// <returns>
        /// A valid position, or the last candidate tried if <paramref name="maxAttempts"/> ran out —
        /// rejection sampling cannot guarantee a fit, so the caller gets a best effort plus a warning.
        /// </returns>
        public static Vector3 GetRandomSpawnPositionAround(Transform center, float minAngle, float maxAngle,
            float minRadius, float maxRadius, bool flip, List<Vector3> previousPositions, float minDistance,
            int maxAttempts = 30)
        {
            Vector3 baseDirection = flip ? -center.forward : center.forward;
            float minDistanceSqr = minDistance * minDistance;

            Vector3 spawnPos = center.position;
            bool valid = false;

            for (int attempt = 0; attempt < maxAttempts && !valid; attempt++)
            {
                Vector3 direction = Quaternion.Euler(0f, Random.Range(minAngle, maxAngle), 0f) * baseDirection;
                float distance = Random.Range(minRadius, maxRadius);

                spawnPos = center.position + direction.normalized * distance;
                valid = IsFarEnough(spawnPos, previousPositions, minDistanceSqr);
            }

            if (!valid)
                Debug.LogWarning($"Failed to find a non-overlapping spawn position after {maxAttempts} attempts.");

            previousPositions.Add(spawnPos);

            return spawnPos;
        }

        private static bool IsFarEnough(Vector3 candidate, List<Vector3> occupied, float minDistanceSqr)
        {
            for (int i = 0; i < occupied.Count; i++)
            {
                if ((candidate - occupied[i]).sqrMagnitude < minDistanceSqr)
                    return false;
            }

            return true;
        }
    }
}
