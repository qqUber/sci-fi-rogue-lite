using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Base weapon class. All weapon types inherit from this.
    /// Implements cooldown system and ammo tracking (D-06).
    /// </summary>
    public abstract class Weapon : MonoBehaviour
    {
        [Header("Base Stats")]
        [Tooltip("Time between shots in seconds")]
        public float cooldown = 0.3f;

        [Tooltip("Base damage per hit")]
        public float damage = 10f;

        [Tooltip("Maximum ammo capacity (0 = infinite)")]
        public int maxAmmo = 100;

        [Tooltip("Current ammo remaining")]
        public int currentAmmo;

        [Header("Visual")]
        [Tooltip("Optional fire point offset from origin")]
        public Vector2 fireOffset = Vector2.zero;

        [Header("Data Integration")]
        [Tooltip("Weapon configuration data")]
        public WeaponData weaponData;

        protected float lastFired;
        protected Transform playerTransform;

        protected virtual void Awake()
        {
            currentAmmo = maxAmmo;
        }

        /// <summary>
        /// Initialize weapon with player reference.
        /// </summary>
        public virtual void Initialize(Transform player)
        {
            playerTransform = player;
        }

        /// <summary>
        /// Initialize weapon with WeaponData configuration.
        /// Applies mod stat modifiers.
        /// </summary>
        public virtual void Initialize(WeaponData data)
        {
            weaponData = data;
            cooldown = data.GetModifiedCooldown();
            damage = data.GetModifiedDamage();
            maxAmmo = data.GetModifiedMaxAmmo();
            currentAmmo = maxAmmo;
        }

        /// <summary>
        /// Apply a mod to a specific slot.
        /// </summary>
        public bool ApplyMod(ModData mod, int slotIndex)
        {
            if (weaponData == null || slotIndex >= weaponData.modSlots.Length)
            {
                return false;
            }

            ModSlot slot = weaponData.modSlots[slotIndex];
            if (slot.isFilled)
            {
                return false; // Slot occupied
            }

            // Type matching: Damage type is universal, others must match
            if (slot.allowedType != mod.modType && slot.allowedType != ModType.Damage)
            {
                return false; // Type mismatch
            }

            weaponData.modSlots[slotIndex].mod = mod;

            // Reapply stat modifiers
            if (weaponData != null)
            {
                cooldown = weaponData.GetModifiedCooldown();
                damage = weaponData.GetModifiedDamage();
                maxAmmo = weaponData.GetModifiedMaxAmmo();
            }

            return true;
        }

        /// <summary>
        /// Remove a mod from a specific slot.
        /// </summary>
        public ModData RemoveMod(int slotIndex)
        {
            if (weaponData == null || slotIndex >= weaponData.modSlots.Length)
            {
                return null;
            }

            ModData mod = weaponData.modSlots[slotIndex].mod;
            weaponData.modSlots[slotIndex].mod = null;

            // Reapply stat modifiers
            if (weaponData != null)
            {
                cooldown = weaponData.GetModifiedCooldown();
                damage = weaponData.GetModifiedDamage();
                maxAmmo = weaponData.GetModifiedMaxAmmo();
            }

            return mod;
        }

        /// <summary>
        /// Fire the weapon in the specified direction.
        /// Must be implemented by derived classes.
        /// </summary>
        public abstract void Fire(Transform origin, Vector2 direction);

        /// <summary>
        /// Check if weapon can fire (cooldown and ammo).
        /// </summary>
        protected bool CanFire()
        {
            bool cooldownReady = Time.time >= lastFired + cooldown;
            bool hasAmmo = maxAmmo == 0 || currentAmmo > 0;
            return cooldownReady && hasAmmo;
        }

        /// <summary>
        /// Consume ammo if limited.
        /// </summary>
        protected void ConsumeAmmo()
        {
            if (maxAmmo > 0 && currentAmmo > 0)
            {
                currentAmmo--;
            }
            lastFired = Time.time;
        }

        /// <summary>
        /// Reload the weapon (restore ammo).
        /// </summary>
        public virtual void Reload()
        {
            currentAmmo = maxAmmo;
        }
    }

    /// <summary>
    /// Melee weapon - arc sector damage in front of player.
    /// Good for close-range combat, high damage per hit.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class MeleeWeapon : Weapon
    {
        [Header("Melee Stats")]
        [Tooltip("Angle of the attack arc in degrees")]
        public float arcAngle = 60f;

        [Tooltip("Maximum range of the melee attack")]
        public float range = 2f;

        [Tooltip("Duration of the attack in seconds")]
        public float attackDuration = 0.2f;

        [Tooltip("Layer mask for hit detection")]
        public LayerMask enemyLayer;

        private Collider2D hitbox;

        protected override void Awake()
        {
            base.Awake();
            hitbox = GetComponent<Collider2D>();
            hitbox.isTrigger = true;
            hitbox.enabled = false;
        }

        public override void Fire(Transform origin, Vector2 direction)
        {
            if (!CanFire()) return;

            ConsumeAmmo();
            
            // Enable hitbox for attack duration
            StartCoroutine(PerformMeleeAttack(origin, direction));
        }

        private System.Collections.IEnumerator PerformMeleeAttack(Transform origin, Vector2 direction)
        {
            // Calculate attack direction
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            
            // Enable hitbox
            hitbox.enabled = true;

            // Apply rotation for arc visualization if possible
            transform.rotation = Quaternion.Euler(0, 0, angle);

            yield return new WaitForSeconds(attackDuration);

            hitbox.enabled = false;
        }

        /// <summary>
        /// Manual damage application for melee (called from OnTriggerEnter2D).
        /// </summary>
        public void ApplyMeleeDamage(Collider2D other)
        {
            HitDetection enemy = other.GetComponent<HitDetection>();
            if (enemy != null)
            {
                Vector2 knockbackDir = transform.up;
                enemy.TakeDamage(damage, transform.position, knockbackDir);
            }
        }
    }

    /// <summary>
    /// Ranged weapon - fires projectiles at enemies.
    /// Good for medium-range combat, reliable damage.
    /// </summary>
    public class RangedWeapon : Weapon
    {
        [Header("Ranged Stats")]
        [Tooltip("Speed of the projectile")]
        public float projectileSpeed = 20f;

        [Tooltip("Prefab to spawn as projectile")]
        public GameObject projectilePrefab;

        [Tooltip("Number of projectiles per shot (shotgun pattern)")]
        public int projectileCount = 1;

        [Tooltip("Spread angle for multiple projectiles in degrees")]
        public float spreadAngle = 0f;

        [Tooltip("Lifetime of projectile in seconds")]
        public float projectileLifetime = 5f;

        [Tooltip("Should projectiles pass through enemies?")]
        public bool piercing;

        /// <summary>
        /// Initialize with WeaponData configuration.
        /// </summary>
        public override void Initialize(WeaponData data)
        {
            base.Initialize(data);

            if (data != null)
            {
                projectileSpeed = data.projectileSpeed;
                projectileCount = data.projectileCount;
                spreadAngle = data.spreadAngle;
                projectilePrefab = data.projectilePrefab;
            }
        }

        public override void Fire(Transform origin, Vector2 direction)
        {
            if (!CanFire()) return;
            if (projectilePrefab == null) return;

            ConsumeAmmo();

            // Calculate base angle
            float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Fire multiple projectiles if configured
            for (int i = 0; i < projectileCount; i++)
            {
                float angleOffset = 0f;
                if (projectileCount > 1)
                {
                    angleOffset = Mathf.Lerp(-spreadAngle / 2f, spreadAngle / 2f, 
                        (float)i / (projectileCount - 1));
                }

                float finalAngle = baseAngle + angleOffset;
                Vector2 finalDir = new Vector2(
                    Mathf.Cos(finalAngle * Mathf.Deg2Rad),
                    Mathf.Sin(finalAngle * Mathf.Deg2Rad)
                );

                SpawnProjectile(origin.position, finalDir);
            }
        }

        private void SpawnProjectile(Vector2 position, Vector2 direction)
        {
            GameObject projectile = Instantiate(projectilePrefab, position, Quaternion.identity);
            
            Projectile projScript = projectile.GetComponent<Projectile>();
            if (projScript != null)
            {
                projScript.Initialize(direction, projectileSpeed, damage, projectileLifetime, piercing);
            }
        }
    }

    /// <summary>
    /// Explosive weapon - area-of-effect damage.
    /// Good for groups of enemies, high total damage.
    /// </summary>
    public class ExplosiveWeapon : Weapon
    {
        [Header("Explosive Stats")]
        [Tooltip("Radius of the explosion in units")]
        public float radius = 3f;

        [Tooltip("Force of knockback from explosion")]
        public float knockbackForce = 10f;

        [Tooltip("Delay before explosion in seconds")]
        public float fuseTime = 0f;

        [Tooltip("Prefab for projectile (can be null for instant explosion)")]
        public GameObject projectilePrefab;

        [Tooltip("Layer mask for explosion hit detection")]
        public LayerMask enemyLayer;

        [Header("Visual")]
        [Tooltip("Explosion effect prefab")]
        public GameObject explosionEffect;

        public override void Fire(Transform origin, Vector2 direction)
        {
            if (!CanFire()) return;

            ConsumeAmmo();

            if (projectilePrefab != null && fuseTime > 0)
            {
                // Spawn timed bomb
                SpawnProjectile(origin.position, direction);
            }
            else
            {
                // Instant explosion at target location
                Vector2 targetPos = origin.position + (Vector3)direction.normalized * radius;
                Explode(targetPos);
            }
        }

        private void SpawnProjectile(Vector2 position, Vector2 direction)
        {
            GameObject projectile = Instantiate(projectilePrefab, position, Quaternion.identity);
            
            TimedExplosive explosive = projectile.GetComponent<TimedExplosive>();
            if (explosive != null)
            {
                explosive.Initialize(radius, damage, knockbackForce, enemyLayer, explosionEffect, fuseTime);
            }
        }

        /// <summary>
        /// Trigger explosion at position.
        /// </summary>
        public void Explode(Vector2 position)
        {
            // Visual effect
            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, position, Quaternion.identity);
            }

            // Find all enemies in radius
            Collider2D[] hits = Physics2D.OverlapCircleAll(position, radius, enemyLayer);
            
            foreach (Collider2D hit in hits)
            {
                HitDetection enemy = hit.GetComponent<HitDetection>();
                if (enemy != null)
                {
                    Vector2 knockbackDir = ((Vector2)hit.transform.position - position).normalized;
                    enemy.TakeDamage(damage, position, knockbackDir * knockbackForce);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }

    /// <summary>
    /// Projectile behavior for ranged weapons.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        private Vector2 direction;
        private float speed;
        private float damage;
        private float lifetime;
        private bool piercing;
        private List<GameObject> hitEnemies = new List<GameObject>();

        public void Initialize(Vector2 dir, float spd, float dmg, float life, bool pier)
        {
            direction = dir.normalized;
            speed = spd;
            damage = dmg;
            lifetime = life;
            piercing = pier;

            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            transform.Translate(direction * speed * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (((1 << other.gameObject.layer) & LayerMask.GetMask("Enemy")) != 0)
            {
                HitDetection enemy = other.GetComponent<HitDetection>();
                if (enemy != null && !hitEnemies.Contains(other.gameObject))
                {
                    enemy.TakeDamage(damage, transform.position, direction * 5f);
                    
                    if (!piercing)
                    {
                        Destroy(gameObject);
                    }
                    else
                    {
                        hitEnemies.Add(other.gameObject);
                    }
                }
            }
            else if (other.gameObject.CompareTag("Wall"))
            {
                Destroy(gameObject);
            }
        }
    }

    /// <summary>
    /// Timed explosive projectile.
    /// </summary>
    public class TimedExplosive : MonoBehaviour
    {
        private float radius;
        private float damage;
        private float knockback;
        private LayerMask enemyLayer;
        private GameObject explosionEffect;
        private float timer;

        public void Initialize(float rad, float dmg, float knock, LayerMask layer, 
            GameObject effect, float time)
        {
            radius = rad;
            damage = dmg;
            knockback = knock;
            enemyLayer = layer;
            explosionEffect = effect;
            timer = time;

            Destroy(gameObject, time);
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                Explode();
            }
        }

        private void Explode()
        {
            // Visual effect
            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }

            // Area damage
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius, enemyLayer);
            foreach (Collider2D hit in hits)
            {
                HitDetection enemy = hit.GetComponent<HitDetection>();
                if (enemy != null)
                {
                    Vector2 knockbackDir = ((Vector2)hit.transform.position - (Vector2)transform.position).normalized;
                    enemy.TakeDamage(damage, transform.position, knockbackDir * knockback);
                }
            }

            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}