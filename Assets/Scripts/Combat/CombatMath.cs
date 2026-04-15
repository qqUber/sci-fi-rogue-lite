using UnityEngine;
using SciFiRogueLite.Core;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Centralized combat math aligned with the GDD balance contract.
    /// </summary>
    public static class CombatMath
    {
        public const float CRITICAL_BASE_MULTIPLIER = 2.0f;
        public const float CRITICAL_BASE_CHANCE = 0.05f;
        public const float MAX_RESISTANCE = 0.9f;
        public const float MIN_DAMAGE = 1f;
        public const float DAMAGE_DEVIATION = 0.07f;

        public static float CalculateFinalDamage(
            float baseDamage,
            float attackerDamageMultiplier,
            float defenderResistance,
            float criticalMultiplier,
            bool isCritical,
            float armorPenetration = 0f,
            int seed = 0)
        {
            float damage = baseDamage * attackerDamageMultiplier;

            if (isCritical)
            {
                damage *= criticalMultiplier;
            }

            float clampedResistance = Mathf.Clamp(defenderResistance, 0f, MAX_RESISTANCE);
            float clampedPenetration = Mathf.Clamp01(armorPenetration);
            float effectiveResistance = clampedResistance * (1f - clampedPenetration);
            damage *= Mathf.Max(0.1f, 1f - effectiveResistance);

            damage = Mathf.Max(MIN_DAMAGE, damage);

            float deviation = seed != 0
                ? 1f + (DeterministicRandom.GetValue(seed) * (DAMAGE_DEVIATION * 2f) - DAMAGE_DEVIATION)
                : 1f + Random.Range(-DAMAGE_DEVIATION, DAMAGE_DEVIATION);

            damage *= deviation;

            return Mathf.Floor(damage);
        }

        public static bool RollCritical(float criticalChance = CRITICAL_BASE_CHANCE, int seed = 0)
        {
            float roll = seed != 0 ? DeterministicRandom.GetValue(seed) : Random.value;
            return roll <= Mathf.Clamp01(criticalChance);
        }
    }

    /// <summary>
    /// Pre-calculated damage packet for event-safe application.
    /// </summary>
    public struct DamageInfo
    {
        public int attackerId;
        public float finalDamage;
        public bool isCritical;
        public Vector2 sourcePosition;
        public Vector2 knockbackDirection;
    }
}
