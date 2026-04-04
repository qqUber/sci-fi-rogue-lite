using System;
using UnityEngine;

namespace SciFiRogueLite.Generation
{
    /// <summary>
    /// Seed management for reproducible procedural generation.
    /// Produces deterministic seeds from run ID and zone index.
    /// </summary>
    public static class LevelSeedSystem
    {
        private static int globalRunId = 0;
        private static int runCount = 0;
        
        /// <summary>
        /// Gets a deterministic seed for a specific run and zone.
        /// Formula: seed = hash(run_id + zone_index)
        /// </summary>
        /// <param name="runId">The current run ID</param>
        /// <param name="zoneIndex">The zone/room index within the run</param>
        /// <returns>Deterministic seed</returns>
        public static int GetSeed(int runId, int zoneIndex)
        {
            string seedString = $"{runId}-{zoneIndex}";
            return GetHashCode(seedString);
        }
        
        /// <summary>
        /// Gets a new seed for a fresh generation.
        /// </summary>
        /// <returns>New random seed</returns>
        public static int GetNewSeed()
        {
            // Use time-based seed with some uniqueness
            // For more randomness, could use Unity's Random.Range
            long ticks = DateTime.Now.Ticks;
            return GetHashCode(ticks.ToString());
        }
        
        /// <summary>
        /// Gets the variance seed for detail generation.
        /// Different from layout seed to ensure details vary even with same layout.
        /// </summary>
        /// <param name="layoutSeed">The layout seed</param>
        /// <param name="zoneIndex">The zone index</param>
        /// <returns>Variance seed</returns>
        public static int GetVarianceSeed(int layoutSeed, int zoneIndex)
        {
            string seedString = $"{layoutSeed}-{zoneIndex}-variance";
            return GetHashCode(seedString);
        }
        
        /// <summary>
        /// Gets the global run ID for the current session.
        /// </summary>
        public static int GetCurrentRunId() => globalRunId;
        
        /// <summary>
        /// Increments the run count and returns the new run ID.
        /// </summary>
        /// <returns>New run ID</returns>
        public static int StartNewRun()
        {
            runCount++;
            globalRunId = runCount;
            return globalRunId;
        }
        
        /// <summary>
        /// Gets the total number of runs completed.
        /// </summary>
        public static int GetRunCount() => runCount;
        
        /// <summary>
        /// Gets the total run count including the current run.
        /// </summary>
        public static int GetTotalRunCount() => runCount;
        
        /// <summary>
        /// Resets the seed system (for new game).
        /// </summary>
        public static void Reset()
        {
            globalRunId = 0;
            runCount = 0;
        }
        
        /// <summary>
        /// Gets the seed for enemy spawning in a room.
        /// </summary>
        /// <param name="roomSeed">The room's generation seed</param>
        /// <param name="playerProgress">Current player progression level</param>
        /// <returns>Enemy seed</returns>
        public static int GetEnemySeed(int roomSeed, int playerProgress)
        {
            string seedString = $"{roomSeed}-enemies-{playerProgress}";
            return GetHashCode(seedString);
        }
        
        /// <summary>
        /// Gets the seed for loot spawning in a room.
        /// </summary>
        /// <param name="roomSeed">The room's generation seed</param>
        /// <param name="difficulty">Current difficulty level</param>
        /// <returns>Loot seed</returns>
        public static int GetLootSeed(int roomSeed, int difficulty)
        {
            string seedString = $"{roomSeed}-loot-{difficulty}";
            return GetHashCode(seedString);
        }
        
        /// <summary>
        /// Gets a hash code from a string using a simple but effective hash.
        /// </summary>
        private static int GetHashCode(string input)
        {
            // Use built-in hash with some mixing
            unchecked
            {
                int hash = 23;
                for (int i = 0; i < input.Length; i++)
                {
                    hash = hash * 31 + input[i];
                }
                // Ensure positive and within int range
                return Math.Abs(hash);
            }
        }
        
        /// <summary>
        /// Creates a seed from multiple components.
        /// </summary>
        /// <param name="components">Seed components</param>
        /// <returns>Combined seed</returns>
        public static int CreateSeed(params int[] components)
        {
            if (components == null || components.Length == 0)
                return GetNewSeed();
            
            string combined = string.Join("-", components);
            return GetHashCode(combined);
        }
        
        /// <summary>
        /// Generates a deterministic random from a seed.
        /// </summary>
        /// <param name="seed">Base seed</param>
        /// <returns>Deterministic Random</returns>
        public static System.Random GetRandom(int seed)
        {
            return new System.Random(seed);
        }
        
        /// <summary>
        /// Gets a Unity Random seed from a string.
        /// </summary>
        /// <param name="input">Input string</param>
        /// <returns>Unity-compatible seed</returns>
        public static int GetUnitySeed(string input)
        {
            // For Unity's Random, we need positive int
            int hash = GetHashCode(input);
            return hash % 1000000;
        }
    }
}