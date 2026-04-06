using UnityEngine;

namespace SciFiRogueLite.Data
{
    /// <summary>
    /// Synergy effect types for named weapon combos (D-11).
    /// </summary>
    public enum SynergyEffect
    {
        None,
        Freeze,       // Enemies frozen for duration
        Burn,         // DoT fire damage
        Poison,       // DoT toxic damage
        LifeSteal,    // Heal % of damage dealt
        ArmorMelt,    // Reduce enemy armor/resistance
        Chain,        // Bounce to additional targets
        Explosion,    // Increased AoE radius
        Pierce,       // Ignore armor/cover
        Stun          // Brief stun effect
    }

    /// <summary>
    /// Synergy configuration ScriptableObject for named weapon combos.
    /// Per D-10: Synergy-focused design (weapons combo together).
    /// Per D-11: Named combos (Frozen Explosion, Void Pierce, etc.).
    /// Per SYN-001: Weapon synergy effects system.
    /// </summary>
    [CreateAssetMenu(fileName = "SynergyData", menuName = "Roguelite/Synergy")]
    public class SynergyData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Synergy combo name (e.g., 'Frozen Explosion')")]
        public string synergyName;

        [Tooltip("Description of synergy effect")]
        [TextArea(2, 4)]
        public string description;

        [Header("Weapon Pair")]
        [Tooltip("First weapon element in the combo")]
        public WeaponElement weapon1Element;

        [Tooltip("Second weapon element in the combo")]
        public WeaponElement weapon2Element;

        [Header("Effect")]
        [Tooltip("Damage multiplier when synergy is active")]
        [Range(1f, 3f)]
        public float damageMultiplier = 1.5f;

        [Tooltip("Additional effect applied by the synergy")]
        public SynergyEffect addedEffect;

        [Tooltip("Duration of the synergy effect in seconds")]
        [Range(0.5f, 10f)]
        public float effectDuration = 2f;

        [Tooltip("Effect value (e.g., % for life steal, radius for explosion)")]
        [Range(0f, 1f)]
        public float effectValue = 0f;

        [Header("Visual")]
        [Tooltip("Color of synergy combo indicator")]
        public Color synergyColor = Color.white;

        [Tooltip("Visual effect when combo is triggered")]
        public GameObject comboVFX;

        [Tooltip("Sound effect when combo is triggered")]
        public AudioClip comboSound;

        [Header("Requirements")]
        [Tooltip("Both weapons must be equipped to activate")]
        public bool requireBothEquipped = true;

        [Tooltip("Minimum weapon level required (0 = no requirement)")]
        [Range(0, 10)]
        public int minWeaponLevel = 1;

        /// <summary>
        /// Check if this synergy matches the given weapon element pair.
        /// </summary>
        public bool MatchesPair(WeaponElement e1, WeaponElement e2)
        {
            return (weapon1Element == e1 && weapon2Element == e2) ||
                   (weapon1Element == e2 && weapon2Element == e1);
        }
    }
}
