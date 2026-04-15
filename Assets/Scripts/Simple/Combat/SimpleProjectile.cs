using UnityEngine;

namespace SciFiRogueLite.Simple.Combat
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class SimpleProjectile : MonoBehaviour
    {
        [SerializeField] private float speed = 15f;
        [SerializeField] private float damage = 10f;
        [SerializeField] private float lifetime = 5f;
        [SerializeField] private bool destroyOnHit = true;
        [SerializeField] private bool hitPlayer = false;
        [SerializeField] private GameObject hitEffect;

        private Rigidbody2D rb;
        private Vector2 direction;
        private GameObject owner;
        private bool initialized = false;

        public float Speed { get => speed; set => speed = value; }
        public float Damage { get => damage; set => damage = value; }
        public float Lifetime { get => lifetime; set => lifetime = value; }
        public bool HitPlayer { get => hitPlayer; set => hitPlayer = value; }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            var col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void Start()
        {
            if (lifetime > 0)
            {
                Destroy(gameObject, lifetime);
            }
        }

        public void Initialize(Vector2 direction, GameObject owner = null, float? speedOverride = null, float? damageOverride = null)
        {
            this.direction = direction.normalized;
            this.owner = owner;

            if (speedOverride.HasValue) speed = speedOverride.Value;
            if (damageOverride.HasValue) damage = damageOverride.Value;

            initialized = true;

            if (rb != null)
            {
                rb.linearVelocity = this.direction * speed;
            }

            float angle = Mathf.Atan2(this.direction.y, this.direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        private void Update()
        {
            if (!initialized) return;

            if (rb != null && rb.linearVelocity.magnitude < speed * 0.9f)
            {
                rb.linearVelocity = direction * speed;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (owner != null && other.gameObject == owner)
                return;

            if (other.GetComponent<SimpleProjectile>() != null)
                return;

            bool shouldHit = false;

            if (hitPlayer)
            {
                if (other.CompareTag("Player"))
                    shouldHit = true;
            }
            else
            {
                if (other.CompareTag("Enemy") || other.GetComponent<SimpleEnemyBase>() != null)
                    shouldHit = true;
            }

            if (shouldHit)
            {
                ApplyDamage(other);
            }

            if (destroyOnHit)
            {
                SpawnHitEffect();
                Destroy(gameObject);
            }
        }

        private void ApplyDamage(Collider2D target)
        {
            var damageable = target.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damage, gameObject);
                return;
            }

            var health = target.GetComponent<SimpleCharacterHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }

            var enemy = target.GetComponent<SimpleEnemyBase>();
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
            initialized = false;
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
}
