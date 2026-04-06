using UnityEngine;
using SciFiRogueLite.Core;

namespace SciFiRogueLite.Campaign
{
    /// <summary>
    /// Procedural biome selector for per-run biome ordering.
    /// </summary>
    public class BiomeSelector : MonoBehaviour
    {
        public static BiomeSelector Instance { get; private set; }

        private BiomeType[] runBiomeOrder;
        private System.Random runRandom;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            GenerateRunBiomeOrder();
        }

        /// <summary>
        /// Generate random biome order for this run.
        /// </summary>
        private void GenerateRunBiomeOrder()
        {
            runBiomeOrder = new BiomeType[10];
            runRandom = new System.Random(System.DateTime.Now.Millisecond);

            for (int i = 0; i < 10; i++)
            {
                runBiomeOrder[i] = (BiomeType)runRandom.Next(0, System.Enum.GetValues(typeof(BiomeType)).Length);
            }
        }

        /// <summary>
        /// Get biome for specified level number.
        /// </summary>
        public BiomeType GetBiomeForLevel(int levelNumber)
        {
            if (levelNumber >= 1 && levelNumber <= runBiomeOrder.Length)
            {
                return runBiomeOrder[levelNumber - 1];
            }

            return BiomeType.SpaceStation; // Default biome
        }
    }
}