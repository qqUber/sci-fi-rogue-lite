using UnityEngine;
using System;
using System.Collections.Generic;

namespace SciFiRogueLite.Data
{
    /// <summary>
    /// Challenge objective type enumeration.
    /// CHAL-02: Level-specific challenge objectives.
    /// </summary>
    public enum ChallengeObjectiveType
    {
        Time,       // Complete level within time limit
        Enemies,    // Defeat specific number of enemies
        Health,     // Complete without taking more than X damage
        Items,      // Collect specific number of items
        NoDamage,   // Complete without taking any damage
        SpeedKill,  // Kill enemies within time window
        PerfectClear // Complete with full health and all enemies defeated
    }

    /// <summary>
    /// Level-specific challenge objective.
    /// Defines a goal for a specific level within a challenge run.
    /// </summary>
    [Serializable]
    public class LevelObjective
    {
        [Tooltip("Level index this objective applies to (-1 for all levels, 0-9 for specific levels)")]
        public int levelIndex = -1;

        [Tooltip("Type of objective to track")]
        public ChallengeObjectiveType objectiveType;

        [Tooltip("Target value to achieve (e.g., 120 seconds, 50 enemies, 100 health)")]
        public float objectiveTarget;

        [Tooltip("Description shown to player")]
        public string description;

        [Tooltip("Bonus reward multiplier for completing this objective")]
        public float bonusMultiplier = 1.5f;

        [Tooltip("Whether this objective has been completed")]
        [NonSerialized] public bool isCompleted = false;

        [Tooltip("Current progress toward objective")]
        [NonSerialized] public float currentProgress = 0f;
    }

    /// <summary>
    /// Challenge configuration data - ScriptableObject for easy editing.
    /// Defines a single challenge modifier that can be applied to runs.
    /// CHAL-02: Extended with level-specific objectives.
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

        [Header("Level-Specific Objectives (CHAL-02)")]
        [Tooltip("Objectives for specific levels. Use levelIndex -1 for global objectives.")]
        [SerializeField] public List<LevelObjective> levelSpecificObjectives = new List<LevelObjective>();

        /// <summary>
        /// Get the combined difficulty multiplier for this challenge.
        /// </summary>
        public float GetTotalDifficultyMultiplier()
        {
            return difficultyMultiplier;
        }

        /// <summary>
        /// Get objectives for a specific level (includes both global and level-specific).
        /// </summary>
        public List<LevelObjective> GetObjectivesForLevel(int levelIndex)
        {
            List<LevelObjective> objectives = new List<LevelObjective>();
            foreach (var obj in levelSpecificObjectives)
            {
                if (obj.levelIndex == -1 || obj.levelIndex == levelIndex)
                {
                    objectives.Add(obj);
                }
            }
            return objectives;
        }

        /// <summary>
        /// Check if this challenge has objectives for a specific level.
        /// </summary>
        public bool HasObjectivesForLevel(int levelIndex)
        {
            foreach (var obj in levelSpecificObjectives)
            {
                if (obj.levelIndex == -1 || obj.levelIndex == levelIndex)
                {
                    return true;
                }
            }
            return false;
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

            // Clone level-specific objectives
            copy.levelSpecificObjectives = new List<LevelObjective>();
            foreach (var obj in levelSpecificObjectives)
            {
                LevelObjective clonedObj = new LevelObjective
                {
                    levelIndex = obj.levelIndex,
                    objectiveType = obj.objectiveType,
                    objectiveTarget = obj.objectiveTarget,
                    description = obj.description,
                    bonusMultiplier = obj.bonusMultiplier,
                    isCompleted = false,
                    currentProgress = 0f
                };
                copy.levelSpecificObjectives.Add(clonedObj);
            }

            return copy;
        }
    }
}
