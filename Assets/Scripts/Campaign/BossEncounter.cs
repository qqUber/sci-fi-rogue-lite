using UnityEngine;

namespace SciFiRogueLite.Campaign
{
    /// <summary>
    /// Boss encounter component for boss level encounters.
    /// </summary>
    public class BossEncounter : MonoBehaviour
    {
        public int bossLevel;
        public string bossName;
        public float maxHealth;
        public float damageMultiplier = 1f;
        public GameObject lootPrefab;

        public event System.Action OnBossDefeated;

        private SciFiRogueLite.Combat.HitDetection hitDetection;

        private void Awake()
        {
            hitDetection = GetComponent<SciFiRogueLite.Combat.HitDetection>();
            if (hitDetection != null)
            {
                hitDetection.OnDeath += HandleBossDeath;
            }
        }

        private void HandleBossDeath()
        {
            OnBossDefeated?.Invoke();

            if (lootPrefab != null)
            {
                Instantiate(lootPrefab, transform.position, Quaternion.identity);
            }
        }
    }
}