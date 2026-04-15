// ============================================================================
// Projectile.cs - Base projectile behavior for ranged weapons
// Place in: Assets/Scripts/Combat/Projectile.cs
// ============================================================================

using UnityEngine;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Core projectile component - handles movement, collision, and damage.
    /// Attach to projectile prefabs (BasicProjectile, etc.)
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class Projectile : MonoBehaviour
    {
        [Header("Projectile Settings")]
        [SerializeField] private float speed = 15f;
        [SerializeField] private float damage = 10f;
        [SerializeField] private float lifetime = 5f;
        [SerializeField] private bool destroyOnHit = true;
        [SerializeField] private bool hitPlayer = false; // Enemy projectiles hit player
        
        [Header("Visual Effects")]
        [SerializeField] private GameObject hitEffect;
        [SerializeField] private TrailRenderer trail;
        
        private Rigidbody2D rb;
        private Vector2 direction;
        private GameObject owner;
        private bool initialized = false;
        
        // Public properties for weapon configuration
        public float Speed { get => speed; set => speed = value; }
        public float Damage { get => damage; set => damage = value; }
        public float Lifetime { get => lifetime; set => lifetime = value; }
        public bool HitPlayer { get => hitPlayer; set => hitPlayer = value; }
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            
            // Configure Rigidbody2D for projectile
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            
            // Configure collider
            var col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }
        
        private void Start()
        {
            // Auto-destroy after lifetime
            if (lifetime > 0)
            {
                Destroy(gameObject, lifetime);
            }
        }
        
        /// <summary>
        /// Initialize projectile with direction and owner.
        /// Called by RangedWeapon.SpawnProjectile()
        /// </summary>
        public void Initialize(Vector2 direction, GameObject owner = null, float? speedOverride = null, float? damageOverride = null)
        {
            this.direction = direction.normalized;
            this.owner = owner;
            
            if (speedOverride.HasValue) speed = speedOverride.Value;
            if (damageOverride.HasValue) damage = damageOverride.Value;
            
            initialized = true;
            
            // Set velocity
            if (rb != null)
            {
                rb.linearVelocity = this.direction * speed;
            }
            
            // Rotate to face direction
            float angle = Mathf.Atan2(this.direction.y, this.direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
        
        private void Update()
        {
            if (!initialized) return;
            
            // Keep velocity consistent (in case of physics interference)
            if (rb != null && rb.linearVelocity.magnitude < speed * 0.9f)
            {
                rb.linearVelocity = direction * speed;
            }
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            HandleCollision(other);
        }
        
        private void HandleCollision(Collider2D other)
        {
            // Ignore collision with owner
            if (owner != null && other.gameObject == owner)
                return;
            
            // Ignore other projectiles
            if (other.GetComponent<Projectile>() != null)
                return;
            
            // Check if we should hit player or enemies
            bool shouldHit = false;
            
            if (hitPlayer)
            {
                // Enemy projectile - hits player
                if (other.CompareTag("Player"))
                    shouldHit = true;
            }
            else
            {
                // Player projectile - hits enemies
                if (other.CompareTag("Enemy") || other.GetComponent<EnemyBase>() != null)
                    shouldHit = true;
            }
            
            // Apply damage
            if (shouldHit)
            {
                ApplyDamage(other);
            }
            
            // Destroy on any solid object (walls, etc.)
            if (destroyOnHit)
            {
                SpawnHitEffect();
                Destroy(gameObject);
            }
        }
        
        private void ApplyDamage(Collider2D target)
        {
            // Try IDamageable interface first
            var damageable = target.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damage, gameObject);
                return;
            }
            
            // Fallback: Try direct health component
            var health = target.GetComponent<CharacterHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }
            
            // Try enemy base
            var enemy = target.GetComponent<EnemyBase>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
        
        private void SpawnHitEffect()
        {
            if (hitEffect != null)
            {
                Instantiate(hitEffect, transform.position, Quaternion.identity);
            }
        }
        
        private void OnDisable()
        {
            // Reset state for object pooling
            initialized = false;
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
}
