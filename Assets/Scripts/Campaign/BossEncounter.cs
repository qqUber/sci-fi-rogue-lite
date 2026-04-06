using UnityEngine;
using System.Collections;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Campaign
{
    /// <summary>
    /// Boss encounter component for boss level encounters.
    /// Monitors health for phase transitions per D-08.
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
        /// </summary>
        public static event System.Action<int> OnBossDefeated;

        /// <summary>
        /// Event invoked when boss transitions to a new phase.
        /// </summary>
        public event System.Action<int> OnPhaseTransition;

        public float Health => hitDetection != null ? hitDetection.currentHealth : 0f;

        private HitDetection hitDetection;
        private SpriteRenderer spriteRenderer;
        private int currentPhaseIndex = 0;
        private BossPhase currentPhase;
        private float lastAttackTime;
        private bool isTransitioning = false;

        private void Awake()
        {
            hitDetection = GetComponent<HitDetection>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (hitDetection != null)
            {
                hitDetection.OnDeath += HandleBossDeath;
            }
        }

        private void Update()
        {
            if (hitDetection == null || bossData == null || isTransitioning)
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

            // Stop current attack coroutine (if implemented)
            // attackCoroutine reference would be used here in full implementation

            // Play transition effects
            BossPhase newPhase = bossData.phases[newPhaseIndex];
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
            if (Time.time < lastAttackTime + currentPhase.attackInterval)
                return;

            // Select random pattern from current phase
            if (currentPhase.patterns != null && currentPhase.patterns.Length > 0)
            {
                AttackPattern pattern = currentPhase.patterns[Random.Range(0, currentPhase.patterns.Length)];
                ExecuteAttackPattern(pattern);
            }

            lastAttackTime = Time.time;
        }

        private void ExecuteAttackPattern(AttackPattern pattern)
        {
            // Pattern execution would be delegated to pattern components
            // See Tasks 4-7 for pattern implementation
            Debug.Log($"Boss {bossName} executing pattern: {pattern.patternName}");
        }

        private void HandleBossDeath()
        {
            Debug.Log($"Boss defeated: {bossName} (level {bossLevel})");

            // Invoke static event with boss level for progression system
            OnBossDefeated?.Invoke(bossLevel);

            if (lootPrefab != null)
            {
                Instantiate(lootPrefab, transform.position, Quaternion.identity);
            }
        }

        public void TakeDamage(float amount)
        {
            if (hitDetection != null)
            {
                hitDetection.ApplyDamage(amount);
            }
        }

        event System.Action ICombatEntity.OnDefeated
        {
            add => hitDetection.OnDeath += value;
            remove => hitDetection.OnDeath -= value;
        }
    }
}
