using UnityEngine;
using System;

namespace SciFiRogueLite.Data
{
    /// <summary>
    /// Challenge configuration data - ScriptableObject for easy editing.
    /// Defines a single challenge modifier that can be applied to runs.
    /// </summary>
    [CreateAssetMenu(fileName = "ChallengeConfig", menuName = "SciFi Rogue Lite/Challenge Config")]
    public class ChallengeConfig : ScriptableObject
    {
        [Header("Challenge Identity")]
        [SerializeField] public string challengeId;
        [SerializeField] public string displayName;
        [SerializeField] public string description;
        [SerializeField] public Sprite icon;

        [Header("Difficulty Modifiers")]
        [SerializeField] public float difficultyMultiplier = 1f;
        [SerializeField] public float enemyHealthMultiplier = 1f;
        [SerializeField] public float enemyDamageMultiplier = 1f;
        [SerializeField] public float enemySpeedMultiplier = 1f;
        [SerializeField] public float scrapRewardMultiplier = 1f;

        [Header("Special Rules")]
        [SerializeField] public bool disableHealthRegen = false;
        [SerializeField] public bool disableHealthPickups = false;
        [SerializeField] public bool doubleEnemySpeed = false;
        [SerializeField] public bool reducePlayerDamage = false;
        [SerializeField] public float damageReductionAmount = 0.5f;

        [Header("Unlock Requirements")]
        [SerializeField] public int unlockLevelRequirement = 0;
        [SerializeField] public bool isSecret = false;

        /// <summary>
        /// Get the combined difficulty multiplier for this challenge.
        /// </summary>
        public float GetTotalDifficultyMultiplier()
        {
            return difficultyMultiplier;
        }

        /// <summary>
        /// Create a copy of this challenge config.
        /// </summary>
        public ChallengeConfig Clone()
        {
            ChallengeConfig copy = CreateInstance<ChallengeConfig>();
            copy.challengeId = challengeId;
            copy.displayName = displayName;
            copy.description = description;
            copy.icon = icon;
            copy.difficultyMultiplier = difficultyMultiplier;
            copy.enemyHealthMultiplier = enemyHealthMultiplier;
            copy.enemyDamageMultiplier = enemyDamageMultiplier;
            copy.enemySpeedMultiplier = enemySpeedMultiplier;
            copy.scrapRewardMultiplier = scrapRewardMultiplier;
            copy.disableHealthRegen = disableHealthRegen;
            copy.disableHealthPickups = disableHealthPickups;
            copy.doubleEnemySpeed = doubleEnemySpeed;
            copy.reducePlayerDamage = reducePlayerDamage;
            copy.damageReductionAmount = damageReductionAmount;
            copy.unlockLevelRequirement = unlockLevelRequirement;
            copy.isSecret = isSecret;
            return copy;
        }
    }
}
