using UnityEngine;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Runtime weakness multiplier calculation system.
    /// Per D-06: Type weaknesses (each enemy has 1-2 weapon weaknesses).
    /// Per SYN-002: Enemy weakness system.
    /// </summary>
    public class WeaknessSystem : MonoBehaviour
    {
        [Header("Weakness Definitions")]
        [Tooltip("Universal weakness definitions (global to all enemies)")]
        public WeaknessData[] globalWeaknesses;

        /// <summary>
        /// Get damage multiplier for weapon element against enemy.
        /// </summary>
        /// <param name="weaponElement">Weapon element type</param>
        /// <param name="enemyData">Enemy data with weaknesses</param>
        /// <returns>Damage multiplier (1.0 = normal, 1.5+ = weakness)</returns>
        public float GetWeaknessMultiplier(WeaponElement weaponElement, EnemyData enemyData)
        {
            if (enemyData == null || enemyData.weaknesses == null)
            {
                return 1f;
            }

            // Check if weapon element matches enemy weakness
            foreach (var weakness in enemyData.weaknesses)
            {
                // Convert WeaponElement to WeaponType for comparison
                if (IsWeaknessMatch(weaponElement, weakness))
                {
                    return enemyData.weaknessMultiplier;
                }
            }

        return 1f;
    }

    /// <summary>
    /// Check if weapon element is a weakness for enemy.
    /// </summary>
    public bool IsWeakAgainst(WeaponElement weaponElement, EnemyData enemyData)
    {
        return GetWeaknessMultiplier(weaponElement, enemyData) > 1f;
    }

    /// <summary>
    /// Map WeaponElement to WeaponType for weakness matching.
    /// </summary>
        private bool IsWeaknessMatch(WeaponElement element, WeaponType type)
        {
            return element switch
            {
                WeaponElement.Ice => type == WeaponType.Ice,
                WeaponElement.Fire => type == WeaponType.Fire,
                WeaponElement.Electric => type == WeaponType.Electric,
                WeaponElement.Toxic => type == WeaponType.Toxic,
                WeaponElement.Void => type == WeaponType.Void,
                WeaponElement.Explosive => type == WeaponType.Explosive,
                WeaponElement.Physical => type == WeaponType.Melee || type == WeaponType.Ranged,
                _ => false
            };
        }

        /// <summary>
        /// Calculate damage with weakness multiplier applied.
        /// </summary>
        /// <param name="baseDamage">Base damage before multiplier</param>
        /// <param name="weaponElement">Weapon element type</param>
        /// <param name="enemyData">Enemy data with weaknesses</param>
        /// <returns>Damage after weakness multiplier</returns>
        public float CalculateDamage(float baseDamage, WeaponElement weaponElement, EnemyData enemyData)
        {
            float multiplier = GetWeaknessMultiplier(weaponElement, enemyData);
            return baseDamage * multiplier;
        }

        /// <summary>
        /// Check if enemy has weakness to a weapon element.
        /// </summary>
        /// <param name="weaponElement">Weapon element to check</param>
        /// <param name="enemyData">Enemy data with weaknesses</param>
        /// <returns>True if enemy is weak to this element</returns>
        public bool HasWeakness(WeaponElement weaponElement, EnemyData enemyData)
        {
            return GetWeaknessMultiplier(weaponElement, enemyData) > 1f;
        }

        /// <summary>
        /// Get weakness multiplier from global weaknesses array.
        /// </summary>
        /// <param name="weaponElement">Weapon element type</param>
        /// <returns>Global weakness multiplier (1.0 if no global weakness)</returns>
        public float GetGlobalWeaknessMultiplier(WeaponElement weaponElement)
        {
            if (globalWeaknesses == null) return 1f;

            foreach (var weakness in globalWeaknesses)
            {
                if (weakness != null && weakness.effectiveAgainst == weaponElement)
                {
                    return weakness.damageMultiplier;
                }
            }

            return 1f;
        }
    }
}
