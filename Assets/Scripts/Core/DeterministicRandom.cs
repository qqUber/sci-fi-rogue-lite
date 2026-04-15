using UnityEngine;

namespace SciFiRogueLite.Core
{
    /// <summary>
    /// Stateless deterministic random helpers for combat and generation.
    /// </summary>
    public static class DeterministicRandom
    {
        /// <summary>
        /// Returns a deterministic 0..1 float for a given seed.
        /// </summary>
        public static float GetValue(int seed)
        {
            uint state = (uint)seed;
            state ^= 2747636419u;
            state *= 2654435769u;
            state ^= state >> 16;
            state *= 2654435769u;
            state ^= state >> 16;
            state *= 2654435769u;

            return (state & 0x00FFFFFFu) / 16777215f;
        }

        /// <summary>
        /// Creates a stable derived seed from several runtime values.
        /// </summary>
        public static int Combine(int seedA, int seedB, int seedC = 0, int seedD = 0)
        {
            unchecked
            {
                int hash = 17;
                hash = (hash * 31) + seedA;
                hash = (hash * 31) + seedB;
                hash = (hash * 31) + seedC;
                hash = (hash * 31) + seedD;
                return hash;
            }
        }

        /// <summary>
        /// Converts a world position to a stable integer seed.
        /// </summary>
        public static int FromPosition(Vector3 position)
        {
            int x = Mathf.RoundToInt(position.x * 100f);
            int y = Mathf.RoundToInt(position.y * 100f);
            int z = Mathf.RoundToInt(position.z * 100f);
            return Combine(x, y, z);
        }

        /// <summary>
        /// Returns a non-persistent runtime identifier for Unity objects.
        /// </summary>
        public static int GetRuntimeId(Object target)
        {
            return target != null ? Mathf.Abs(target.GetHashCode()) : 0;
        }
    }
}
