using UnityEngine;
using System.Collections;
using SciFiRogueLite.AI.BehaviourTree;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Campaign;
using SciFiRogueLite.Player;

namespace SciFiRogueLite.Story.NPC
{
    /// <summary>
    /// Ally archetypes with distinct combat roles.
    /// Each archetype has different stats and behavior patterns.
    /// </summary>
    public enum AllyArchetype
    {
        SupportHealer,    // Heals player periodically, low damage
        RangedAttacker,   // Distance attacks, medium damage
        Tank              // Draws enemy aggro, high HP
    }

    /// <summary>
    /// Combat ally NPC that assists the player temporarily.
    /// Integrates with DifficultyManager for stat scaling and
    /// uses behavior tree for AI combat behavior.
    /// Implements NPC-04: NPC allies that assist in combat temporarily.
    /// </summary>
    [RequireComponent(typeof(HitDetection))]
    public class AllyNPC : NPCComponent
    {
        [Header("Ally Configuration")]
        [Tooltip("Combat role archetype")]
        public AllyArchetype Archetype;

        [Tooltip("Duration in seconds before auto-despawn (0 = no limit)")]
        public float DurationSeconds = 60f;

        [Tooltip("Distance ally maintains from player when idle")]
        public float FollowDistance = 3f;

        [Tooltip("Maximum distance ally will pursue enemies")]
        public float MaxPursuitDistance = 15f;

        [Header("Combat Stats")]
        [Tooltip("Base damage per attack (scaled by DifficultyManager)")]
        public float BaseDamage = 10f;

        [Tooltip("Base maximum health (scaled by DifficultyManager)")]
        public float BaseHealth = 100f;

        [Tooltip("Attack range for combat actions")]
        public float AttackRange = 5f;

        [Tooltip("Cooldown between special ability uses")]
        public float SpecialAbilityCooldown = 10f;

        [Tooltip("Heal amount for SupportHealer archetype")]
        public float HealAmount = 20f;

        [Tooltip("Movement speed")]
        public float MoveSpeed = 3f;

        [Header("Detection")]
        [Tooltip("Trigger collider for enemy detection")]
        public SphereCollider DetectionCollider;

        [Tooltip("Layer mask for enemy detection")]
        public LayerMask EnemyLayer;

        // Runtime state
        private float _remainingDuration;
        private GameObject _targetEnemy;
        private BehaviourTreeRunner _btRunner;
        private HitDetection _hitDetection;
        private float _specialCooldownTimer;
        private float _targetAcquisitionTimer;
        private bool _isActive;
        private int _levelNumber;

        // Target acquisition interval (performance optimization)
        private const float TARGET_ACQUISITION_INTERVAL = 0.5f;

        /// <summary>
        /// Event fired when ally despawns.
        /// </summary>
        public event System.Action<AllyNPC> OnAllyDespawned;

        /// <summary>
        /// Initialize ally with archetype configuration and level scaling.
        /// Called by AllySpawnReward when spawning from quest completion.
        /// </summary>
        public void Initialize(AllyArchetype archetype, float duration, int levelNumber)
        {
            Archetype = archetype;
            DurationSeconds = duration;
            _levelNumber = levelNumber;

            // Apply archetype-specific stat modifiers
            ApplyArchetypeStats();

            // Apply difficulty scaling
            ApplyDifficultyScaling();

            // Begin duration countdown
            if (DurationSeconds > 0)
            {
                _remainingDuration = DurationSeconds;
            }

            _isActive = true;

            Debug.Log($"[AllyNPC] Spawned {Archetype} ally for {duration}s at level {levelNumber}");
        }

        protected override void Awake()
        {
            base.Awake();

            // Get required components
            _btRunner = GetComponent<BehaviourTreeRunner>();
            _hitDetection = GetComponent<HitDetection>();

            if (_hitDetection == null)
            {
                _hitDetection = gameObject.AddComponent<HitDetection>();
            }

            // Setup detection collider if not assigned
            if (DetectionCollider == null)
            {
                DetectionCollider = GetComponent<SphereCollider>();
                if (DetectionCollider == null)
                {
                    DetectionCollider = gameObject.AddComponent<SphereCollider>();
                }
            }

            DetectionCollider.isTrigger = true;
            DetectionCollider.radius = MaxPursuitDistance;

            // Subscribe to death event
            if (_hitDetection != null)
            {
                _hitDetection.OnDeath += HandleDeath;
            }
        }

