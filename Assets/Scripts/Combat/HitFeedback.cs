using UnityEngine;
using SciFiRogueLite.Data;
using SciFiRogueLite.VFX;
using SciFiRogueLite.Platform;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Data structure for hit feedback parameters.
    /// Used to pass feedback configuration between systems.
    /// </summary>
    public struct HitFeedbackData
    {
        public Vector3 position;
        public int damage;
        public WeaponData weapon;
        public bool isCritical;
        public bool isWeakness;
        public bool isBossKill;

        public HitFeedbackData(Vector3 pos, int dmg, WeaponData weaponData, bool critical, bool weakness, bool bossKill)
        {
            position = pos;
            damage = dmg;
            weapon = weaponData;
            isCritical = critical;
            isWeakness = weakness;
            isBossKill = bossKill;
        }
    }

    /// <summary>
    /// Unified hit feedback orchestrator for combat events.
    /// Integrates screen shake, hit stop, damage numbers, and VFX.
    /// Per GFX-001, GFX-002, GFX-004: Unified feedback system.
    /// Per D-01 to D-15: Intensity scaling based on damage significance.
    /// </summary>
    public static class HitFeedback
    {
        // Multipliers for intensity scaling (D-05, D-01)
        private const float CRITICAL_MULTIPLIER = 1.5f;
        private const float BOSS_MULTIPLIER = 2f;
        private const int CRITICAL_FRAME_BONUS = 2;
        private const int BOSS_FRAME_BONUS = 4;

        /// <summary>
        /// Trigger unified hit feedback for a combat event.
        /// Orchestrates: shake, hit stop, damage numbers, VFX in sequence.
        /// Per T-02-04-01: Clamp damage to 1-999 before passing.
        /// Per T-02-04-03: Validate position is finite.
        /// </summary>
        /// <param name="position">World position of hit</param>
        /// <param name="damage">Damage dealt (clamped to 1-999)</param>
        /// <param name="weapon">Weapon data for shake/hit stop settings</param>
        /// <param name="isCritical">Is this a critical hit?</param>
        /// <param name="isWeakness">Is this a weakness/exploited hit?</param>
        /// <param name="isBossKill">Is this a boss kill?</param>
        public static void TriggerHitFeedback(
            Vector3 position,
            int damage,
            WeaponData weapon,
            bool isCritical,
            bool isWeakness,
            bool isBossKill)
        {
            // T-02-04-01: Clamp damage to valid range
            damage = Mathf.Clamp(damage, 1, 999);

            // T-02-04-03: Validate position is finite
            if (!IsValidPosition(position))
            {
                Debug.LogWarning($"[HitFeedback] Invalid position: {position}");
                return;
            }

            // Get weapon data (use defaults if null)
            float shakeIntensity = weapon != null ? weapon.shakeIntensity : 0.15f;
            float shakeDuration = weapon != null ? weapon.shakeDuration : 0.15f;
            int hitStopFrames = weapon != null ? weapon.hitStopFrames : 2;

            // Calculate intensity multipliers (D-01, D-05)
            float intensityMultiplier = 1f;
            int frameBonus = 0;

            if (isCritical)
            {
                intensityMultiplier = CRITICAL_MULTIPLIER;
                frameBonus += CRITICAL_FRAME_BONUS;
            }

            if (isBossKill)
            {
                intensityMultiplier = Mathf.Max(intensityMultiplier, BOSS_MULTIPLIER);
                frameBonus = Mathf.Max(frameBonus, BOSS_FRAME_BONUS);
            }

            // 1. Trigger screen shake (D-01, D-02)
            TriggerShake(shakeIntensity * intensityMultiplier, shakeDuration * intensityMultiplier);

            // 2. Trigger hit stop (D-05, D-06, D-07)
            TriggerHitStop(hitStopFrames + frameBonus);

            // 3. Spawn damage number (D-08, D-09, D-10, D-11)
            SpawnDamageNumber(damage, position, isCritical, isWeakness);

        // 4. Spawn VFX (D-12, D-13, D-15)
        SpawnVFX(position, isCritical, isBossKill);

        // 5. Trigger haptic feedback (D-22, UI-003)
        TriggerHaptics(isCritical, isBossKill);
    }

        /// <summary>
        /// Overload for struct-based feedback.
        /// </summary>
        public static void TriggerHitFeedback(HitFeedbackData data)
        {
            TriggerHitFeedback(data.position, data.damage, data.weapon, data.isCritical, data.isWeakness, data.isBossKill);
        }

        /// <summary>
        /// Trigger camera shake via CameraFollow.
        /// Per D-01: Regular hits 0.1-0.2, criticals 1.5x, boss kills 2x.
        /// </summary>
        private static void TriggerShake(float intensity, float duration)
        {
            CameraFollow cameraFollow = CameraFollow.Instance;
            if (cameraFollow != null)
            {
                cameraFollow.TriggerShake(intensity, duration);
            }
            else
            {
                Debug.LogWarning("[HitFeedback] CameraFollow instance not found for shake");
            }
        }

        /// <summary>
        /// Trigger hit stop via HitStop singleton.
        /// Per D-05: 2 frames regular, 4 for crits, 6 for boss kills.
        /// Per D-07: Stack limit of 6 frames even with multiple simultaneous hits.
        /// </summary>
        private static void TriggerHitStop(int frames)
        {
            if (HitStop.Instance != null)
            {
                HitStop.Instance.PauseGameplay(frames);
            }
            else
            {
                Debug.LogWarning("[HitFeedback] HitStop instance not found");
            }
        }

        /// <summary>
        /// Spawn damage number via DamageNumberPool.
        /// Per D-08: White for normal, yellow for crits, red for weakness.
        /// Per D-09: Size scales with damage value.
        /// </summary>
        private static void SpawnDamageNumber(int damage, Vector3 position, bool isCritical, bool isWeakness)
        {
            if (DamageNumberPool.Instance == null)
            {
                Debug.LogWarning("[HitFeedback] DamageNumberPool instance not found");
                return;
            }

            // Determine damage type (D-08)
            DamageType damageType = DamageType.Normal;
            if (isWeakness)
            {
                damageType = DamageType.Weakness;
            }
            else if (isCritical)
            {
                damageType = DamageType.Critical;
            }

            DamageNumberPool.Instance.SpawnDamageNumber(damage, position, damageType);
        }

        /// <summary>
        /// Spawn VFX via VFXPool.
        /// Per D-12: Fixed pool sizes (20 hit, 10 explosion).
        /// Per D-13: Pre-warmed pools (zero mid-combat allocations).
        /// Per D-15: Particle budget respected.
        /// </summary>
        private static void SpawnVFX(Vector3 position, bool isCritical, bool isBossKill)
        {
            if (VFXPool.Instance == null)
            {
                Debug.LogWarning("[HitFeedback] VFXPool instance not found");
                return;
            }

            // Determine effect type
            EffectType effectType = EffectType.Hit;
            if (isBossKill)
            {
                effectType = EffectType.Explosion;
            }

            // Get pooled effect (null-safe, graceful degradation)
            PooledEffect effect = VFXPool.Instance.GetPooledEffect(effectType);

            if (effect != null)
            {
                // Position the effect
                effect.transform.position = position;

                // Scale critical hits 1.5x (per D-15 visual feedback)
                if (isCritical && !isBossKill)
                {
                    effect.transform.localScale = Vector3.one * 1.5f;
                }
                else
                {
                    effect.transform.localScale = Vector3.one;
                }
            }
        // Graceful degradation: if pool exhausted, skip VFX silently (D-15)
    }

    /// <summary>
    /// Trigger haptic feedback via SteamDeckHaptics.
    /// Per D-22: Light for hits, Medium for criticals, Heavy for boss kills.
    /// Per UI-003: Steam Deck rumble support.
    /// </summary>
    private static void TriggerHaptics(bool isCritical, bool isBossKill)
    {
        if (SteamDeckHaptics.Instance == null)
        {
            // Graceful degradation: skip haptics if not available
            return;
        }

        // Determine haptic intensity
        HapticIntensity intensity = HapticIntensity.Light; // Regular hits

        if (isBossKill)
        {
            intensity = HapticIntensity.Heavy;
        }
        else if (isCritical)
        {
            intensity = HapticIntensity.Medium;
        }

        // Trigger haptic (combat-only, per D-22)
        SteamDeckHaptics.Instance.TriggerHaptic(intensity);
    }

    /// <summary>
    /// Validate position is finite (not NaN/Infinity).
    /// Threat mitigation T-02-04-03.
    /// </summary>
    private static bool IsValidPosition(Vector3 position)
        {
            return !float.IsNaN(position.x) && !float.IsNaN(position.y) && !float.IsNaN(position.z) &&
                   !float.IsInfinity(position.x) && !float.IsInfinity(position.y) && !float.IsInfinity(position.z);
        }
    }
}
