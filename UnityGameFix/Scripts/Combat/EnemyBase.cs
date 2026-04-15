// ============================================================================
// EnemyBase.cs - Base class for all enemy types
// Place in: Assets/Scripts/Combat/EnemyBase.cs
// ============================================================================

using UnityEngine;
using UnityEngine.AI;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Base enemy component - handles health, damage, and death.
    /// Extend for specific enemy behaviors (FastWeak, SlowStrong, Ranged).
    /// </summary>
    public abstract class EnemyBase : MonoBehaviour, IDamageable
    {
        [Header("Base Enemy Stats")]
        [SerializeField] protected float maxHealth = 100f;
        [SerializeField] protected float currentHealth;
        [SerializeField] protected float moveSpeed = 3f;
        [SerializeField] protected float damageToPlayer = 10f;
        [SerializeField] protected int experienceValue = 10;
        [SerializeField] protected float knockbackResistance = 0.5f;
        
        [Header("Visual Feedback")]
        [SerializeField] protected GameObject deathEffect;
        [SerializeField] protected float flashDuration = 0.1f;
        
        protected Transform player;
        protected Rigidbody2D rb;
        protected Collider2D col;
        protected SpriteRenderer spriteRenderer;
        protected bool isDead = false;
        protected bool isStunned = false;
        
        // Properties
        public float Health => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsDead => isDead;
        
        // Events
        public System.Action<float, float> OnHealthChanged; // current, max
        public System.Action OnDeath;
        
        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            
            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        
        protected virtual void Start()
        {
            currentHealth = maxHealth;
            FindPlayer();
        }
        
        protected virtual void FindPlayer()
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
        
        protected virtual void Update()
        {
            if (isDead || isStunned) return;
            
            // Override in derived classes for specific behavior
            UpdateBehavior();
        }
        
        /// <summary>
        /// Override for specific enemy AI behavior
        /// </summary>
        protected abstract void UpdateBehavior();
        
        /// <summary>
        /// Called by Projectile when hitting this enemy
        /// </summary>
        public virtual void TakeDamage(float damage, GameObject source = null)
        {
            if (isDead) return;
            
            currentHealth -= damage;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            
            // Visual feedback - flash red
            if (spriteRenderer != null)
            {
                StartCoroutine(FlashRed());
            }
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }
        
        protected System.Collections.IEnumerator FlashRed()
        {
            if (spriteRenderer != null)
            {
                Color originalColor = spriteRenderer.color;
                spriteRenderer.color = Color.red;
                yield return new WaitForSeconds(flashDuration);
                spriteRenderer.color = originalColor;
            }
        }
        
        protected virtual void Die()
        {
            if (isDead) return;
            isDead = true;
            
            // Disable collision
            if (col != null)
                col.enabled = false;
            
            // Spawn death effect
            if (deathEffect != null)
            {
                Instantiate(deathEffect, transform.position, Quaternion.identity);
            }
            
            // Notify wave manager
            OnDeath?.Invoke();
            
            // Destroy after small delay for effects
            Destroy(gameObject, 0.1f);
        }
        
        protected virtual void MoveTowardsPlayer()
        {
            if (player == null) return;
            
            Vector2 direction = (player.position - transform.position).normalized;
            
            if (rb != null)
            {
                rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
            }
        }
        
        protected virtual void OnCollisionEnter2D(Collision2D collision)
        {
            if (isDead) return;
            
            // Damage player on contact
            if (collision.gameObject.CompareTag("Player"))
            {
                var playerHealth = collision.gameObject.GetComponent<CharacterHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damageToPlayer);
                }
            }
        }
        
        /// <summary>
        /// Apply knockback to this enemy
        /// </summary>
        public virtual void ApplyKnockback(Vector2 direction, float force)
        {
            if (rb != null && knockbackResistance < 1f)
            {
                rb.AddForce(direction * force * (1f - knockbackResistance), ForceMode2D.Impulse);
            }
        }
        
        /// <summary>
        /// Stun enemy for duration
        /// </summary>
        public virtual void Stun(float duration)
        {
            if (!isStunned)
            {
                StartCoroutine(StunCoroutine(duration));
            }
        }
        
        protected System.Collections.IEnumerator StunCoroutine(float duration)
        {
            isStunned = true;
            yield return new WaitForSeconds(duration);
            isStunned = false;
        }
    }
}