        private void Update()
        {
            if (!_isActive) return;

            // Duration countdown
            if (DurationSeconds > 0)
            {
                _remainingDuration -= Time.deltaTime;
                if (_remainingDuration <= 0)
                {
                    Despawn();
                    return;
                }
            }

            // Target acquisition (throttled for performance)
            _targetAcquisitionTimer += Time.deltaTime;
            if (_targetAcquisitionTimer >= TARGET_ACQUISITION_INTERVAL)
            {
                _targetAcquisitionTimer = 0f;
                FindNearestEnemy();
            }

            // Behavior execution
            ExecuteBehavior();

            // Special ability cooldown
            if (_specialCooldownTimer > 0)
            {
                _specialCooldownTimer -= Time.deltaTime;
            }
        }

        /// <summary>
        /// Find the nearest enemy for targeting.
        /// Uses cached detection instead of FindGameObjectWithTag every frame.
        /// </summary>
        private void FindNearestEnemy()
        {
            Collider[] enemies = Physics.OverlapSphere(transform.position, MaxPursuitDistance, EnemyLayer);

            float nearestDistance = float.MaxValue;
            GameObject nearestEnemy = null;

            foreach (var enemyCollider in enemies)
            {
                float distance = Vector3.Distance(transform.position, enemyCollider.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestEnemy = enemyCollider.gameObject;
                }
            }

            _targetEnemy = nearestEnemy;
        }

        /// <summary>
        /// Execute archetype-specific behavior based on current state.
        /// </summary>
        private void ExecuteBehavior()
        {
            switch (Archetype)
            {
                case AllyArchetype.SupportHealer:
                    ExecuteSupportHealerBehavior();
                    break;
                case AllyArchetype.RangedAttacker:
                    ExecuteRangedAttackerBehavior();
                    break;
                case AllyArchetype.Tank:
                    ExecuteTankBehavior();
                    break;
            }
        }

        /// <summary>
        /// Support Healer: Heal player when nearby, attack enemies otherwise.
        /// </summary>
        private void ExecuteSupportHealerBehavior()
        {
            var player = PlayerCharacter.Instance;
            if (player == null) return;

            float distanceToPlayer = Vector3.Distance(transform.position, player.Position);

            // Priority 1: Heal player if health is below threshold
            if (player.HealthPercentage < 0.7f && distanceToPlayer <= AttackRange)
            {
                HealPlayer();
            }
            // Priority 2: Attack nearby enemy
            else if (_targetEnemy != null)
            {
                AttackTarget();
            }
            // Priority 3: Follow player
            else
            {
                FollowPlayer();
            }
        }

        /// <summary>
        /// Ranged Attacker: Maintain distance, attack enemies.
        /// </summary>
        private void ExecuteRangedAttackerBehavior()
        {
            if (_targetEnemy != null)
            {
                float distance = Vector3.Distance(transform.position, _targetEnemy.transform.position);

                // Attack if in range
                if (distance <= AttackRange)
                {
                    AttackTarget();
                }
                // Move to attack position
                else
                {
                    MoveTowards(_targetEnemy.transform.position);
                }
            }
            else
            {
                FollowPlayer();
            }
        }

        /// <summary>
        /// Tank: Engage nearest enemy, draw aggro.
        /// </summary>
        private void ExecuteTankBehavior()
        {
            if (_targetEnemy != null)
            {
                // Tank prioritizes engaging enemies
                AttackTarget();
            }
            else
            {
                FollowPlayer();
            }
        }

        /// <summary>
        /// Attack the current target enemy.
        /// </summary>
        private void AttackTarget()
        {
            if (_targetEnemy == null) return;

            float distance = Vector3.Distance(transform.position, _targetEnemy.transform.position);

            // Move into attack range if needed
            if (distance > AttackRange)
            {
                MoveTowards(_targetEnemy.transform.position);
            }

            // Apply damage (simplified - would integrate with actual combat system)
            var enemyHitDetection = _targetEnemy.GetComponent<HitDetection>();
            if (enemyHitDetection != null && distance <= AttackRange)
            {
                // TODO: Integrate with actual attack animation and timing
                enemyHitDetection.TakeDamage(BaseDamage, transform.position, (_targetEnemy.transform.position - transform.position).normalized);
            }
        }

