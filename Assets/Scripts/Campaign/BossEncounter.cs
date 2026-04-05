using UnityEngine;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Campaign
{
    /// <summary>
    /// Boss encounter component for boss level encounters.
    /// </summary>
    public class BossEncounter : MonoBehaviour, ICombatEntity
    {
        public int bossLevel;
        public string bossName;
        public float maxHealth;
        public float damageMultiplier = 1f;
        public GameObject lootPrefab;

        /// <summary>
        /// Global static event invoked when any boss is defeated.
        /// </summary>
        public static event System.Action<int> OnBossDefeated;

        public float Health => hitDetection != null ? hitDetection.currentHealth : 0f;
        
        private HitDetection hitDetection;

        private void Awake()
        {
            hitDetection = GetComponent<HitDetection>();
            if (hitDetection != null)
            {
                hitDetection.OnDeath += HandleBossDeath;
            }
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