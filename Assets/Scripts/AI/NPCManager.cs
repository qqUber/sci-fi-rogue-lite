using UnityEngine;
using System;
using System.Collections.Generic;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Progression;

namespace SciFiRogueLite.AI
{
    public enum NPCType
    {
        Drone,
        Soldier,
        Heavy,
        Sniper,
        Medic
    }

    [Serializable]
    public struct BehaviorModification
    {
        public float AggressionMultiplier;
        public float DefensivenessMultiplier;
        public float ExplorationMultiplier;
    }

    public class NPCManager : MonoBehaviour
    {
        [SerializeField] private EnemyManager _enemyManager;
        [SerializeField] private RunScaler _runScaler;

        private readonly Dictionary<NPCType, BehaviorModification> _behaviorModifiers = new();
        private readonly Dictionary<NPCType, float> _personalitySeeds = new();

        public event Action<NPCType, BehaviorModification> OnNPCBehaviorModified;

        private void Awake()
        {
            InitializeDefaultModifiers();
        }

        private void OnEnable()
        {
            if (_runScaler != null)
            {
                _runScaler.OnDifficultyChanged += HandleDifficultyChanged;
            }

            if (_enemyManager != null)
            {
                _enemyManager.OnEnemySpawned += HandleEnemySpawned;
            }
        }

        private void OnDisable()
        {
            if (_runScaler != null)
            {
                _runScaler.OnDifficultyChanged -= HandleDifficultyChanged;
            }

            if (_enemyManager != null)
            {
                _enemyManager.OnEnemySpawned -= HandleEnemySpawned;
            }
        }

        private void InitializeDefaultModifiers()
        {
            foreach (NPCType type in Enum.GetValues(typeof(NPCType)))
            {
                _behaviorModifiers[type] = new BehaviorModification
                {
                    AggressionMultiplier = 1.0f,
                    DefensivenessMultiplier = 1.0f,
                    ExplorationMultiplier = 1.0f
                };

                _personalitySeeds[type] = UnityEngine.Random.value;
            }
        }

        public void ModifyNPCBehavior(NPCType type, BehaviorModification mod)
        {
            _behaviorModifiers[type] = mod;
            OnNPCBehaviorModified?.Invoke(type, mod);
        }

        public BehaviorModification GetBehaviorModification(NPCType type)
        {
            return _behaviorModifiers.TryGetValue(type, out var mod) ? mod : default;
        }

        public float GetPersonalitySeed(NPCType type)
        {
            return _personalitySeeds.TryGetValue(type, out var seed) ? seed : 0.5f;
        }

    public void SpawnNPC(NPCType type, Vector3 position)
    {
        // Note: NPCType maps to EnemyArchetype, not EnemyType
        // Default difficulty when no run context is available
        float difficulty = 1.0f;

        // Apply difficulty scaling to NPC stats
        EnemyArchetype enemyArchetype = type switch
        {
            NPCType.Drone => EnemyArchetype.FastWeak,
            NPCType.Soldier => EnemyArchetype.SlowStrong,
            NPCType.Heavy => EnemyArchetype.SlowStrong,
            NPCType.Sniper => EnemyArchetype.Ranged,
            NPCType.Medic => EnemyArchetype.Ranged,
            _ => EnemyArchetype.FastWeak
        };

        _enemyManager?.SpawnEnemy(enemyArchetype, position);
    }

    private void HandleDifficultyChanged(float difficulty)
    {
        // Adjust behavior modifiers based on current difficulty
        foreach (var type in _behaviorModifiers.Keys)
        {
            var mod = _behaviorModifiers[type];
            mod.AggressionMultiplier = Mathf.Clamp01(0.7f + difficulty * 0.3f);
            _behaviorModifiers[type] = mod;
        }
    }

        private void HandleEnemySpawned(EnemyAI enemy)
        {
            // Assign adaptive neural network component to newly spawned enemies
            if (!enemy.TryGetComponent(out AdaptiveNNComponent adaptiveNN))
            {
                adaptiveNN = enemy.gameObject.AddComponent<AdaptiveNNComponent>();
            }

            // Apply current behavior modifiers
            if (System.Enum.TryParse(enemy.archetype.ToString(), out NPCType npcType))
            {
                var mod = GetBehaviorModification(npcType);
                // Apply modifiers to adaptive NN component
            }
        }
    }
}
