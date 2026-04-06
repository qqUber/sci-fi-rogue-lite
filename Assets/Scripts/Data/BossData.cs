using UnityEngine;
using SciFiRogueLite.Core;

namespace SciFiRogueLite.Data
{
    /// <summary>
    /// ScriptableObject data container for boss configuration.
    /// Stores boss stats, phases, attack patterns, and loot.
    /// Per D-07, D-08, D-09.
    /// </summary>
    [CreateAssetMenu(fileName = "BossData", menuName = "Roguelite/Boss Data")]
    public class BossData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Boss display name")]
        public string bossName;

        [Tooltip("Boss tier (1=Early, 2=Mid, 3=Late) per D-07")]
        [Range(1, 3)]
        public int tier = 1;

        [TextArea]
        [Tooltip("Boss description shown in bestiary")]
        public string description;

        [Tooltip("Biome this boss is associated with")]
        public BiomeType associatedBiome;

        [Header("Stats")]
        [Tooltip("Maximum health per D-09: Tier 1=500, Tier 2=750, Tier 3=1000")]
        public float maxHealth = 500f;

        [Tooltip("Base damage dealt by boss attacks")]
        public float baseDamage = 15f;

        [Tooltip("Movement speed")]
        public float moveSpeed = 3f;

        [Header("Phases")]
        [Tooltip("Boss phases with attack patterns per D-08")]
        public BossPhase[] phases;

        [Tooltip("Duration of phase transition animation")]
        public float phaseTransitionDuration = 2f;

        [Header("Loot")]
        [Tooltip("Loot dropped on defeat")]
        public GameObject lootPrefab;

        [Tooltip("Scrap currency reward")]
        public int scrapReward = 100;

        [Header("Visuals")]
        [Tooltip("Boss prefab with sprites and animations")]
        public GameObject bossPrefab;

        [Tooltip("Sounds played during phase transitions")]
        public AudioClip[] phaseTransitionSounds;

        [Tooltip("Sound played on boss defeat")]
        public AudioClip defeatSound;
    }

    /// <summary>
    /// Defines a boss phase with attack patterns and modifiers.
    /// Per D-08: 3 phases per boss at 100%, 66%, 33% health thresholds.
    /// </summary>
    [System.Serializable]
    public class BossPhase
    {
        [Header("Threshold")]
        [Tooltip("Health percentage threshold for this phase (1.0=100%, 0.66=66%, 0.33=33%)")]
        [Range(0f, 1f)]
        public float healthThreshold;

        [Header("Patterns")]
        [Tooltip("Attack patterns available in this phase (2-3 patterns)")]
        public AttackPattern[] patterns;

        [Tooltip("Time between attacks")]
        public float attackInterval = 2f;

        [Header("Visuals")]
        [Tooltip("Visual effect spawned on phase transition")]
        public GameObject phaseTransitionEffect;

        [Tooltip("Sound played on phase transition")]
        public AudioClip phaseTransitionSound;

        [Tooltip("Tint color applied to boss sprite during this phase")]
        public Color phaseTintColor = Color.white;

        [Header("Behavior Changes")]
        [Tooltip("Movement speed multiplier for this phase")]
        [Range(0.5f, 3f)]
        public float speedMultiplier = 1f;

        [Tooltip("Damage multiplier for this phase")]
        [Range(0.5f, 3f)]
        public float damageMultiplier = 1f;

        [Tooltip("Enable new mechanics in this phase")]
        public bool enableNewMechanics = false;
    }

    /// <summary>
    /// Defines a boss attack pattern with timing and parameters.
    /// </summary>
    [System.Serializable]
    public class AttackPattern
    {
        [Tooltip("Pattern name for debugging")]
        public string patternName;

        [Tooltip("Pattern type determines execution behavior")]
        public PatternType type;

        [Tooltip("Cooldown between pattern uses")]
        public float cooldown = 3f;

        [Tooltip("Range at which pattern activates")]
        public float range = 10f;

        [Tooltip("Damage dealt by this pattern")]
        public int damage = 20;

        [Header("Pattern-Specific")]
        [Tooltip("Projectile prefab for projectile patterns")]
        public GameObject projectilePrefab;

        [Tooltip("Area effect prefab for AoE patterns")]
        public GameObject areaEffectPrefab;

        [Tooltip("Prefab for summoned entities")]
        public GameObject summonPrefab;

        [Tooltip("Number of entities to summon")]
        public int summonCount = 3;

        [Tooltip("Radius of area effects")]
        public float areaRadius = 3f;

        [Header("Visual")]
        [Tooltip("Telegraph prefab shown before attack")]
        public GameObject telegraphPrefab;

        [Tooltip("Duration of telegraph warning")]
        public float telegraphDuration = 1f;
    }

    /// <summary>
    /// Types of boss attack patterns.
    /// </summary>
    public enum PatternType
    {
        Projectile, // Single/directional projectile
        Spread,     // Multiple projectiles in arc
        Area,       // Ground-targeted AoE
        Beam,       // Continuous damage line
        Summon,     // Spawn adds
        Movement    // Charge/dash attack
    }
}
