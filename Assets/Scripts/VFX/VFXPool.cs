using System.Collections.Generic;
using UnityEngine;

namespace SciFiRogueLite.VFX
{
    public enum EffectType
    {
        Hit,
        Explosion,
        Status
    }

    /// <summary>
    /// VFX object pooling system with pre-warming.
    /// Per D-12: Fixed pool sizes of 20 hit effects, 10 explosions, 10 status effects.
    /// Per D-13: Pre-warm all pools at scene load in Awake.
    /// Per D-14: Pool sharing across biomes (single global pool).
    /// Per D-15: Respect biome particle limits (pool counts fit within 40-50 max per biome budget).
    /// </summary>
    public class VFXPool : MonoBehaviour
    {
        /// <summary>
        /// Singleton instance.
        /// </summary>
        public static VFXPool Instance { get; private set; }

        [Header("Pool Sizes")]
        [Tooltip("Hit effect pool size (regular combat feedback)")]
        public int hitPoolSize = 20;

        [Tooltip("Explosion effect pool size (larger effects)")]
        public int explosionPoolSize = 10;

        [Tooltip("Status effect pool size (buffs/debuffs)")]
        public int statusPoolSize = 10;

        [Header("Prefabs")]
        [Tooltip("Hit effect prefab")]
        public GameObject hitEffectPrefab;

        [Tooltip("Explosion effect prefab")]
        public GameObject explosionEffectPrefab;

        [Tooltip("Status effect prefab")]
        public GameObject statusEffectPrefab;

        // Pool storage
        private Dictionary<EffectType, List<PooledEffect>> pools;
        private Dictionary<EffectType, int> poolSizes;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            InitializePoolSizes();
            PreWarmPools();
        }

        private void InitializePoolSizes()
        {
            poolSizes = new Dictionary<EffectType, int>
            {
                { EffectType.Hit, hitPoolSize },
                { EffectType.Explosion, explosionPoolSize },
                { EffectType.Status, statusPoolSize }
            };
        }

        /// <summary>
        /// Pre-warm all VFX pools at scene load.
        /// Per D-13: Zero mid-combat allocations.
        /// </summary>
        public void PreWarmPools()
        {
            pools = new Dictionary<EffectType, List<PooledEffect>>();

            // Create hit effects pool
            CreatePool(EffectType.Hit, hitPoolSize, hitEffectPrefab);
            
            // Create explosion effects pool
            CreatePool(EffectType.Explosion, explosionPoolSize, explosionEffectPrefab);
            
            // Create status effects pool
            CreatePool(EffectType.Status, statusPoolSize, statusEffectPrefab);

            Debug.Log($"VFXPool: Pre-warmed {hitPoolSize} hit, {explosionPoolSize} explosion, {statusPoolSize} status effects");
        }

        private void CreatePool(EffectType type, int count, GameObject prefab)
        {
            var pool = new List<PooledEffect>();
            pools[type] = pool;

            for (int i = 0; i < count; i++)
            {
                var effect = CreateEffect(type, prefab);
                pool.Add(effect);
            }
        }

        private PooledEffect CreateEffect(EffectType type, GameObject prefab)
        {
            // Use placeholder if prefab not assigned
            if (prefab == null)
            {
                prefab = CreatePlaceholderPrefab(type);
            }

            var obj = Instantiate(prefab, transform);
            obj.name = $"{type}Effect_Pooled";
            obj.SetActive(false);

            var pooledEffect = obj.GetComponent<PooledEffect>();
            if (pooledEffect == null)
            {
                pooledEffect = obj.AddComponent<PooledEffect>();
            }

            pooledEffect.effectType = type;
            return pooledEffect;
        }

        private GameObject CreatePlaceholderPrefab(EffectType type)
        {
            var obj = new GameObject($"{type}Effect_Placeholder");
            
// Add particle system for visual representation
        var ps = obj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;

        // Stop the system before modifying duration (Unity 6 requirement)
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        switch (type)
        {
            case EffectType.Hit:
                main.duration = 0.5f;
                main.startLifetime = 0.3f;
                break;
            case EffectType.Explosion:
                main.duration = 1.5f;
                main.startLifetime = 1f;
                break;
            case EffectType.Status:
                main.duration = 2f;
                main.loop = true;
                break;
        }

            var pooledEffect = obj.AddComponent<PooledEffect>();
            pooledEffect.effectType = type;
            pooledEffect.particleSystem = ps;

            return obj;
        }

        /// <summary>
        /// Get a pooled effect by type.
        /// Per T-02-01-02: Returns null if pool exhausted (graceful degradation).
        /// </summary>
        public PooledEffect GetPooledEffect(EffectType type)
        {
            if (!pools.ContainsKey(type))
            {
                Debug.LogWarning($"VFXPool: No pool for effect type {type}");
                return null;
            }

            var pool = pools[type];
            
            // Find available effect
            for (int i = 0; i < pool.Count; i++)
            {
                if (!pool[i].isActive)
                {
                    var effect = pool[i];
                    effect.gameObject.SetActive(true);
                    effect.Play();
                    return effect;
                }
            }

            // Pool exhausted
            return null;
        }

        /// <summary>
        /// Return effect to pool.
        /// Per T-02-01-04: Reset transform, disable ParticleSystem.
        /// </summary>
        public void ReturnPooledEffect(PooledEffect effect)
        {
            if (effect == null)
                return;

            effect.Reset();
        }

        /// <summary>
        /// Get pool count for testing.
        /// </summary>
        public int GetPoolCount(EffectType type)
        {
            if (!pools.ContainsKey(type))
                return 0;
            
            return pools[type].Count;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
