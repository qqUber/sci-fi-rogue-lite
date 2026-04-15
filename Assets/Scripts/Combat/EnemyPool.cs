using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Object pool for enemies - GDD 12.1 compliance.
    /// Eliminates Instantiate/Destroy for combat entities.
    /// Pre-warms pool to maxEnemies size for zero runtime allocation.
    /// </summary>
    public class EnemyPool : MonoBehaviour
    {
        public static EnemyPool Instance { get; private set; }

        [Header("Pool Settings")]
        [Tooltip("Maximum pool size (should match GDD 1.1: 17)")]
        public int poolSize = 20;

        [Header("Prefabs")]
        public GameObject fastWeakPrefab;
        public GameObject slowStrongPrefab;
        public GameObject rangedPrefab;

        // Pools per archetype
        private Dictionary<EnemyArchetype, Queue<GameObject>> pools = new Dictionary<EnemyArchetype, Queue<GameObject>>();
        private Dictionary<EnemyArchetype, HashSet<GameObject>> active = new Dictionary<EnemyArchetype, HashSet<GameObject>>();

        // All active enemies across all archetypes
        private List<GameObject> allActive = new List<GameObject>();

        public int ActiveCount => allActive.Count;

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
        /// Initialize pools with prefabs. Call this after prefabs are assigned.
        /// </summary>
        public void Initialize()
        {
            // Initialize dictionaries
            foreach (EnemyArchetype arch in System.Enum.GetValues(typeof(EnemyArchetype)))
            {
                pools[arch] = new Queue<GameObject>();
                active[arch] = new HashSet<GameObject>();
            }

            // Pre-warm pools if prefabs are assigned
            if (fastWeakPrefab != null)
                PrewarmPool(EnemyArchetype.FastWeak, fastWeakPrefab, poolSize / 3 + 1);
            if (slowStrongPrefab != null)
                PrewarmPool(EnemyArchetype.SlowStrong, slowStrongPrefab, poolSize / 3 + 1);
            if (rangedPrefab != null)
                PrewarmPool(EnemyArchetype.Ranged, rangedPrefab, poolSize / 3 + 1);

            Debug.Log($"[EnemyPool] Initialized with {poolSize} total capacity");
        }

        private void PrewarmPool(EnemyArchetype archetype, GameObject prefab, int count)
        {
            for (int i = 0; i < count; i++)
            {
                GameObject obj = CreateNewEnemy(archetype, prefab);
                obj.SetActive(false);
                pools[archetype].Enqueue(obj);
            }
        }

        private GameObject CreateNewEnemy(EnemyArchetype archetype, GameObject prefab)
        {
            GameObject enemy = Instantiate(prefab);
            enemy.name = $"Pooled_{archetype}";
            enemy.SetActive(false);

            // Add pool return component if not present
            PoolReturnOnDeath returnComp = enemy.GetComponent<PoolReturnOnDeath>();
            if (returnComp == null)
            {
                returnComp = enemy.AddComponent<PoolReturnOnDeath>();
            }
            returnComp.archetype = archetype;

            return enemy;
        }

        /// <summary>
        /// Get an enemy from the pool. Creates new if pool is empty.
        /// </summary>
        public GameObject Get(EnemyArchetype archetype, Vector2 position)
        {
            GameObject prefab = GetPrefabForArchetype(archetype);
            if (prefab == null)
            {
                Debug.LogError($"[EnemyPool] No prefab for archetype {archetype}");
                return null;
            }

            GameObject enemy;
            Queue<GameObject> pool = pools[archetype];

            if (pool.Count > 0)
            {
                enemy = pool.Dequeue();
            }
            else
            {
                // Create new if pool exhausted
                enemy = CreateNewEnemy(archetype, prefab);
                Debug.LogWarning($"[EnemyPool] Pool exhausted for {archetype}, creating new");
            }

            // Activate and position
            enemy.transform.position = position;
            enemy.SetActive(true);
            active[archetype].Add(enemy);
            allActive.Add(enemy);

            return enemy;
        }

        /// <summary>
        /// Return enemy to pool. Called by PoolReturnOnDeath on death.
        /// </summary>
        public void Return(GameObject enemy, EnemyArchetype archetype)
        {
            if (enemy == null) return;

            enemy.SetActive(false);
            active[archetype].Remove(enemy);
            allActive.Remove(enemy);
            pools[archetype].Enqueue(enemy);
        }

        /// <summary>
        /// Return all active enemies to pool.
        /// </summary>
        public void ReturnAll()
        {
            // Create a copy of allActive to avoid modification during iteration
            List<GameObject> toReturn = new List<GameObject>(allActive);
            foreach (GameObject enemy in toReturn)
            {
                if (enemy == null) continue;

                EnemyAI ai = enemy.GetComponent<EnemyAI>();
                if (ai != null)
                {
                    Return(enemy, ai.archetype);
                }
            }
            allActive.Clear();
            foreach (var set in active.Values)
            {
                set.Clear();
            }
        }

        private GameObject GetPrefabForArchetype(EnemyArchetype archetype)
        {
            switch (archetype)
            {
                case EnemyArchetype.FastWeak: return fastWeakPrefab;
                case EnemyArchetype.SlowStrong: return slowStrongPrefab;
                case EnemyArchetype.Ranged: return rangedPrefab;
                default: return null;
            }
        }

        /// <summary>
        /// Set prefab for an archetype (used by GameBootstrapFix).
        /// </summary>
        public void SetPrefab(EnemyArchetype archetype, GameObject prefab)
        {
            switch (archetype)
            {
                case EnemyArchetype.FastWeak: fastWeakPrefab = prefab; break;
                case EnemyArchetype.SlowStrong: slowStrongPrefab = prefab; break;
                case EnemyArchetype.Ranged: rangedPrefab = prefab; break;
            }
        }
    }

    /// <summary>
    /// Component that returns enemy to pool on death.
    /// Added automatically by EnemyPool.
    /// </summary>
    public class PoolReturnOnDeath : MonoBehaviour
    {
        public EnemyArchetype archetype;
        private HitDetection hitDetection;

        private void Awake()
        {
            hitDetection = GetComponent<HitDetection>();
            if (hitDetection != null)
            {
                hitDetection.OnDeath += OnDeath;
            }
        }

        private void OnDestroy()
        {
            if (hitDetection != null)
            {
                hitDetection.OnDeath -= OnDeath;
            }
        }

        private void OnDeath()
        {
            if (EnemyPool.Instance != null)
            {
                EnemyPool.Instance.Return(gameObject, archetype);
            }
            else
            {
                // Fallback to Destroy if pool not available
                Destroy(gameObject, 0.1f);
            }
        }
    }
}
