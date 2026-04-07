using UnityEngine;
using System.Collections;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Interface for combat entities (per Phase 1 combat system).
    /// </summary>
    public interface ICombatEntity
    {
        float Health { get; }
        void TakeDamage(float amount);
        event System.Action OnDefeated;
    }

    /// <summary>
    /// Boss encounter component for boss level encounters.
    /// Monitors health for phase transitions per D-08.
    /// Implements ICombatEntity for combat system integration.
    /// </summary>
    public class BossEncounter : MonoBehaviour, ICombatEntity
    {
        [Header("Boss Configuration")]
        public int bossLevel;
        public string bossName;
        public float maxHealth;
        public float damageMultiplier = 1f;
        public GameObject lootPrefab;

        [Header("Boss Data")]
        [Tooltip("Boss data asset with phases and patterns")]
        public BossData bossData;

        /// <summary>
        /// Global static event invoked when any boss is defeated.
        /// Used by LevelManager for progression.
        /// </summary>
        public static event System.Action<int> OnBossDefeated;

        /// <summary>
        /// Event invoked when boss transitions to a new phase.
        /// </summary>
        public event System.Action<int> OnPhaseTransition;

        /// <summary>
        /// Event invoked when boss is defeated (ICombatEntity).
        /// </summary>
        public event System.Action OnDefeated;

        public float Health => hitDetection != null ? hitDetection.currentHealth : 0f;

        private HitDetection hitDetection;
        private SpriteRenderer spriteRenderer;
        private int currentPhaseIndex = 0;
        private BossPhase currentPhase;
        private float lastAttackTime;
        private bool isTransitioning = false;
        private bool isDefeated = false;

        private void Awake()
        {
            hitDetection = GetComponent<HitDetection>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (hitDetection != null)
            {
                hitDetection.OnDeath += HandleBossDeath;
            }
        }

        private void OnDestroy()
        {
            if (hitDetection != null)
            {
                hitDetection.OnDeath -= HandleBossDeath;
            }
        }

        private void Update()
        {
            if (hitDetection == null || bossData == null || isTransitioning || isDefeated)
                return;

            float healthPercent = hitDetection.currentHealth / hitDetection.maxHealth;

            // Check phase transition
            int newPhaseIndex = GetCurrentPhaseIndex(healthPercent);
            if (newPhaseIndex != currentPhaseIndex && newPhaseIndex < bossData.phases.Length)
            {
                StartCoroutine(TransitionToPhase(newPhaseIndex));
            }

            // Execute current phase behavior
            if (!isTransitioning && currentPhase != null)
            {
                ExecutePhaseBehavior();
            }
        }

        /// <summary>
        /// Initialize boss with data from ScriptableObject.
        /// </summary>
        public void Initialize(BossData data)
        {
            bossData = data;
            bossName = data.bossName;
            maxHealth = data.maxHealth;

            if (bossData.phases != null && bossData.phases.Length > 0)
            {
                currentPhase = bossData.phases[0];
                currentPhaseIndex = 0;
            }

            // Initialize health
            if (hitDetection != null)
            {
                hitDetection.maxHealth = maxHealth;
                hitDetection.currentHealth = maxHealth;
            }

            Debug.Log($"Boss {bossName} initialized with {maxHealth} HP");
        }

        private int GetCurrentPhaseIndex(float healthPercent)
        {
            if (bossData == null || bossData.phases == null) return 0;

            for (int i = 0; i < bossData.phases.Length; i++)
            {
                if (healthPercent > bossData.phases[i].healthThreshold - 0.01f)
                {
                    return i;
                }
            }
            return bossData.phases.Length - 1;
        }

        private IEnumerator TransitionToPhase(int newPhaseIndex)
        {
            isTransitioning = true;

            BossPhase newPhase = bossData.phases[newPhaseIndex];

            // Play transition effects
            if (newPhase.phaseTransitionEffect != null)
            {
                Instantiate(newPhase.phaseTransitionEffect, transform.position, Quaternion.identity);
            }

            if (newPhase.phaseTransitionSound != null)
            {
                AudioSource.PlayClipAtPoint(newPhase.phaseTransitionSound, transform.position);
            }

            // Apply phase modifiers
            damageMultiplier = newPhase.damageMultiplier;

            // Visual tint
            if (spriteRenderer != null)
            {
                spriteRenderer.color = newPhase.phaseTintColor;
            }

            // Wait for transition duration
            yield return new WaitForSeconds(bossData.phaseTransitionDuration);

            currentPhaseIndex = newPhaseIndex;
            currentPhase = newPhase;
            isTransitioning = false;

            // Notify listeners
            OnPhaseTransition?.Invoke(newPhaseIndex);

            Debug.Log($"Boss {bossName} transitioned to phase {newPhaseIndex + 1}");
        }

        private void ExecutePhaseBehavior()
        {
            if (currentPhase == null || currentPhase.patterns == null || currentPhase.patterns.Length == 0)
                return;

            if (Time.time < lastAttackTime + currentPhase.attackInterval)
                return;

            // Select random pattern from current phase
            AttackPattern pattern = currentPhase.patterns[Random.Range(0, currentPhase.patterns.Length)];
            ExecuteAttackPattern(pattern);

            lastAttackTime = Time.time;
        }

        private void ExecuteAttackPattern(AttackPattern pattern)
        {
            // Pattern execution delegated to pattern components
            // This is a placeholder for the attack execution logic
            Debug.Log($"Boss {bossName} executing pattern: {pattern.patternName}");
        }

        private void HandleBossDeath()
        {
            if (isDefeated) return;
            isDefeated = true;

            Debug.Log($"Boss defeated: {bossName} (level {bossLevel})");

            // Invoke instance event (ICombatEntity)
            OnDefeated?.Invoke();

            // Invoke static event with boss level for progression system
            OnBossDefeated?.Invoke(bossLevel);

            // Drop loot
            if (lootPrefab != null)
            {
                Instantiate(lootPrefab, transform.position, Quaternion.identity);
            }
        }

        /// <summary>
        /// Apply damage to the boss (ICombatEntity).
        /// </summary>
        public void TakeDamage(float amount)
        {
            if (hitDetection != null)
            {
                hitDetection.ApplyDamage(amount);
            }
        }

        /// <summary>
        /// Check if the boss is currently in a phase transition.
        /// </summary>
        public bool IsTransitioning()
        {
            return isTransitioning;
        }

        /// <summary>
        /// Get the current phase index.
        /// </summary>
        public int GetCurrentPhase()
        {
            return currentPhaseIndex;
        }

        /// <summary>
        /// Get health percentage (0-1).
        /// </summary>
        public float GetHealthPercent()
        {
            if (hitDetection == null || hitDetection.maxHealth <= 0) return 0f;
            return hitDetection.currentHealth / hitDetection.maxHealth;
        }
    }
}