        /// <summary>
        /// Heal the player (Support Healer special ability).
        /// </summary>
        private void HealPlayer()
        {
            if (_specialCooldownTimer > 0) return;

            var player = PlayerCharacter.Instance;
            if (player == null) return;

            // Apply heal (simplified - would integrate with PlayerCharacter health system)
            // TODO: Add Heal method to PlayerCharacter or use HealthComponent
            Debug.Log($"[AllyNPC] Healing player for {HealAmount} HP");

            _specialCooldownTimer = SpecialAbilityCooldown;
        }

        /// <summary>
        /// Follow the player when no enemies nearby.
        /// </summary>
        private void FollowPlayer()
        {
            var player = PlayerCharacter.Instance;
            if (player == null) return;

            float distanceToPlayer = Vector3.Distance(transform.position, player.Position);

            // Maintain follow distance
            if (distanceToPlayer > FollowDistance + 1f)
            {
                MoveTowards(player.Position);
            }
        }

        /// <summary>
        /// Move towards a target position.
        /// </summary>
        private void MoveTowards(Vector3 targetPosition)
        {
            Vector3 direction = (targetPosition - transform.position).normalized;
            transform.position += direction * MoveSpeed * Time.deltaTime;

            // Face movement direction
            if (direction != Vector3.zero)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle);
            }
        }

        /// <summary>
        /// Apply archetype-specific stat modifiers.
        /// </summary>
        private void ApplyArchetypeStats()
        {
            switch (Archetype)
            {
                case AllyArchetype.SupportHealer:
                    BaseDamage *= 0.5f;       // Low damage
                    BaseHealth *= 0.8f;       // Medium health
                    HealAmount = 20f;         // Healing output
                    AttackRange = 4f;         // Close range
                    MoveSpeed = 2.5f;         // Slower
                    break;

                case AllyArchetype.RangedAttacker:
                    BaseDamage *= 1.0f;       // Medium damage
                    BaseHealth *= 0.7f;       // Lower health
                    AttackRange = 7f;         // Long range
                    MoveSpeed = 3.5f;         // Faster
                    break;

                case AllyArchetype.Tank:
                    BaseDamage *= 0.7f;       // Low damage
                    BaseHealth *= 1.5f;       // High health
                    AttackRange = 2f;         // Melee range
                    MoveSpeed = 2f;           // Slow
                    break;
            }
        }

        /// <summary>
        /// Apply difficulty scaling based on current level.
        /// Allies scale inversely to enemies (easier levels = stronger allies).
        /// </summary>
        private void ApplyDifficultyScaling()
        {
            if (DifficultyManager.Instance == null) return;

            float difficultyMultiplier = DifficultyManager.Instance.GetDifficultyForLevel(_levelNumber);

            // Inverse scaling: harder levels = weaker allies (to maintain challenge)
            // At level 1 (1.0x): allies at full strength
            // At level 9 (3.2x): allies at 70% strength
            float allyStrengthMultiplier = Mathf.Lerp(1.0f, 0.7f, (difficultyMultiplier - 1.0f) / (3.2f - 1.0f));

            BaseDamage *= allyStrengthMultiplier;
            BaseHealth *= allyStrengthMultiplier;
            HealAmount *= allyStrengthMultiplier;

            // Update HitDetection max health
            if (_hitDetection != null)
            {
                _hitDetection.maxHealth = BaseHealth;
                _hitDetection.currentHealth = BaseHealth;
            }
        }

        /// <summary>
        /// Handle ally death - trigger despawn.
        /// </summary>
        private void HandleDeath()
        {
            Debug.Log($"[AllyNPC] {Archetype} ally died");
            Despawn();
        }

        /// <summary>
        /// Despawn the ally with cleanup.
        /// </summary>
        public void Despawn()
        {
            if (!_isActive) return;

            _isActive = false;

            // Unsubscribe from events
            if (_hitDetection != null)
            {
                _hitDetection.OnDeath -= HandleDeath;
            }

            // Fire despawn event
            OnAllyDespawned?.Invoke(this);

            Debug.Log($"[AllyNPC] {Archetype} ally despawned");

            // Destroy the game object
            Destroy(gameObject);
        }

        /// <summary>
        /// Check if ally is still active.
        /// </summary>
        public bool IsActive => _isActive;

        /// <summary>
        /// Get remaining duration (0 if unlimited).
        /// </summary>
        public float RemainingDuration => _remainingDuration;

        private void OnDrawGizmosSelected()
        {
            // Draw attack range
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, AttackRange);

            // Draw follow distance
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, FollowDistance);

            // Draw max pursuit distance
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, MaxPursuitDistance);
        }
    }
}
