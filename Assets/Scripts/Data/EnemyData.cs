using UnityEngine;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Core;

namespace SciFiRogueLite.Data
{
    /// <summary>
    /// Enemy variant types (D-04).
    /// </summary>
    public enum EnemyVariant
    {
        Normal,     // Base stats (multiplier: 1.0)
        Elite,      // 1.5x stats, aggressive AI, glowing trail
        Support,    // Heals/buffs allies
        Tank,       // 2x HP, shield ability
        MiniBoss    // 3x stats, named, unique attack pattern
    }

    /// <summary>
    /// Weapon types for weakness system (D-06).
    /// </summary>
    public enum WeaponType
    {
        Melee,
        Ranged,
        Explosive,
        Ice,
        Toxic,
        Void,
        Electric,
        Fire
    }

    /// <summary>
    /// Ability data for variant abilities (Support, Tank, MiniBoss).
    /// </summary>
    [System.Serializable]
    public class AbilityData
    {
        [Tooltip("Ability display name")]
        public string abilityName;

        [Tooltip("Cooldown in seconds")]
        [Range(1f, 30f)]
        public float cooldown = 5f;

        [Tooltip("Range in units")]
        [Range(0f, 20f)]
        public float range = 5f;

        [Tooltip("Effect prefab for ability")]
        public GameObject effectPrefab;
    }

    /// <summary>
    /// Enemy variant ScriptableObject for data-driven enemy configuration (D-04, D-05, D-06).
    /// Per D-04: Archetype variants (Elite, Support, Tank, Mini-boss).
    /// Per D-05: Visual attack telegraphs (0.5-1.0s indicators).
    /// Per D-06: Type weaknesses.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyData", menuName = "Roguelite/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Base")]
        [Tooltip("Base archetype (FastWeak, SlowStrong, Ranged)")]
        public EnemyArchetype baseArchetype;

        [Tooltip("Variant type (Normal, Elite, Support, Tank, MiniBoss)")]
        public EnemyVariant variant;

        [Tooltip("Enemy display name (e.g., 'Ice Stalker' for Frozen Station FastWeak Elite)")]
        public string enemyName;

        [Tooltip("Enemy description for tooltips")]
        [TextArea(2, 4)]
        public string description;

        [Header("Stats (multipliers of base)")]
        [Tooltip("Health multiplier (base: FastWeak=30, SlowStrong=100, Ranged=40)")]
        [Range(0.5f, 5f)]
        public float healthMultiplier = 1f;

        [Tooltip("Damage multiplier (base: FastWeak=5, SlowStrong=20, Ranged=8)")]
        [Range(0.5f, 3f)]
        public float damageMultiplier = 1f;

        [Tooltip("Speed multiplier (base: FastWeak=5, SlowStrong=2, Ranged=3)")]
        [Range(0.5f, 2f)]
        public float speedMultiplier = 1f;

        [Tooltip("Knockback resistance (0=full knockback, 1=no knockback)")]
        [Range(0f, 1f)]
        public float knockbackResistance = 0.5f;

        [Header("Variant Abilities")]
        [Tooltip("Abilities for this variant (Support: heal aura, Tank: shield, etc.)")]
        public AbilityData[] abilities;

        [Tooltip("Ability names for display (e.g., 'Heal Aura', 'Deploy Cover')")]
        public string[] abilityNames;

        [Header("Visuals")]
        [Tooltip("Tint color for variant appearance")]
        public Color tint = Color.white;

        [Tooltip("Elite glowing trail effect")]
        public GameObject trailEffect;

        [Tooltip("Attack telegraph indicator prefab (per D-05)")]
        public GameObject telegraphPrefab;

        [Tooltip("Mini-boss death explosion effect")]
        public GameObject deathEffect;

        [Header("Attack Telegraphs (D-05)")]
        [Tooltip("Duration of attack telegraph in seconds")]
        [Range(0.5f, 1.5f)]
        public float telegraphDuration = 0.75f;

        [Tooltip("Color of attack telegraph indicator")]
        public Color telegraphColor = Color.red;

        [Tooltip("Show targeting line from enemy to player")]
        public bool showTargetingLine = true;

        [Header("Weaknesses (D-06)")]
        [Tooltip("Weapon types this enemy is weak to (1-2 types)")]
        public WeaponType[] weaknesses;

        [Tooltip("Damage multiplier when hit by weakness weapon")]
        [Range(1f, 3f)]
        public float weaknessMultiplier = 1.5f;

        [Header("Boss Settings")]
        [Tooltip("Whether this enemy is a boss")]
        public bool isBoss = false;

        [Header("Biome Locking (D-03)")]
        [Tooltip("Biomes this enemy can spawn in (null = all biomes)")]
        public BiomeType[] restrictedToBiomes;

        /// <summary>
        /// Checks if this enemy can spawn in the specified biome.
        /// </summary>
        public bool CanSpawnInBiome(BiomeType biomeType)
        {
            // null or empty array = spawn in all biomes
            if (restrictedToBiomes == null || restrictedToBiomes.Length == 0)
            {
                return true;
            }

            // Check if biome is in restricted list
            foreach (BiomeType restricted in restrictedToBiomes)
            {
                if (restricted == biomeType)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks if this enemy has a weakness to the specified weapon type.
        /// </summary>
        public bool IsWeakTo(WeaponType weaponType)
        {
            if (weaknesses == null) return false;

            foreach (WeaponType weakness in weaknesses)
            {
                if (weakness == weaponType)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the damage multiplier for a weapon type (applies weakness if applicable).
        /// </summary>
        public float GetDamageMultiplier(WeaponType weaponType)
        {
            return IsWeakTo(weaponType) ? weaknessMultiplier : 1f;
        }
    }
}
