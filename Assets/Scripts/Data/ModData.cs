using UnityEngine;

namespace SciFiRogueLite.Data
{
    /// <summary>
    /// Mod type enum for slot matching system.
    /// </summary>
    public enum ModType
    {
        Damage, // Increases damage
        Speed, // Increases fire rate
        Range, // Increases projectile range
        Capacity, // Increases ammo capacity
        Crit, // Adds critical hit chance
        Element // Adds elemental damage
    }

    /// <summary>
    /// Mod rarity tiers with stat multipliers.
    /// </summary>
    public enum ModRarity
    {
        Common, // 1.1x stat boost
        Uncommon, // 1.2x stat boost
        Rare, // 1.5x stat boost
        Epic, // 1.8x stat boost
        Legendary // 2.2x stat boost + special effect
    }

    /// <summary>
    /// Weapon modification ScriptableObject for customization system.
    /// Per D-12: Slot-based mod system with drop rates.
    /// Per WPN-002: Mod stat multipliers and rarity.
    /// </summary>
    [CreateAssetMenu(fileName = "ModData", menuName = "Roguelite/Mod Data")]
    public class ModData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Mod display name")]
        public string modName;

        [Tooltip("Mod type for slot matching")]
        public ModType modType;

        [Tooltip("Mod rarity tier")]
        public ModRarity rarity;

        [Tooltip("Mod description for tooltips")]
        [TextArea(2, 4)]
        public string description;

        [Tooltip("Mod icon for UI")]
        public Sprite icon;

        [Header("Stat Modifiers")]
        [Tooltip("Damage multiplier (1.0 = no change, higher = more damage)")]
        [Range(1f, 3f)]
        public float damageMultiplier = 1.1f;

        [Tooltip("Cooldown multiplier (1.0 = no change, lower = faster fire rate)")]
        [Range(0.5f, 1.5f)]
        public float cooldownMultiplier = 1f;

        [Tooltip("Range multiplier (1.0 = no change, higher = longer range)")]
        [Range(1f, 2f)]
        public float rangeMultiplier = 1f;

        [Tooltip("Ammo capacity multiplier (1.0 = no change, higher = more ammo)")]
        [Range(1f, 2f)]
        public float ammoMultiplier = 1f;

        [Tooltip("Critical hit chance (0 = no crits, 0.5 = 50% crit chance)")]
        [Range(0f, 0.5f)]
        public float critChance = 0f;

        [Header("Elemental (if modType == Element)")]
        [Tooltip("Added elemental damage type")]
        public WeaponElement addedElement;

        [Tooltip("Percentage of base damage as elemental damage (0.2 = 20% additional)")]
        [Range(0.1f, 0.5f)]
        public float elementDamagePercent = 0.2f;

        [Header("Visual")]
        [Tooltip("Color applied to weapon glow")]
        public Color modColor = Color.white;

        [Header("Drop Rate")]
        [Tooltip("Chance to drop as loot (0-1)")]
        [Range(0f, 1f)]
        public float dropChance = 0.1f;

        /// <summary>
        /// Get the stat multiplier for a given rarity tier.
        /// </summary>
        public static float GetRarityMultiplier(ModRarity rarity)
        {
            return rarity switch
            {
                ModRarity.Common => 1.1f,
                ModRarity.Uncommon => 1.2f,
                ModRarity.Rare => 1.5f,
                ModRarity.Epic => 1.8f,
                ModRarity.Legendary => 2.2f,
                _ => 1.0f
            };
        }

        /// <summary>
        /// Get display name with rarity prefix.
        /// </summary>
        public string GetDisplayName()
        {
            return $"[{rarity}] {modName}";
        }

        /// <summary>
        /// Check if this mod adds elemental damage.
        /// </summary>
        public bool IsElemental()
        {
            return modType == ModType.Element && addedElement != WeaponElement.Physical;
        }
    }
}
