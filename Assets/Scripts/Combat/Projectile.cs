using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Audio;
using SciFiRogueLite.Core;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Combat
{
    public class Projectile : MonoBehaviour
    {
        private Vector2 direction;
        private float speed = 20f;
        private float damage = 10f;
        private float lifetime = 5f;
        private bool piercing = false;
        private List<GameObject> hitEnemies = new List<GameObject>();

        private WeaponData weaponData;
        private WeaponElement weaponElement;
        private SynergySystem synergySystem;
        private WeaknessSystem weaknessSystem;

        private Rigidbody2D rb;
        private bool initialized = false;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
            }
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        private void Start()
        {
            if (lifetime > 0)
            {
                Destroy(gameObject, lifetime);
            }
        }

        public void Initialize(Vector2 dir, float spd, float dmg, float life, bool pier)
        {
            direction = dir.normalized;
            speed = spd;
            damage = dmg;
            lifetime = life;
            piercing = pier;
            initialized = true;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

            if (rb != null)
            {
                rb.linearVelocity = direction * speed;
            }

            SoundManager.PlayShoot();

            Destroy(gameObject, lifetime);
        }

        public void InitializeWithWeapon(Vector2 dir, float spd, float dmg, float life, bool pier,
            WeaponData weapon, SynergySystem synergy, WeaknessSystem weakness)
        {
            Initialize(dir, spd, dmg, life, pier);
            weaponData = weapon;
            weaponElement = weapon != null ? weapon.element : WeaponElement.Physical;
            synergySystem = synergy;
            weaknessSystem = weakness;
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
            if (other.isTrigger && other.GetComponent<Projectile>() != null)
            {
                return;
            }

            if (other.CompareTag("Player"))
            {
                return;
            }

            if (other.GetComponent<Projectile>() != null)
            {
                return;
            }

            HitDetection enemy = other.GetComponent<HitDetection>();
            EnemyAI enemyComponent = other.GetComponent<EnemyAI>();

            if (enemy != null || enemyComponent != null)
            {
                if (!hitEnemies.Contains(other.gameObject))
                {
                    hitEnemies.Add(other.gameObject);

                    float finalDamage = damage;
                    bool isCritical = false;

                    if (enemy != null)
                    {
                        float damageMultiplier = 1f;
                        EnemyAI targetAI = enemy.GetComponent<EnemyAI>();
                        if (weaknessSystem != null && targetAI != null && targetAI.enemyData != null)
                        {
                            damageMultiplier = weaknessSystem.GetWeaknessMultiplier(weaponElement, targetAI.enemyData);
                        }

                        int seed = DeterministicRandom.Combine(
                            DeterministicRandom.FromPosition(transform.position),
                            enemy.EntityId,
                            Mathf.RoundToInt(damage * 100f));

                        isCritical = CombatMath.RollCritical(CombatMath.CRITICAL_BASE_CHANCE, seed);
                        finalDamage = CombatMath.CalculateFinalDamage(
                            damage,
                            damageMultiplier,
                            enemy.DamageResistance,
                            CombatMath.CRITICAL_BASE_MULTIPLIER,
                            isCritical,
                            0f,
                            seed);

                        enemy.ApplyDamage(new DamageInfo
                        {
                            attackerId = DeterministicRandom.GetRuntimeId(this),
                            finalDamage = finalDamage,
                            isCritical = isCritical,
                            sourcePosition = transform.position,
                            knockbackDirection = direction * 5f
                        });
                    }

                    if (!piercing)
                    {
                        Destroy(gameObject);
                    }
                }
            }
        }
    }
}
