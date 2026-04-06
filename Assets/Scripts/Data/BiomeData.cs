using UnityEngine;
using SciFiRogueLite.Core;

namespace SciFiRogueLite.Data
{
    /// <summary>
    /// ScriptableObject data container for biome configuration.
    /// Stores visual theming, audio, spawning parameters, and Steam Deck performance settings.
    /// Per D-01, D-02, D-03.
    /// </summary>
    [CreateAssetMenu(fileName = "BiomeData", menuName = "Roguelite/Biome Data")]
    public class BiomeData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("The biome type this data represents")]
        public BiomeType biomeType;

        [Tooltip("Display name shown in UI")]
        public string displayName;

        [TextArea]
        [Tooltip("Description shown in biome selection")]
        public string description;

        [Header("Visuals")]
        [Tooltip("Floor material for this biome")]
        public Material floorMaterial;

        [Tooltip("Wall material for this biome")]
        public Material wallMaterial;

        [Tooltip("Ambient lighting color for biome atmosphere")]
        public Color ambientColor = Color.gray;

        [Tooltip("Accent color for highlights and effects")]
        public Color accentColor = Color.white;

        [Tooltip("Particle effect prefab for biome atmosphere (e.g., ice particles, toxic clouds)")]
        public GameObject particleEffectPrefab;

        [Tooltip("Volumetric fog configuration for URP")]
        public FogVolume fogVolume;

        [Header("Audio")]
        [Tooltip("Ambient loop sound for this biome")]
        public AudioClip ambientLoop;

        [Tooltip("Event sounds (e.g., ice cracking, gas hissing)")]
        public AudioClip[] eventSounds;

        [Header("Spawning")]
        [Tooltip("Enemy types that can spawn in this biome (2-3 unique enemies)")]
        public EnemySpawnEntry[] biomeEnemies;

        [Tooltip("Minimum enemies per room")]
        [Range(1, 10)]
        public int minEnemiesPerRoom = 2;

        [Tooltip("Maximum enemies per room")]
        [Range(1, 10)]
        public int maxEnemiesPerRoom = 5;

        [Tooltip("Difficulty weight (1-5 scale)")]
        [Range(1, 5)]
        public int difficultyWeight = 1;

        [Header("Steam Deck Performance")]
        [Tooltip("Maximum particle count for Steam Deck (budget: 50 per biome)")]
        [Range(0, 50)]
        public int maxParticleCount = 50;

        [Tooltip("Enable LOD culling for particles")]
        public bool useLODCulling = true;
    }

    /// <summary>
    /// Defines an enemy spawn entry for biome-locked spawns.
    /// Per D-03: Each biome has 2-3 unique enemies.
    /// </summary>
    [System.Serializable]
    public class EnemySpawnEntry
    {
        [Tooltip("Reference to enemy variant data (assigned in Wave 2)")]
        public EnemyData enemyData;

        [Tooltip("Relative spawn weight for random selection")]
        [Range(0.1f, 10f)]
        public float spawnWeight = 1f;

        [Tooltip("Minimum floor level for this enemy to spawn")]
        [Range(1, 10)]
        public int minFloor = 1;
    }
}
