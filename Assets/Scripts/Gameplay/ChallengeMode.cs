using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Gameplay
{
    /// <summary>
    /// Challenge mode system that applies modifier stacks to runs.
    /// Manages active challenges and calculates combined multipliers.
    /// CHAL-02: Extended with level-specific objective tracking.
    /// </summary>
    public class ChallengeMode : MonoBehaviour
    {
        public static ChallengeMode Instance { get; private set; }

        [Header("Challenge Configurations")]
        [SerializeField] private List<ChallengeConfig> availableChallenges;
        [SerializeField] private List<ChallengeConfig> activeChallenges;

        [Header("State")]
        [SerializeField] private bool isChallengeModeActive = false;

        // Level-specific objective tracking (CHAL-02)
        [SerializeField] private int currentLevelIndex = -1;
        [SerializeField] private List<LevelObjective> currentLevelObjectives = new List<LevelObjective>();

        // Combined multipliers
        public float TotalDifficultyMultiplier { get; private set; } = 1f;
        public float TotalEnemyHealthMultiplier { get; private set; } = 1f;
        public float TotalEnemyDamageMultiplier { get; private set; } = 1f;
        public float TotalEnemySpeedMultiplier { get; private set; } = 1f;
        public float TotalScrapRewardMultiplier { get; private set; } = 1f;

        // Properties
        public List<ChallengeConfig> ActiveChallenges => activeChallenges.ToList();
        public bool IsChallengeModeActive => isChallengeModeActive;
        public bool HasActiveChallenges => activeChallenges.Count > 0;
        public List<LevelObjective> CurrentLevelObjectives => new List<LevelObjective>(currentLevelObjectives);

        // Events
        public System.Action OnChallengesChanged;
        public System.Action<ChallengeConfig> OnChallengeAdded;
        public System.Action<ChallengeConfig> OnChallengeRemoved;

        // CHAL-02: Level objective events
        public System.Action<LevelObjective> OnLevelObjectiveCompleted;
        public System.Action<int> OnLevelObjectivesLoaded; // int = levelIndex

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (availableChallenges == null)
            {
                availableChallenges = new List<ChallengeConfig>();
            }
            if (activeChallenges == null)
            {
                activeChallenges = new List<ChallengeConfig>();
            }

            LoadDefaultChallenges();
        }

        /// <summary>
        /// Load the default challenge configurations.
        /// </summary>
        private void LoadDefaultChallenges()
        {
            if (availableChallenges.Count == 0)
            {
                availableChallenges = new List<ChallengeConfig>
                {
                    CreateHardModeChallenge(),
                    CreateNoHealthRegenChallenge(),
                    CreateSpeedRunChallenge()
                };
            }
        }

        /// <summary>
        /// Create the Hard Mode challenge (+50% difficulty).
        /// </summary>
    private ChallengeConfig CreateHardModeChallenge()
    {
        ChallengeConfig config = ScriptableObject.CreateInstance<ChallengeConfig>();
            config.challengeId = "hard_mode";
            config.displayName = "Hard Mode";
            config.description = "Enemies deal 50% more damage and have 50% more health.";
            config.difficultyMultiplier = 1.5f;
            config.enemyHealthMultiplier = 1.5f;
            config.enemyDamageMultiplier = 1.5f;
            config.scrapRewardMultiplier = 2.0f; // Double rewards for completing
            return config;
        }

        /// <summary>
        /// Create the No Health Regen challenge.
        /// </summary>
    private ChallengeConfig CreateNoHealthRegenChallenge()
    {
        ChallengeConfig config = ScriptableObject.CreateInstance<ChallengeConfig>();
            config.challengeId = "no_health_regen";
            config.displayName = "No Health Regen";
            config.description = "Health regeneration is disabled. Health pickups are reduced by 50%.";
            config.difficultyMultiplier = 1.3f;
            config.disableHealthRegen = true;
            config.disableHealthPickups = true;
            config.scrapRewardMultiplier = 1.5f;
            return config;
        }

        /// <summary>
        /// Create the Speed Run challenge (2x enemy speed).
        /// </summary>
    private ChallengeConfig CreateSpeedRunChallenge()
    {
        ChallengeConfig config = ScriptableObject.CreateInstance<ChallengeConfig>();
            config.challengeId = "speed_run";
            config.displayName = "Speed Run";
            config.description = "Enemies move and attack 2x faster. 25% bonus scrap per kill.";
            config.difficultyMultiplier = 1.4f;
            config.doubleEnemySpeed = true;
            config.enemySpeedMultiplier = 2.0f;
            config.scrapRewardMultiplier = 1.25f;
            return config;
        }

        /// <summary>
        /// Get all available challenges.
        /// </summary>
        public List<ChallengeConfig> GetAvailableChallenges()
        {
            return availableChallenges.ToList();
        }

        /// <summary>
        /// Add a challenge to the active set.
        /// </summary>
        public void AddChallenge(ChallengeConfig challenge)
        {
            if (challenge == null || activeChallenges.Any(c => c.challengeId == challenge.challengeId))
            {
                return;
            }

            activeChallenges.Add(challenge);
            isChallengeModeActive = true;
            RecalculateMultipliers();

            OnChallengeAdded?.Invoke(challenge);
            OnChallengesChanged?.Invoke();

            Debug.Log($"ChallengeMode: Added challenge '{challenge.displayName}'");
        }

        /// <summary>
        /// Add a challenge by ID.
        /// </summary>
        public void AddChallengeById(string challengeId)
        {
            ChallengeConfig challenge = availableChallenges.FirstOrDefault(c => c.challengeId == challengeId);
            if (challenge != null)
            {
                AddChallenge(challenge);
            }
        }

        /// <summary>
        /// Remove a challenge from the active set.
        /// </summary>
        public void RemoveChallenge(ChallengeConfig challenge)
        {
            if (challenge == null || !activeChallenges.Contains(challenge))
            {
                return;
            }

            activeChallenges.Remove(challenge);
            isChallengeModeActive = activeChallenges.Count > 0;
            RecalculateMultipliers();

            OnChallengeRemoved?.Invoke(challenge);
            OnChallengesChanged?.Invoke();

            Debug.Log($"ChallengeMode: Removed challenge '{challenge.displayName}'");
        }

        /// <summary>
        /// Clear all active challenges.
        /// </summary>
        public void ClearActiveChallenges()
        {
            activeChallenges.Clear();
            isChallengeModeActive = false;
            RecalculateMultipliers();

            OnChallengesChanged?.Invoke();
        }

        /// <summary>
        /// Check if a specific challenge is active.
        /// </summary>
        public bool IsChallengeActive(string challengeId)
        {
            return activeChallenges.Any(c => c.challengeId == challengeId);
        }

        /// <summary>
        /// Recalculate combined multipliers from all active challenges.
        /// Multipliers stack multiplicatively.
        /// </summary>
        private void RecalculateMultipliers()
        {
            TotalDifficultyMultiplier = 1f;
            TotalEnemyHealthMultiplier = 1f;
            TotalEnemyDamageMultiplier = 1f;
            TotalEnemySpeedMultiplier = 1f;
            TotalScrapRewardMultiplier = 1f;

            foreach (ChallengeConfig challenge in activeChallenges)
            {
                TotalDifficultyMultiplier *= challenge.difficultyMultiplier;
                TotalEnemyHealthMultiplier *= challenge.enemyHealthMultiplier;
                TotalEnemyDamageMultiplier *= challenge.enemyDamageMultiplier;
                TotalEnemySpeedMultiplier *= challenge.enemySpeedMultiplier;
                TotalScrapRewardMultiplier *= challenge.scrapRewardMultiplier;
            }

            Debug.Log($"ChallengeMode: Multipliers - Diff:{TotalDifficultyMultiplier:F2}x Health:{TotalEnemyHealthMultiplier:F2}x " +
                      $"Damage:{TotalEnemyDamageMultiplier:F2}x Speed:{TotalEnemySpeedMultiplier:F2}x Scrap:{TotalScrapRewardMultiplier:F2}x");
        }

        /// <summary>
        /// Get the combined difficulty multiplier.
        /// </summary>
        public float GetDifficultyMultiplier()
        {
            return TotalDifficultyMultiplier;
        }

        /// <summary>
        /// Get the combined enemy health multiplier.
        /// </summary>
        public float GetEnemyHealthMultiplier()
        {
            return TotalEnemyHealthMultiplier;
        }

        /// <summary>
        /// Get the combined enemy damage multiplier.
        /// </summary>
        public float GetEnemyDamageMultiplier()
        {
            return TotalEnemyDamageMultiplier;
        }

        /// <summary>
        /// Get the combined enemy speed multiplier.
        /// </summary>
        public float GetEnemySpeedMultiplier()
        {
            return TotalEnemySpeedMultiplier;
        }

        /// <summary>
        /// Get the combined scrap reward multiplier.
        /// </summary>
        public float GetScrapRewardMultiplier()
        {
            return TotalScrapRewardMultiplier;
        }

        /// <summary>
        /// Check if health regen is disabled.
        /// </summary>
        public bool IsHealthRegenDisabled()
        {
            return activeChallenges.Any(c => c.disableHealthRegen);
        }

        /// <summary>
        /// Check if health pickups are disabled.
        /// </summary>
        public bool AreHealthPickupsDisabled()
        {
            return activeChallenges.Any(c => c.disableHealthPickups);
        }

        /// <summary>
        /// Get damage reduction amount if player damage is reduced.
        /// </summary>
        public float GetPlayerDamageReduction()
        {
            ChallengeConfig reductionChallenge = activeChallenges.FirstOrDefault(c => c.reducePlayerDamage);
            return reductionChallenge?.damageReductionAmount ?? 1f;
        }

        /// <summary>
        /// Get a unique identifier for the current challenge combination.
        /// Used for high score tracking.
        /// </summary>
        public string GetChallengeCombinationId()
        {
            if (activeChallenges.Count == 0)
            {
                return "none";
            }

            var sortedIds = activeChallenges.Select(c => c.challengeId).OrderBy(id => id);
            return string.Join("+", sortedIds);
        }

        /// <summary>
        /// Get display text for current challenge combination.
        /// </summary>
        public string GetChallengeCombinationDisplayText()
        {
            if (activeChallenges.Count == 0)
            {
                return "No Challenges";
            }

            return string.Join(", ", activeChallenges.Select(c => c.displayName));
        }

        #region Level-Specific Objectives (CHAL-02)

        /// <summary>
        /// Set the current level and load objectives for it.
        /// Called by LevelManager when transitioning to a new level.
        /// </summary>
        public void SetCurrentLevel(int levelIndex)
        {
            currentLevelIndex = levelIndex;
            LoadLevelObjectives(levelIndex);
        }

        /// <summary>
        /// Load objectives for a specific level from all active challenges.
        /// </summary>
        private void LoadLevelObjectives(int levelIndex)
        {
            currentLevelObjectives.Clear();

            foreach (var challenge in activeChallenges)
            {
                var objectives = challenge.GetObjectivesForLevel(levelIndex);
                currentLevelObjectives.AddRange(objectives);
            }

            if (currentLevelObjectives.Count > 0)
            {
                Debug.Log($"[ChallengeMode] Loaded {currentLevelObjectives.Count} objectives for level {levelIndex}");
                foreach (var obj in currentLevelObjectives)
                {
                    Debug.Log($"  - {obj.description}");
                }
            }

            OnLevelObjectivesLoaded?.Invoke(levelIndex);
        }

        /// <summary>
        /// Update objective progress for a specific type.
        /// Called by gameplay systems (enemy kills, time tracking, etc.)
        /// </summary>
        public void UpdateObjectiveProgress(ChallengeObjectiveType objectiveType, float progress)
        {
            foreach (var obj in currentLevelObjectives)
            {
                if (obj.objectiveType == objectiveType && !obj.isCompleted)
                {
                    obj.currentProgress = progress;

                    // Check if objective is met
                    if (CheckObjectiveCompletion(obj))
                    {
                        obj.isCompleted = true;
                        Debug.Log($"[ChallengeMode] Objective completed: {obj.description}");
                        OnLevelObjectiveCompleted?.Invoke(obj);
                    }
                }
            }
        }

        /// <summary>
        /// Add progress to an objective (for cumulative objectives like enemy kills).
        /// </summary>
        public void AddObjectiveProgress(ChallengeObjectiveType objectiveType, float amount)
        {
            foreach (var obj in currentLevelObjectives)
            {
                if (obj.objectiveType == objectiveType && !obj.isCompleted)
                {
                    obj.currentProgress += amount;

                    // Check if objective is met
                    if (CheckObjectiveCompletion(obj))
                    {
                        obj.isCompleted = true;
                        Debug.Log($"[ChallengeMode] Objective completed: {obj.description}");
                        OnLevelObjectiveCompleted?.Invoke(obj);
                    }
                }
            }
        }

        /// <summary>
        /// Check if an objective has been met.
        /// </summary>
        public bool CheckObjectiveCompletion(LevelObjective objective)
        {
            if (objective.isCompleted)
            {
                return true;
            }

            switch (objective.objectiveType)
            {
                case ChallengeObjectiveType.Time:
                    // Time objective: complete level within time limit (lower is better)
                    return objective.currentProgress > 0 && objective.currentProgress <= objective.objectiveTarget;

                case ChallengeObjectiveType.Enemies:
                case ChallengeObjectiveType.Items:
                    // Cumulative objectives: meet or exceed target
                    return objective.currentProgress >= objective.objectiveTarget;

                case ChallengeObjectiveType.Health:
                    // Health objective: take less than X damage (current health must be high enough)
                    return objective.currentProgress >= objective.objectiveTarget;

                case ChallengeObjectiveType.NoDamage:
                    // No damage: current progress must be 1 (true)
                    return objective.currentProgress >= 1f;

                case ChallengeObjectiveType.SpeedKill:
                    // Speed kill: kill X enemies within time window
                    return objective.currentProgress >= objective.objectiveTarget;

                case ChallengeObjectiveType.PerfectClear:
                    // Perfect clear: all conditions met (progress is 1.0 when complete)
                    return objective.currentProgress >= 1f;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Check if all current level objectives are completed.
        /// </summary>
        public bool AreAllLevelObjectivesCompleted()
        {
            if (currentLevelObjectives.Count == 0)
            {
                return true; // No objectives = automatically complete
            }

            return currentLevelObjectives.All(obj => obj.isCompleted);
        }

        /// <summary>
        /// Get total bonus multiplier for completed objectives.
        /// </summary>
        public float GetTotalObjectiveBonusMultiplier()
        {
            float totalBonus = 1f;
            foreach (var obj in currentLevelObjectives)
            {
                if (obj.isCompleted)
                {
                    totalBonus *= obj.bonusMultiplier;
                }
            }
            return totalBonus;
        }

        /// <summary>
        /// Get objectives for display in UI.
        /// </summary>
        public List<LevelObjective> GetCurrentLevelObjectives()
        {
            return new List<LevelObjective>(currentLevelObjectives);
        }

        /// <summary>
        /// Reset objectives when clearing challenges.
        /// </summary>
        public void ClearLevelObjectives()
        {
            currentLevelIndex = -1;
            currentLevelObjectives.Clear();
        }

        #endregion
    }
}
