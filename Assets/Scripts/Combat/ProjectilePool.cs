using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Object pool for projectiles - GDD 12.1 compliance.
    /// Pools player and enemy projectiles separately.
    /// Zero runtime allocation after initialization.
    /// </summary>
    public class ProjectilePool : MonoBehaviour
    {
        public static ProjectilePool Instance { get; private set; }

        [Header("Pool Settings")]
        [Tooltip("Initial pool size per projectile type")]
        public int initialPoolSize = 50;

        [Header("Player Projectile")]
        [Tooltip("Player projectile prefab")]
        public GameObject playerProjectilePrefab;

        [Header("Enemy Projectile")]
        [Tooltip("Enemy projectile prefab")]
        public GameObject enemyProjectilePrefab;

        // Separate pools for player and enemy
        private Queue<GameObject> playerPool = new Queue<GameObject>();
        private Queue<GameObject> enemyPool = new Queue<GameObject>();

        // Track all active projectiles
        private HashSet<GameObject> activeProjectiles = new HashSet<GameObject>();

        public int ActiveCount => activeProjectiles.Count;
        public int PlayerPoolCount => playerPool.Count;
        public int EnemyPoolCount => enemyPool.Count;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// Initialize pools with prefabs. Call after prefabs are assigned.
        /// </summary>
        public void Initialize()
        {
            // Pre-warm player projectile pool
            if (playerProjectilePrefab != null)
            {
                for (int i = 0; i < initialPoolSize; i++)
                {
                    GameObject proj = CreateProjectile(playerProjectilePrefab, true);
                    proj.SetActive(false);
                    playerPool.Enqueue(proj);
                }
            }

            // Pre-warm enemy projectile pool
            if (enemyProjectilePrefab != null)
            {
                for (int i = 0; i < initialPoolSize; i++)
                {
                    GameObject proj = CreateProjectile(enemyProjectilePrefab, false);
                    proj.SetActive(false);
                    enemyPool.Enqueue(proj);
                }
            }

            Debug.Log($"[ProjectilePool] Initialized - Player: {playerPool.Count}, Enemy: {enemyPool.Count}");
        }

        private GameObject CreateProjectile(GameObject prefab, bool isPlayerProjectile)
        {
            GameObject proj = Instantiate(prefab);
            proj.name = isPlayerProjectile ? "Pooled_PlayerProjectile" : "Pooled_EnemyProjectile";

            // Add return component
            ProjectileReturnOnDestroy returnComp = proj.GetComponent<ProjectileReturnOnDestroy>();
            if (returnComp == null)
            {
                returnComp = proj.AddComponent<ProjectileReturnOnDestroy>();
            }
            returnComp.isPlayerProjectile = isPlayerProjectile;

            return proj;
        }

        /// <summary>
        /// Get a player projectile from the pool.
        /// </summary>
        public GameObject GetPlayerProjectile(Vector2 position, Vector2 direction, 
            float speed, float damage, float lifetime)
        {
            return GetProjectile(true, position, direction, speed, damage, lifetime, false);
        }

        /// <summary>
        /// Get an enemy projectile from the pool.
        /// </summary>
        public GameObject GetEnemyProjectile(Vector2 position, Vector2 direction,
            float speed, float damage, float lifetime)
        {
            return GetProjectile(false, position, direction, speed, damage, lifetime, false);
        }

        private GameObject GetProjectile(bool isPlayer, Vector2 position, Vector2 direction,
            float speed, float damage, float lifetime, bool piercing)
        {
            Queue<GameObject> pool = isPlayer ? playerPool : enemyPool;
            GameObject prefab = isPlayer ? playerProjectilePrefab : enemyProjectilePrefab;

            if (prefab == null)
            {
                Debug.LogError($"[ProjectilePool] No prefab for {(isPlayer ? "player" : "enemy")} projectiles");
                return null;
            }

            GameObject proj = null;
            while (pool.Count > 0)
            {
                proj = pool.Dequeue();
                if (proj != null) break;
            }

            if (proj == null)
            {
                // Create new if pool exhausted or contained destroyed objects
                proj = CreateProjectile(prefab, isPlayer);
                Debug.LogWarning($"[ProjectilePool] Creating new {(isPlayer ? "player" : "enemy")} projectile (pool empty or invalid)");
            }

            // Initialize projectile
            proj.transform.position = position;
            proj.SetActive(true);
            activeProjectiles.Add(proj);

            // Configure projectile component
            Projectile projScript = proj.GetComponent<Projectile>();
            if (projScript != null)
            {
                projScript.Initialize(direction, speed, damage, lifetime, piercing);
            }

            return proj;
        }

        /// <summary>
        /// Return projectile to pool. Called by ProjectileReturnOnDestroy.
        /// </summary>
        public void Return(GameObject projectile, bool isPlayerProjectile)
        {
            if (projectile == null) return;

            projectile.SetActive(false);
            activeProjectiles.Remove(projectile);

            Queue<GameObject> pool = isPlayerProjectile ? playerPool : enemyPool;
            pool.Enqueue(projectile);
        }

        /// <summary>
        /// Return all active projectiles to pools.
        /// </summary>
        public void ReturnAll()
        {
            List<GameObject> toReturn = new List<GameObject>(activeProjectiles);
            foreach (GameObject proj in toReturn)
            {
                if (proj == null) continue;

                ProjectileReturnOnDestroy returnComp = proj.GetComponent<ProjectileReturnOnDestroy>();
                if (returnComp != null)
                {
                    Return(proj, returnComp.isPlayerProjectile);
                }
            }
            activeProjectiles.Clear();
        }

        /// <summary>
        /// Set player projectile prefab (used by GameBootstrapFix).
        /// </summary>
        public void SetPlayerProjectilePrefab(GameObject prefab)
        {
            playerProjectilePrefab = prefab;
        }

        /// <summary>
        /// Set enemy projectile prefab.
        /// </summary>
        public void SetEnemyProjectilePrefab(GameObject prefab)
        {
            enemyProjectilePrefab = prefab;
        }
    }

    /// <summary>
    /// Component that returns projectile to pool when destroyed or lifetime expires.
    /// </summary>
    public class ProjectileReturnOnDestroy : MonoBehaviour
    {
        public bool isPlayerProjectile;
        private Projectile projectile;
        private bool returned = false;

        private void Awake()
        {
            projectile = GetComponent<Projectile>();
        }

        private void OnDisable()
        {
            // Return to pool when disabled (lifetime expired or hit something)
            if (!returned && ProjectilePool.Instance != null)
            {
                returned = true;
                ProjectilePool.Instance.Return(gameObject, isPlayerProjectile);
            }
        }

        private void OnEnable()
        {
            returned = false;
        }
    }
}
