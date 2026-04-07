using System.Collections.Generic;
using UnityEngine;

namespace SciFiRogueLite.VFX
{
    /// <summary>
    /// Priority levels for VFX spawning.
    /// Higher priority = more likely to spawn when budget tight.
    /// </summary>
    public enum VFXPriority
    {
        /// <summary>
        /// Explosions, boss attacks - always allowed (bypasses budget).
        /// </summary>
        Critical = 0,

        /// <summary>
        /// Combat hits, important feedback - uses reserved budget.
        /// </summary>
        High = 1,

        /// <summary>
        /// Status effects, buff/debuff visuals - standard priority.
        /// </summary>
        Medium = 2,

        /// <summary>
        /// Ambient, decorative effects - first to be rejected.
        /// </summary>
        Low = 3
    }

    /// <summary>
    /// Particle budget manager for Steam Deck optimization.
    /// Per D-06: 40-50 max particles per biome (45 midpoint).
    /// Per D-07: Pool sharing across biomes (single global budget).
    ///
    /// This system prevents VFX explosion during heavy combat on Steam Deck
    /// by enforcing a strict particle budget with priority-based spawning.
    /// Critical effects (explosions, boss attacks) bypass budget limits.
    /// </summary>
    public class ParticleBudgetManager : MonoBehaviour
    {
        /// <summary>
        /// Singleton instance.
        /// </summary>
        public static ParticleBudgetManager Instance { get; set; }

        [Header("Budget Settings (D-06)")]
        [Tooltip("Maximum active particles (midpoint of 40-50 range)")]
        [SerializeField] private int maxBudget = 45;

        [Tooltip("Slots reserved for critical effects")]
        [SerializeField] private int criticalReservation = 10;

        [Header("Priority Thresholds")]
        [Tooltip("High priority can use up to (maxBudget - criticalReservation)")]
        [SerializeField] private int highPriorityBudget = 35;

        [Tooltip("Medium priority has stricter limit")]
        [SerializeField] private int mediumPriorityBudget = 25;

        [Tooltip("Low priority limited to half budget")]
        [SerializeField] private int lowPriorityBudget = 22;

        // Active particle tracking
        private int activeParticleCount = 0;
        private Dictionary<int, ParticleSystem> activeSystems;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            activeSystems = new Dictionary<int, ParticleSystem>();
        }

        /// <summary>
        /// Check if a particle effect can be spawned based on priority and current budget.
        /// Per D-06: Critical effects always bypass budget.
        /// </summary>
        /// <param name="priority">Priority level of the effect</param>
        /// <returns>True if effect can spawn, false if budget exceeded</returns>
        public bool CanSpawn(VFXPriority priority)
        {
            // T-03-07-02: Critical priority bypasses budget (intentional)
            if (priority == VFXPriority.Critical)
            {
                LogBudgetStatus(priority, bypass: true);
                return true;
            }

            // Priority-based budget checks
            bool canSpawn = priority switch
            {
                VFXPriority.High => activeParticleCount < highPriorityBudget,
                VFXPriority.Medium => activeParticleCount < mediumPriorityBudget,
                VFXPriority.Low => activeParticleCount < lowPriorityBudget,
                _ => false
            };

            LogBudgetStatus(priority, bypass: false);
            return canSpawn;
        }

        /// <summary>
        /// Register an active particle effect.
        /// Increases active particle count by the system's maxParticles.
        /// </summary>
        /// <param name="ps">The particle system to register</param>
        public void RegisterParticleEffect(ParticleSystem ps)
        {
            if (ps == null) return;

            int instanceId = ps.GetInstanceID();
            if (activeSystems.ContainsKey(instanceId))
            {
                Debug.LogWarning($"[ParticleBudget] System already registered: {ps.name}");
                return;
            }

            int particleCount = ps.main.maxParticles;
            activeSystems[instanceId] = ps;

            // T-03-07-01: Clamp count to prevent overflow
            activeParticleCount = Mathf.Clamp(activeParticleCount + particleCount, 0, maxBudget * 2);

            Debug.Log($"[ParticleBudget] Registered {ps.name}: +{particleCount} particles | Active: {activeParticleCount}/{maxBudget}");
        }

        /// <summary>
        /// Unregister a particle effect (when it's returned to pool).
        /// Decreases active particle count.
        /// </summary>
        /// <param name="ps">The particle system to unregister</param>
        public void UnregisterParticleEffect(ParticleSystem ps)
        {
            if (ps == null) return;

            int instanceId = ps.GetInstanceID();
            if (!activeSystems.Remove(instanceId))
            {
                Debug.LogWarning($"[ParticleBudget] System not registered: {ps.name}");
                return;
            }

            int particleCount = ps.main.maxParticles;

            // T-03-07-01: Clamp count to prevent negative values
            activeParticleCount = Mathf.Clamp(activeParticleCount - particleCount, 0, maxBudget * 2);

            Debug.Log($"[ParticleBudget] Unregistered {ps.name}: -{particleCount} particles | Active: {activeParticleCount}/{maxBudget}");
        }

        /// <summary>
        /// Get current active particle count.
        /// </summary>
        public int GetActiveParticleCount()
        {
            return activeParticleCount;
        }

        /// <summary>
        /// Force set the active particle count (for testing).
        /// </summary>
        public void ForceSetCount(int count)
        {
            activeParticleCount = Mathf.Clamp(count, 0, maxBudget * 2);
        }

        /// <summary>
        /// Log budget status for debugging.
        /// Per T-03-07-03: Logs contain only particle counts (no user data).
        /// </summary>
        private void LogBudgetStatus(VFXPriority priority, bool bypass)
        {
            string status = bypass ? "BYPASS" : (CanSpawnInternal(priority) ? "ALLOWED" : "REJECTED");
            Debug.Log($"[ParticleBudget] Active: {activeParticleCount}/{maxBudget} | Priority: {priority} | Status: {status}");
        }

        /// <summary>
        /// Internal spawn check without logging (to avoid recursive logs).
        /// </summary>
        private bool CanSpawnInternal(VFXPriority priority)
        {
            if (priority == VFXPriority.Critical)
                return true;

            return priority switch
            {
                VFXPriority.High => activeParticleCount < highPriorityBudget,
                VFXPriority.Medium => activeParticleCount < mediumPriorityBudget,
                VFXPriority.Low => activeParticleCount < lowPriorityBudget,
                _ => false
            };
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
