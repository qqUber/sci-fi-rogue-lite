using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Data;
using SciFiRogueLite.Tutorial;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Enemy archetype types (D-07).
    /// </summary>
    public enum EnemyArchetype
    {
        FastWeak,     // Fast movement, low HP - swarm behavior
        SlowStrong,   // Slow movement, high HP - tank behavior
        Ranged        // Distance attacks - support behavior
    }

    /// <summary>
    /// Enemy AI state machine.
    /// </summary>
    public enum EnemyState
    {
        Idle,         // Waiting, scanning for player
        Chase,        // Moving toward player
        Attack,       // Performing attack action
        Stunned,      // Temporarily disabled
        Dead          // Waiting for removal
    }

    /// <summary>
    /// Manages enemy spawning and archetype configuration (D-07).
    /// Implements simple state machine AI: Idle → Chase → Attack.
    /// </summary>
    public class EnemyManager : MonoBehaviour
    {
        public event System.Action<EnemyAI> OnEnemySpawned;
        public event System.Action OnEnemyDied;
        [Header("Archetype Prefabs")]
        [Tooltip("Fast weak enemy - high speed, low HP")]
        public GameObject fastWeakPrefab;

        [Tooltip("Slow strong enemy - low speed, high HP")]
        public GameObject slowStrongPrefab;

        [Tooltip("Ranged enemy - distance attacks")]
        public GameObject rangedPrefab;

        [Header("Spawn Settings")]
        [Tooltip("Maximum enemies active at once (GDD 1.1: 17 max)")]
        public int maxEnemies = 17;

        [Tooltip("Minimum spawn distance from player")]
        public float minSpawnDistance = 5f;

        [Tooltip("Maximum spawn distance from player")]
        public float maxSpawnDistance = 15f;

        [Header("Debug")]
        public bool showDebugGizmos;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private Transform playerTransform;

    // Tutorial tracking (per D-25: contextual triggers)
    private bool hasTriggeredEnemyTutorial = false;

        private void Start()
        {
            GameObject player = null;
            try
            {
                player = GameObject.FindGameObjectWithTag("Player");
            }
            catch (UnityException)
            {
                // Tag may not be defined in early bootstrap scenes.
            }

            if (player == null)
            {
                PlayerController controller = Object.FindAnyObjectByType<PlayerController>();
                if (controller != null)
                {
                    player = controller.gameObject;
                }
            }

            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

    /// <summary>
    /// Spawn an enemy of the specified archetype at a random position.
    /// Uses EnemyPool if available (GDD 12.1), falls back to Instantiate.
    /// </summary>
    public GameObject SpawnEnemy(EnemyArchetype archetype, Vector2 position)
    {
        if (activeEnemies.Count >= maxEnemies) return null;

        GameObject prefab = GetPrefabForArchetype(archetype);
        if (prefab == null) return null;

        GameObject enemy;

        // Use EnemyPool if available (GDD 12.1)
        if (EnemyPool.Instance != null)
        {
            enemy = EnemyPool.Instance.Get(archetype, position);
        }
        else
        {
            enemy = Instantiate(prefab, position, Quaternion.identity);
        }

        activeEnemies.Add(enemy);

        // Initialize enemy AI
        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        if (ai != null)
        {
            ai.Initialize(archetype, playerTransform);
            OnEnemySpawned?.Invoke(ai);
        }

        // Trigger first enemy encounter tutorial (D-25: contextual triggers)
        if (!hasTriggeredEnemyTutorial)
        {
            TriggerEnemyTutorial();
        }

        return enemy;
    }

    /// <summary>
    /// Spawn enemy at random position inside a dungeon room (not just near player).
    /// Uses SimpleDungeonGenerator.GetEnemySpawnPosition() for room-based spawning.
    /// Falls back to player-relative position if no dungeon generator available.
    /// </summary>
    public GameObject SpawnEnemyRandom(EnemyArchetype archetype)
    {
        Vector2 spawnPosition;

        // Use dungeon generator for room-based spawning (enemies spawn INSIDE rooms)
        if (SciFiRogueLite.Generation.SimpleDungeonGenerator.Instance != null)
        {
            spawnPosition = SciFiRogueLite.Generation.SimpleDungeonGenerator.Instance.GetEnemySpawnPosition();
        }
        else if (playerTransform != null)
        {
            // Fallback: spawn relative to player (old behavior)
            Vector2 randomPos = Random.insideUnitCircle.normalized *
                Random.Range(minSpawnDistance, maxSpawnDistance);
            spawnPosition = (Vector2)playerTransform.position + randomPos;
        }
        else
        {
            return null;
        }

        return SpawnEnemy(archetype, spawnPosition);
    }

        /// <summary>
        /// Remove enemy from active list (when killed).
        /// </summary>
        public void RemoveEnemy(GameObject enemy)
        {
            activeEnemies.Remove(enemy);
        }

        private GameObject GetPrefabForArchetype(EnemyArchetype archetype)
        {
            switch (archetype)
            {
                case EnemyArchetype.FastWeak:
                    return fastWeakPrefab;
                case EnemyArchetype.SlowStrong:
                    return slowStrongPrefab;
                case EnemyArchetype.Ranged:
                    return rangedPrefab;
                default:
                    return null;
            }
        }

    private void OnDrawGizmos()
    {
        if (showDebugGizmos)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, minSpawnDistance);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxSpawnDistance);
        }
    }

    /// <summary>
    /// Trigger first enemy encounter tutorial (D-25: contextual triggers).
    /// </summary>
    private void TriggerEnemyTutorial()
    {
        if (TutorialSystem.Instance != null)
        {
            TutorialSystem.Instance.TriggerTutorial("first_enemy_encounter");
            hasTriggeredEnemyTutorial = true;
        }
    }
}

    /// <summary>
    /// Enemy AI controller with state machine behavior.
    /// </summary>
    public class EnemyAI : MonoBehaviour
    {
        [Header("Archetype")]
        public EnemyArchetype archetype;

        [Header("Data")]
        [Tooltip("Optional EnemyData asset used by weakness/synergy systems")]
        public EnemyData enemyData;

        [Header("Movement")]
        public float moveSpeed = 3f;
        public float chaseRange = 10f;
        public float attackRange = 2f;

        [Header("Combat")]
        public float maxHealth = 50f;
        public float damage = 10f;
        public float attackCooldown = 1f;
        public float knockbackResistance = 0.5f;

        [Header("Ranged Specific")]
        public GameObject projectilePrefab;
        public float projectileSpeed = 10f;
        public float rangedAttackRange = 8f;

    private EnemyState currentState = EnemyState.Idle;
    private Transform target;
    private float lastAttackTime;
    private float currentHealth;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    // Telegraph system (D-05)
    private TelegraphIndicator telegraph;
    private float telegraphDuration = 0.75f;
    
    // Weakness system (D-06)
    private WeaponType[] weaknesses;
    private float weaknessMultiplier = 1.5f;
    
    // Variant abilities (D-04)
    private List<AbilityData> activeAbilities = new List<AbilityData>();

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            currentHealth = maxHealth;
            
            if (rb != null)
            {
                rb.gravityScale = 0f;
                rb.freezeRotation = true;
            }

            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }
        }

    public void Initialize(EnemyArchetype arch, Transform player)
    {
        archetype = arch;
        enemyData = null;
        target = player;

        // Configure based on archetype
        switch (arch)
        {
            case EnemyArchetype.FastWeak:
                moveSpeed = 5f;
                maxHealth = 30f;
                damage = 5f;
                attackRange = 1.5f;
                break;

            case EnemyArchetype.SlowStrong:
                moveSpeed = 2f;
                maxHealth = 100f;
                damage = 20f;
                attackRange = 1f;
                break;

            case EnemyArchetype.Ranged:
                moveSpeed = 3f;
                maxHealth = 40f;
                damage = 8f;
                attackRange = rangedAttackRange;
                break;
        }

        currentHealth = maxHealth;
    }

    /// <summary>
    /// Initialize with EnemyData for variant support (D-04, D-05, D-06).
    /// </summary>
    public void Initialize(EnemyData data, Transform player)
    {
        enemyData = data;
        archetype = data.baseArchetype;
        target = player;

        // Get base stats from archetype
        float baseHealth, baseDamage, baseSpeed;
        switch (archetype)
        {
            case EnemyArchetype.FastWeak:
                baseHealth = 30f;
                baseDamage = 5f;
                baseSpeed = 5f;
                attackRange = 1.5f;
                break;

            case EnemyArchetype.SlowStrong:
                baseHealth = 100f;
                baseDamage = 20f;
                baseSpeed = 2f;
                attackRange = 1f;
                break;

            case EnemyArchetype.Ranged:
                baseHealth = 40f;
                baseDamage = 8f;
                baseSpeed = 3f;
                attackRange = rangedAttackRange;
                break;

            default:
                baseHealth = 50f;
                baseDamage = 10f;
                baseSpeed = 3f;
                attackRange = 2f;
                break;
        }

        // Apply variant multipliers (D-04)
        maxHealth = baseHealth * data.healthMultiplier;
        damage = baseDamage * data.damageMultiplier;
        moveSpeed = baseSpeed * data.speedMultiplier;
        knockbackResistance = data.knockbackResistance;

        // Configure telegraph (D-05)
        if (data.telegraphPrefab != null)
        {
            GameObject telegraphObj = Instantiate(data.telegraphPrefab, transform);
            telegraph = telegraphObj.GetComponent<TelegraphIndicator>();
            telegraphDuration = data.telegraphDuration;
        }

        // Configure abilities for Support/Tank variants
        if (data.abilities != null)
        {
            foreach (var ability in data.abilities)
            {
                activeAbilities.Add(ability);
            }
        }

        // Store weakness data (D-06)
        weaknesses = data.weaknesses;
        weaknessMultiplier = data.weaknessMultiplier;

        currentHealth = maxHealth;
    }

        private void Update()
        {
            if (target == null) return;

            float distanceToPlayer = Vector2.Distance(transform.position, target.position);

            switch (currentState)
            {
                case EnemyState.Idle:
                    UpdateIdle(distanceToPlayer);
                    break;
                case EnemyState.Chase:
                    UpdateChase(distanceToPlayer);
                    break;
                case EnemyState.Attack:
                    UpdateAttack(distanceToPlayer);
                    break;
            }
        }

        private void UpdateIdle(float distance)
        {
            if (distance <= chaseRange)
            {
                currentState = EnemyState.Chase;
            }
        }

        private void UpdateChase(float distance)
        {
            if (distance > chaseRange * 1.5f)
            {
                currentState = EnemyState.Idle;
                return;
            }

            if (distance <= GetActualAttackRange())
            {
                currentState = EnemyState.Attack;
                return;
            }

            // Move toward player
            Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;
            rb.linearVelocity = direction * moveSpeed;

            // Face player
            if (direction.x != 0)
            {
                transform.localScale = new Vector3(Mathf.Sign(direction.x), 1, 1);
            }
        }

    private void UpdateAttack(float distance)
    {
        if (distance > GetActualAttackRange() * 1.2f)
        {
            currentState = EnemyState.Chase;
            return;
        }

        // Stop moving when attacking
        rb.linearVelocity = Vector2.zero;

        // Perform attack if cooldown ready
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            // Show telegraph BEFORE attack (D-05)
            if (telegraph != null && target != null)
            {
                telegraph.ShowTelegraph(target.position, telegraphDuration);
                StartCoroutine(ExecuteAttackAfterTelegraph());
            }
            else
            {
                Attack();
            }
            lastAttackTime = Time.time;
        }
    }

    /// <summary>
    /// Executes attack after telegraph duration.
    /// </summary>
    private System.Collections.IEnumerator ExecuteAttackAfterTelegraph()
    {
        yield return new UnityEngine.WaitForSeconds(telegraphDuration);
        Attack();
        if (telegraph != null)
        {
            telegraph.HideTelegraph();
        }
    }

    private void Attack()
    {
        if (archetype == EnemyArchetype.Ranged)
        {
            // Ranged attack - fire projectile using pool (GDD 12.1)
            Vector2 direction = ((Vector2)target.position - (Vector2)transform.position).normalized;

            if (ProjectilePool.Instance != null)
            {
                ProjectilePool.Instance.GetEnemyProjectile(
                    transform.position, direction, projectileSpeed, damage, 5f);
            }
            else if (projectilePrefab != null)
            {
                // Fallback to Instantiate
                GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                Projectile proj = projectile.GetComponent<Projectile>();
                if (proj != null)
                {
                    proj.Initialize(direction, projectileSpeed, damage, 5f, false);
                }
            }
        }
        else
        {
            // Melee attack - check for player collision
            HitDetection player = target.GetComponent<HitDetection>();
            if (player != null)
            {
                float distance = Vector2.Distance(transform.position, target.position);
                if (distance <= GetActualAttackRange())
                {
                    player.TakeDamage(damage, transform.position,
                        ((Vector2)target.position - (Vector2)transform.position).normalized * 5f);
                }
            }
        }
    }

        private float GetActualAttackRange()
        {
            return archetype == EnemyArchetype.Ranged ? rangedAttackRange : attackRange;
        }

        /// <summary>
        /// Take damage and apply knockback.
        /// </summary>
        public void TakeDamage(float damage, Vector2 sourcePos, Vector2 knockback)
        {
            currentHealth -= damage;
            
            // Apply knockback
            if (rb != null)
            {
                rb.AddForce(knockback * (1f - knockbackResistance), ForceMode2D.Impulse);
            }

            // Visual feedback
            if (spriteRenderer != null)
            {
                StartCoroutine(FlashColor());
            }

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private System.Collections.IEnumerator FlashColor()
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = originalColor;
        }

        private void Die()
        {
            currentState = EnemyState.Dead;

            // Notify manager for removal
            EnemyManager manager = Object.FindAnyObjectByType<EnemyManager>();
            if (manager != null)
            {
                manager.RemoveEnemy(gameObject);
            }

            // Use pool return if available (GDD 12.1), otherwise Destroy
            if (EnemyPool.Instance != null)
            {
                EnemyPool.Instance.Return(gameObject, archetype);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
