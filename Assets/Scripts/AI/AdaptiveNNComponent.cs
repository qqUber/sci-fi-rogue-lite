using UnityEngine;

namespace SciFiRogueLite.AI
{
    /// <summary>
    /// Rule-based behavior adaptation system.
    /// Analyzes combat patterns and adjusts NPC behavior signals.
    /// Replaces mock neural network with deterministic rules.
    /// </summary>
    public class AdaptiveNNComponent : MonoBehaviour
    {
        private const int ACTION_HISTORY_LENGTH = 10;
        private const int OBSERVATION_SIZE = ACTION_HISTORY_LENGTH + 4;

        public float AggressionSignal { get; private set; } = 0.5f;
        public float DefensivenessSignal { get; private set; } = 0.5f;
        public float ExplorationSignal { get; private set; } = 0.5f;

        private float[] observation = new float[OBSERVATION_SIZE];
        private int observationIndex = 0;

        private AdaptiveConfig config;
        private IHealthProvider health;
        private Transform player;

        private void Awake()
        {
            config = ScriptableObject.CreateInstance<AdaptiveConfig>();
            health = GetComponent<IHealthProvider>();
            InitializeObservation();
        }

        private void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }

        private void InitializeObservation()
        {
            for (int i = 0; i < observation.Length; i++)
            {
                observation[i] = 0.5f;
            }
        }

        private void Update()
        {
            if (player != null && health != null)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, player.position);
                float healthPercent = health.HealthPercent;
                UpdateObservation(healthPercent, distanceToPlayer);
            }
            else if (player != null)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, player.position);
                UpdateObservation(0.5f, distanceToPlayer);
            }
        }

        /// <summary>
        /// Update behavior signals based on combat observation.
        /// </summary>
        public void UpdateBehavior(float[] newObservation)
        {
            if (newObservation == null || newObservation.Length != OBSERVATION_SIZE)
            {
                AggressionSignal = 0.5f;
                DefensivenessSignal = 0.5f;
                ExplorationSignal = 0.5f;
                return;
            }

            observation = newObservation;
            ComputeSignals();
        }

        private void UpdateObservation(float healthPercent, float distanceToPlayer)
        {
            float normalizedDistance = Mathf.Clamp01(distanceToPlayer / 50f);
            
            observation[observationIndex % ACTION_HISTORY_LENGTH] = normalizedDistance;
            observation[ACTION_HISTORY_LENGTH] = healthPercent;
            observation[ACTION_HISTORY_LENGTH + 1] = 0.5f;
            observation[ACTION_HISTORY_LENGTH + 2] = normalizedDistance;
            observation[ACTION_HISTORY_LENGTH + 3] = Time.time % 60f / 60f;
            
            observationIndex++;
            
            ComputeSignals();
        }

        private void ComputeSignals()
        {
            float healthPercent = observation[ACTION_HISTORY_LENGTH];
            float distanceNorm = observation[ACTION_HISTORY_LENGTH + 2];
            
            AggressionSignal = ComputeAggression(healthPercent, distanceNorm);
            DefensivenessSignal = ComputeDefensiveness(healthPercent, distanceNorm);
            ExplorationSignal = ComputeExploration(healthPercent, distanceNorm);
        }

        private float ComputeAggression(float healthPercent, float distanceNorm)
        {
            float healthFactor = Mathf.Lerp(0.3f, 1.0f, healthPercent);
            float distanceFactor = Mathf.Lerp(1.0f, 0.3f, distanceNorm);
            float aggression = (healthFactor + distanceFactor) * 0.5f;
            
            if (healthPercent > 0.7f && distanceNorm < 0.3f)
            {
                aggression = Mathf.Min(1.0f, aggression + 0.2f);
            }
            
            return Mathf.Clamp01(aggression);
        }

        private float ComputeDefensiveness(float healthPercent, float distanceNorm)
        {
            float healthFactor = Mathf.Lerp(1.0f, 0.2f, healthPercent);
            float distanceFactor = Mathf.Lerp(0.5f, 1.0f, distanceNorm);
            float defensiveness = healthFactor * 0.7f + distanceFactor * 0.3f;
            
            if (healthPercent < 0.3f)
            {
                defensiveness = Mathf.Min(1.0f, defensiveness + 0.3f);
            }
            
            return Mathf.Clamp01(defensiveness);
        }

        private float ComputeExploration(float healthPercent, float distanceNorm)
        {
            float healthFactor = 1.0f - Mathf.Abs(healthPercent - 0.5f) * 2f;
            float distanceFactor = distanceNorm;
            float exploration = healthFactor * 0.6f + distanceFactor * 0.4f;
            
            if (healthPercent > 0.4f && healthPercent < 0.6f && distanceNorm > 0.5f)
            {
                exploration = Mathf.Min(1.0f, exploration + 0.2f);
            }
            
            return Mathf.Clamp01(exploration);
        }

        public float GetAdaptationSignal()
        {
            return AggressionSignal;
        }

        public float[] GetObservation()
        {
            return observation;
        }

        public void RecordCombatEvent(CombatEventType eventType, float impact = 1.0f)
        {
            int eventIndex = (int)eventType;
            if (eventIndex >= 0 && eventIndex < ACTION_HISTORY_LENGTH)
            {
                observation[eventIndex] = Mathf.Clamp01(observation[eventIndex] + impact * 0.1f);
            }
            
            ComputeSignals();
        }

        public enum CombatEventType
        {
            TookDamage,
            DealtDamage,
            PlayerDodge,
            PlayerAttack,
            LowHealth,
            HighHealth,
            CloseRange,
            FarRange
        }
    }

    [CreateAssetMenu(fileName = "AdaptiveConfig", menuName = "Roguelite/Adaptive Config")]
    public class AdaptiveConfig : ScriptableObject
    {
        [Header("Aggression Thresholds")]
        [Range(0f, 1f)] public float highHealthThreshold = 0.7f;
        [Range(0f, 1f)] public float closeDistanceThreshold = 0.3f;
        
        [Header("Defensiveness Thresholds")]
        [Range(0f, 1f)] public float lowHealthThreshold = 0.3f;
        
        [Header("Exploration Thresholds")]
        [Range(0f, 1f)] public float mediumHealthMin = 0.4f;
        [Range(0f, 1f)] public float mediumHealthMax = 0.6f;
        [Range(0f, 1f)] public float farDistanceThreshold = 0.5f;
    }

    /// <summary>
    /// Interface for health providers. Implement on enemy scripts.
    /// </summary>
    public interface IHealthProvider
    {
        float HealthPercent { get; }
        int CurrentHealth { get; }
        int MaxHealth { get; }
    }
}
