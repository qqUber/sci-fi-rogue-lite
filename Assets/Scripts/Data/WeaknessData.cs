using UnityEngine;

namespace SciFiRogueLite.Data
{
    /// <summary>
    /// Status effect types for weakness bonuses.
    /// </summary>
    public enum StatusEffectType
    {
        None,
        Freeze,
        Burn,
        Poison,
        Slow,
        Stun,
        Vulnerable // Increased damage taken
    }

    /// <summary>
    /// Weakness configuration ScriptableObject.
    /// Per D-06: Type weaknesses (each enemy has 1-2 weapon weaknesses).
    /// Per SYN-002: Enemy weakness system.
    /// </summary>
    [CreateAssetMenu(fileName = "WeaknessData", menuName = "Roguelite/Weakness")]
    public class WeaknessData : ScriptableObject
    {
        [Header("Weakness Definition")]
        [Tooltip("Weapon element this weakness is effective against")]
        public WeaponElement effectiveAgainst;

        [Tooltip("Damage multiplier when hitting weak enemy")]
        [Range(1f, 2.5f)]
        public float damageMultiplier = 1.5f;

        [Header("Optional Effects")]
        [Tooltip("Does this weakness cause a status effect?")]
        public bool causesStatusEffect = false;

        [Tooltip("Status effect applied when hitting weak enemy")]
        public StatusEffectType statusEffect;

        [Tooltip("Duration of status effect in seconds")]
        [Range(1f, 10f)]
        public float statusDuration = 3f;

        [Header("Display")]
        [Tooltip("Description of this weakness")]
        [TextArea(2, 4)]
        public string description;
    }
}
