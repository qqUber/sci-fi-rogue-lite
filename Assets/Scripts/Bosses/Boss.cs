using UnityEngine;

namespace SciFiRogueLite.Bosses
{
    /// <summary>
    /// Base class for all boss enemies.
    /// </summary>
    [RequireComponent(typeof(SciFiRogueLite.Combat.HitDetection))]
    public abstract class Boss : MonoBehaviour
    {
        [Header("Boss Settings")]
        public string bossName;
        public int bossId;
        public float maxHealth = 1000f;
        public BossPhase[] phases;

        protected int currentPhase = 0;
        protected SciFiRogueLite.Combat.HitDetection hitDetection;

        protected virtual void Awake()
        {
            hitDetection = GetComponent<SciFiRogueLite.Combat.HitDetection>();
            hitDetection.OnDeath += HandleBossDeath;
        }

        protected virtual void Start()
        {
            SetPhase(0);
        }

        protected virtual void SetPhase(int phaseIndex)
        {
            if (phaseIndex < phases.Length)
            {
                currentPhase = phaseIndex;
                Debug.Log($"Boss entered phase {currentPhase + 1}: {phases[currentPhase].phaseName}");
            }
        }

        protected abstract void HandleBossDeath();
    }

    /// <summary>
    /// Boss phase definition for multi-phase boss fights.
    /// </summary>
    [System.Serializable]
    public class BossPhase
    {
        public string phaseName;
        public float healthThreshold;
        public GameObject[] phaseEnemies;
        public float attackInterval;
    }
}