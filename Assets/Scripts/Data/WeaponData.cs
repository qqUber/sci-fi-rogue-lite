using UnityEngine;

namespace SciFiRogueLite.Data
{
    /// <summary>
    /// Weapon element types for synergy system (D-10, D-11).
    /// </summary>
    public enum WeaponElement
    {
        Physical, // Standard damage
        Fire, // Burn DoT
        Ice, // Freeze/slow
        Electric, // Chain lightning
        Toxic, // Poison DoT
        Void, // Life steal/pierce
        Explosive // AoE damage
    }

    /// <summary>
    /// Consumable effect types (WPN-003).
    /// </summary>
    public enum ConsumableEffect
    {
        None,
        Heal, // Restore health
        Shield, // Temporary damage reduction
        Speed, // Movement speed boost
        Damage, // Temporary damage boost
        Teleport, // Short-range teleport
        AreaDamage // Damage all nearby enemies
    }

    /// <summary>
    /// Status effect types for synergy effects.
    /// </summary>
    public enum StatusEffect
    {
        None,
        Freeze, // Immobilize enemy
        Burn, // Damage over time
        Poison, // Damage over time + slow
        Slow, // Movement speed reduction
        Stun, // Complete disable
        LifeSteal, // Heal on damage
        Pierce, // Ignore armor
        Chain // Bounce to nearby enemies
    }

    /// <summary>
    /// Mod slot for weapon modification system (D-12).
    /// </summary>
    [System.Serializable]
    public class ModSlot
    {
        [Tooltip("Assigned mod (null if empty)")]
        public ModData mod;

        [Tooltip("Type of mod allowed in this slot")]
        public ModType allowedType;

        /// <summary>
        /// Check if slot has a mod assigned.
        /// </summary>
        public bool isFilled => mod != null;
    }

    /// <summary>
    /// Weapon configuration ScriptableObject for data-driven weapon system.
    /// Per D-10: Synergy-focused weapon design.
    /// Per D-11: Named combos (Frozen Explosion, Void Pierce, etc.).
    /// Per D-12: Slot-based mod system (1-2 slots).
    /// Per WPN-001: First weapon implementation.
    /// Per WPN-002: Mod system foundation.
    /// Per WPN-003: Consumable item support.
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponData", menuName = "Roguelite/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Weapon display name")]
        public string weaponName;

        [Tooltip("Weapon element for synergy matching")]
        public WeaponElement element;

        [Tooltip("Weapon description for tooltips")]
        [TextArea(2, 4)]
        public string description;

        [Tooltip("Weapon icon for UI")]
        public Sprite icon;

        [Header("Stats")]
        [Tooltip("Time between shots in seconds")]
        [Range(0.05f, 2f)]
        public float cooldown = 0.3f;

        [Tooltip("Base damage per hit")]
        [Range(1f, 100f)]
        public float damage = 10f;

        [Tooltip("Maximum ammo capacity (0 = infinite)")]
        [Range(0, 500)]
        public int maxAmmo = 100;

        [Tooltip("Projectile speed")]
        [Range(5f, 50f)]
        public float projectileSpeed = 20f;

        [Tooltip("Number of projectiles per shot")]
        [Range(1, 20)]
        public int projectileCount = 1;

        [Tooltip("Spread angle for multiple projectiles in degrees")]
        [Range(0f, 90f)]
        public float spreadAngle = 0f;

        [Tooltip("Maximum range of weapon")]
        [Range(1f, 30f)]
        public float range = 10f;

        [Header("Mod System (D-12)")]
        [Tooltip("Mod slots for weapon customization (1-2 slots)")]
        public ModSlot[] modSlots;

        [Tooltip("Maximum number of mod slots")]
        [Range(1, 2)]
        public int maxModSlots = 2;

        [Header("Synergy (D-10, D-11)")]
        [Tooltip("Element that combos with this weapon")]
        public WeaponElement synergyPartner;

        [Tooltip("Synergy combo name (e.g., 'Frozen Explosion')")]
        public string synergyName;

        [Tooltip("Damage multiplier when synergy is active")]
        [Range(1f, 3f)]
        public float synergyDamageMultiplier = 1.5f;

        [Tooltip("Status effect added by synergy")]
        public StatusEffect synergyEffect;

        [Header("Visuals")]
        [Tooltip("Projectile prefab")]
        public GameObject projectilePrefab;

        [Tooltip("Muzzle flash effect")]
        public GameObject muzzleFlash;

        [Tooltip("Fire sound effect")]
        public AudioClip fireSound;

        [Tooltip("Projectile color")]
        public Color projectileColor = Color.white;

    [Header("Consumable (WPN-003)")]
    [Tooltip("Is this a consumable item?")]
    public bool isConsumable;

    [Tooltip("Effect type for consumable")]
    public ConsumableEffect consumableEffect;

    [Tooltip("Number of uses for consumable")]
    [Range(1, 10)]
    public int consumableCharges = 3;

    [Header("Combat Feedback (GFX-001, GFX-002)")]
    [Tooltip("Screen shake intensity per hit (D-01: 0.1-0.2 for regular, 0.3-0.5 for heavy)")]
    [Range(0.05f, 0.5f)]
    public float shakeIntensity = 0.15f;

    [Tooltip("Screen shake duration in seconds (D-02: 0.1-0.2s for regular)")]
    [Range(0.05f, 0.5f)]
    public float shakeDuration = 0.15f;

    [Tooltip("Hit stop frames on hit (D-05: 2 frames for regular, 4 for crits, 6 for boss)")]
    [Range(0, 6)]
    public int hitStopFrames = 2;

        /// <summary>
        /// Get damage after applying all mod multipliers.
        /// </summary>
        public float GetModifiedDamage()
        {
            float total = damage;
            if (modSlots != null)
            {
                foreach (var slot in modSlots)
                {
                    if (slot.isFilled && slot.mod != null)
                    {
                        total *= slot.mod.damageMultiplier;
                    }
                }
            }
            return total;
        }

        /// <summary>
        /// Get cooldown after applying all mod multipliers.
        /// </summary>
        public float GetModifiedCooldown()
        {
            float total = cooldown;
            if (modSlots != null)
            {
                foreach (var slot in modSlots)
                {
                    if (slot.isFilled && slot.mod != null)
                    {
                        total *= slot.mod.cooldownMultiplier;
                    }
                }
            }
            return total;
        }

        /// <summary>
        /// Get range after applying all mod multipliers.
        /// </summary>
        public float GetModifiedRange()
        {
            float total = range;
            if (modSlots != null)
            {
                foreach (var slot in modSlots)
                {
                    if (slot.isFilled && slot.mod != null)
                    {
                        total *= slot.mod.rangeMultiplier;
                    }
                }
            }
            return total;
        }

        /// <summary>
        /// Get ammo capacity after applying all mod multipliers.
        /// </summary>
        public int GetModifiedMaxAmmo()
        {
            float total = maxAmmo;
            if (modSlots != null)
            {
                foreach (var slot in modSlots)
                {
                    if (slot.isFilled && slot.mod != null)
                    {
                        total *= slot.mod.ammoMultiplier;
                    }
                }
            }
            return Mathf.RoundToInt(total);
        }

        /// <summary>
        /// Check if this weapon has synergy with another element.
        /// </summary>
        public bool HasSynergyWith(WeaponElement otherElement)
        {
            return synergyPartner == otherElement && !string.IsNullOrEmpty(synergyName);
        }
    }
}
