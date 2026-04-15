using UnityEngine;
using System.Collections;
using SciFiRogueLite.Core;
using SciFiRogueLite.Audio;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Handles hit detection, damage application, invincibility frames,
    /// and knockback (COMB-04).
    /// </summary>
    public class HitDetection : MonoBehaviour
    {
        [Header("Stats")]
        [Tooltip("Maximum health")]
        public float maxHealth = 100f;

        [Tooltip("Current health")]
        public float currentHealth;

    [Header("Hit Response - GDD 2.2 Values")]
    [Tooltip("Invincibility duration after being hit (GDD: 0.63s)")]
    public float invincibilityFrames = 0.63f;

    [Tooltip("Knockback force applied on hit (GDD: 12.5f)")]
    public float knockbackForce = 12.5f;

        [Tooltip("Flash duration on hit (seconds)")]
        public float hitFlashDuration = 0.1f;

        [Header("Debug")]
        public bool isPlayer;

        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private Color originalColor;
        private bool isInvincible;
        private Coroutine invincibilityCoroutine;

        public event System.Action<float, float> OnHealthChanged;
        public event System.Action OnDeath;

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            currentHealth = maxHealth;

            if (rb != null)
            {
                rb.gravityScale = 0f;
                rb.freezeRotation = true;
            }

            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }
        }

        /// <summary>
        /// Apply damage to this entity with knockback.
        /// </summary>
        /// <param name="damage">Amount of damage to apply</param>
        /// <param name="sourcePosition">Position of the damage source</param>
        /// <param name="knockbackDir">Direction and magnitude of knockback</param>
    public virtual void TakeDamage(float damage, Vector2 sourcePosition, Vector2 knockbackDir)
    {
        if (isInvincible) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        // Play hit sound
        if (isPlayer)
        {
            SoundManager.PlayHurt();
        }
        else
        {
            SoundManager.PlayEnemyHit();
        }

        if (invincibilityFrames > 0)
        {
            StartInvincibility();
        }

        if (rb != null && knockbackDir != Vector2.zero)
        {
            rb.AddForce(knockbackDir * knockbackForce, ForceMode2D.Impulse);
        }

        if (spriteRenderer != null)
        {
            StartCoroutine(HitFlash());
        }

        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.AddHitStop(0.11f);
        }

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        ShowDamageNumber(damage, sourcePosition);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

        /// <summary>
        /// Heal the entity (for player or health pickups).
        /// </summary>
        public virtual void Heal(float amount)
        {
            float oldHealth = currentHealth;
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            
            float healedAmount = currentHealth - oldHealth;
            if (healedAmount > 0)
            {
                OnHealthChanged?.Invoke(currentHealth, maxHealth);
                ShowDamageNumber(-healedAmount, transform.position, DamageType.Heal);
            }
        }

        /// <summary>
        /// Start invincibility period.
        /// </summary>
        public void StartInvincibility()
        {
            if (invincibilityCoroutine != null)
            {
                StopCoroutine(invincibilityCoroutine);
            }
            invincibilityCoroutine = StartCoroutine(InvincibilityFrames());
        }

    private IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        
        int flashCount = 15; // GDD 2.2: Flash 15 times over 0.63 seconds
        float flashInterval = invincibilityFrames / 30f;
        
        for (int i = 0; i < flashCount; i++)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }
            yield return new WaitForSeconds(flashInterval);
        }
        
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }
        
        isInvincible = false;
    }

        private IEnumerator HitFlash()
        {
            if (spriteRenderer == null) yield break;
            
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(hitFlashDuration);
            spriteRenderer.color = originalColor;
        }

        /// <summary>
        /// Show floating damage number (calls CombatFeedbackFX).
        /// </summary>
        private void ShowDamageNumber(float damage, Vector2 sourcePos, DamageType type = DamageType.Normal)
        {
            CombatFeedbackFX feedback = Object.FindAnyObjectByType<CombatFeedbackFX>();
            if (feedback != null)
            {
                Vector2 midPoint = (Vector2)transform.position + Vector2.up * 0.5f;
                feedback.ShowDamage(Mathf.Abs(damage), midPoint, type);
            }
        }

        /// <summary>
    /// Handle death.
    /// </summary>
    protected virtual void Die()
    {
        // Play death sound
        if (isPlayer)
        {
            SoundManager.PlayDeath();
        }
        else
        {
            SoundManager.PlayEnemyDeath();
        }

        OnDeath?.Invoke();
        Destroy(gameObject);
    }

        /// <summary>
        /// Check if entity is currently invincible.
        /// </summary>
        public bool IsInvincible()
        {
            return isInvincible;
        }

        /// <summary>
        /// Get health percentage (0-1).
        /// </summary>
        public float GetHealthPercent()
        {
            return maxHealth > 0 ? currentHealth / maxHealth : 0;
        }

        /// <summary>
        /// Apply direct damage without knockback (for boss encounters).
        /// </summary>
        public void ApplyDamage(float damage)
        {
            TakeDamage(damage, transform.position, Vector2.zero);
        }
    }
}
