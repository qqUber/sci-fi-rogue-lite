using UnityEngine;

namespace SciFiRogueLite.Simple.Combat
{
    public abstract class SimpleEnemyBase : MonoBehaviour, IDamageable
    {
        [SerializeField] protected float maxHealth = 100f;
        [SerializeField] protected float currentHealth;
        [SerializeField] protected float moveSpeed = 3f;
        [SerializeField] protected float damageToPlayer = 10f;
        [SerializeField] protected int experienceValue = 10;
        [SerializeField] protected float knockbackResistance = 0.5f;
        [SerializeField] protected GameObject deathEffect;
        [SerializeField] protected float flashDuration = 0.1f;

        protected Transform player;
        protected Rigidbody2D rb;
        protected Collider2D col;
        protected SpriteRenderer spriteRenderer;
        protected bool isDead = false;
        protected bool isStunned = false;

        public float Health => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsDead => isDead;

        public System.Action<float, float> OnHealthChanged;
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
            UpdateBehavior();
        }

        protected abstract void UpdateBehavior();

        public virtual void TakeDamage(float damage, GameObject source = null)
        {
            if (isDead) return;

            currentHealth -= damage;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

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

            if (col != null)
                col.enabled = false;

            if (deathEffect != null)
            {
                Instantiate(deathEffect, transform.position, Quaternion.identity);
            }

            OnDeath?.Invoke();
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

            if (collision.gameObject.CompareTag("Player"))
            {
                var playerHealth = collision.gameObject.GetComponent<SimpleCharacterHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damageToPlayer);
                }
            }
        }

        public virtual void ApplyKnockback(Vector2 direction, float force)
        {
            if (rb != null && knockbackResistance < 1f)
            {
                rb.AddForce(direction * force * (1f - knockbackResistance), ForceMode2D.Impulse);
            }
        }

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
