using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Data;
using SciFiRogueLite.Tutorial;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Result data from synergy detection.
    /// </summary>
    public class SynergyResult
    {
        public string synergyName;
        public float damageMultiplier;
        public SynergyEffect addedEffect;
        public float effectDuration;
        public float effectValue;
        public Color synergyColor;
        public GameObject comboVFX;

        /// <summary>
        /// Check if a synergy was detected.
        /// </summary>
        public bool hasSynergy => !string.IsNullOrEmpty(synergyName);
    }

    /// <summary>
    /// Runtime synergy detection and application system.
    /// Per D-10: Synergy-focused weapon design.
    /// Per D-11: Named combos (Frozen Explosion, Void Pierce, etc.).
    /// Per SYN-001: Weapon synergy effects system.
    /// </summary>
    public class SynergySystem : MonoBehaviour
    {
        [Header("Synergy Definitions")]
        [Tooltip("All available synergy definitions")]
        public SynergyData[] availableSynergies;

        [Header("Active Weapons")]
        [Tooltip("Primary weapon slot")]
        public WeaponData weapon1;

        [Tooltip("Secondary weapon slot")]
        public WeaponData weapon2;

        [Header("Settings")]
        [Tooltip("Automatically detect equipped weapons from inventory")]
        public bool autoDetectEquippedWeapons = true;

        // Lookup map: (element1, element2) -> SynergyData
        private Dictionary<(WeaponElement, WeaponElement), SynergyData> synergyMap;

        // Tutorial tracking (per D-25: contextual triggers)
        private bool hasTriggeredSynergyTutorial = false;

        private void Awake()
        {
            Initialize();
        }

        /// <summary>
        /// Build lookup map from available synergies.
        /// </summary>
        public void Initialize()
        {
            synergyMap = new Dictionary<(WeaponElement, WeaponElement), SynergyData>();

            if (availableSynergies == null) return;

            foreach (var synergy in availableSynergies)
            {
                if (synergy == null) continue;

                // Add both orderings (Ice+Explosive and Explosive+Ice)
                var key1 = (synergy.weapon1Element, synergy.weapon2Element);
                var key2 = (synergy.weapon2Element, synergy.weapon1Element);

                if (!synergyMap.ContainsKey(key1))
                {
                    synergyMap[key1] = synergy;
                }

                if (!synergyMap.ContainsKey(key2))
                {
                    synergyMap[key2] = synergy;
                }
            }
        }

        /// <summary>
        /// Check synergy between two weapons.
        /// </summary>
        /// <param name="w1">First weapon</param>
        /// <param name="w2">Second weapon</param>
        /// <returns>Synergy result with multiplier and effects</returns>
        public SynergyResult CheckSynergy(WeaponData w1, WeaponData w2)
        {
            if (w1 == null || w2 == null)
            {
                return new SynergyResult();
            }

            var key = (w1.element, w2.element);

        if (synergyMap != null && synergyMap.TryGetValue(key, out var synergy))
        {
            // Trigger first synergy tutorial (D-25: contextual triggers)
            if (!hasTriggeredSynergyTutorial)
            {
                TriggerSynergyTutorial();
            }

            return new SynergyResult
            {
                synergyName = synergy.synergyName,
                damageMultiplier = synergy.damageMultiplier,
                addedEffect = synergy.addedEffect,
                effectDuration = synergy.effectDuration,
                effectValue = synergy.effectValue,
                synergyColor = synergy.synergyColor,
                comboVFX = synergy.comboVFX
            };
        }

            return new SynergyResult();
        }

        /// <summary>
        /// Check synergy for current weapon loadout.
        /// </summary>
        /// <returns>Synergy result for equipped weapons</returns>
        public SynergyResult CheckCurrentLoadout()
        {
            return CheckSynergy(weapon1, weapon2);
        }

        /// <summary>
        /// Get active synergy for a specific weapon.
        /// Checks if this weapon is part of an active synergy.
        /// </summary>
        /// <param name="weapon">Weapon to check</param>
        /// <returns>Synergy result if weapon is part of active combo</returns>
        public SynergyResult GetActiveSynergyForWeapon(WeaponData weapon)
        {
            if (weapon == null)
            {
                return new SynergyResult();
            }

            // Check if this weapon is part of an active synergy
            if (weapon1 == weapon && weapon2 != null)
            {
                return CheckSynergy(weapon1, weapon2);
            }

            if (weapon2 == weapon && weapon1 != null)
            {
                return CheckSynergy(weapon1, weapon2);
            }

            return new SynergyResult();
        }

        /// <summary>
        /// Update weapon references (for auto-detect).
        /// </summary>
        /// <param name="primary">Primary weapon</param>
        /// <param name="secondary">Secondary weapon</param>
        public void UpdateLoadout(WeaponData primary, WeaponData secondary)
        {
            weapon1 = primary;
            weapon2 = secondary;
        }

        /// <summary>
        /// Get all available synergy names.
        /// </summary>
        public string[] GetAvailableSynergyNames()
        {
            if (availableSynergies == null) return new string[0];

            var names = new List<string>();
            foreach (var synergy in availableSynergies)
            {
                if (synergy != null && !string.IsNullOrEmpty(synergy.synergyName))
                {
                    names.Add(synergy.synergyName);
                }
        }
        return names.ToArray();
    }

    /// <summary>
    /// Trigger first synergy activation tutorial (D-25: contextual triggers).
    /// </summary>
    private void TriggerSynergyTutorial()
    {
        if (TutorialSystem.Instance != null)
        {
            TutorialSystem.Instance.TriggerTutorial("first_synergy");
            hasTriggeredSynergyTutorial = true;
        }
    }
}
}
