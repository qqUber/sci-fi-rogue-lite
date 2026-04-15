using UnityEngine;

namespace SciFiRogueLite.Combat
{
    public class CharacterHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private float maxHealth = 100f;
        private float currentHealth;
        
        public float Health => currentHealth;
        public float MaxHealth => maxHealth;
        public float HealthPercent => currentHealth / maxHealth;
        
        public System.Action<float, float> OnHealthChanged;
        public System.Action OnDeath;
        public System.Action<float> OnDamageTaken;
        
        private void Start()
        {
            currentHealth = maxHealth;
        }
        
        public void TakeDamage(float damage, GameObject source = null)
        {
            currentHealth -= damage;
            currentHealth = Mathf.Max(currentHealth, 0);
            
            OnDamageTaken?.Invoke(damage);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }
        
        public void Heal(float amount)
        {
            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
        
        private void Die()
        {
            OnDeath?.Invoke();
        }
    }
}
