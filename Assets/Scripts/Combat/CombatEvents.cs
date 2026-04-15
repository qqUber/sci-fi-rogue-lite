using UnityEngine;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Official combat event contracts used by cross-system listeners.
    /// </summary>
    public static class CombatEvents
    {
        public static event System.Action<int, int, float, bool> OnDamageCalculated;
        public static event System.Action<int, float, float> OnDamageApplied;
        public static event System.Action<int, int, Vector3> OnEntityKilled;

        public static void RaiseDamageCalculated(int attackerId, int targetId, float finalDamageValue, bool isCritical)
        {
            OnDamageCalculated?.Invoke(attackerId, targetId, finalDamageValue, isCritical);
        }

        public static void RaiseDamageApplied(int targetId, float remainingHealth, float damageTaken)
        {
            OnDamageApplied?.Invoke(targetId, remainingHealth, damageTaken);
        }

        public static void RaiseEntityKilled(int entityId, int killerId, Vector3 position)
        {
            OnEntityKilled?.Invoke(entityId, killerId, position);
        }
    }
}
