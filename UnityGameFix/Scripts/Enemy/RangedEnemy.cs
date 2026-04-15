// ============================================================================
// RangedEnemy.cs - Enemy that shoots projectiles at player
// Place in: Assets/Scripts/Enemy/RangedEnemy.cs
// ============================================================================

using UnityEngine;

namespace SciFiRogueLite.Enemy
{
    /// <summary>
    /// Enemy that maintains distance and shoots at player.
    /// Use for RangedEnemy archetype.
    /// </summary>
    public class RangedEnemy : SciFiRogueLite.Combat.EnemyBase
    {
        [Header("Ranged Settings")]
        [SerializeField] private float optimalDistance = 6f;
        [SerializeField] private float minDistance = 3f;
        [SerializeField] private float maxDistance = 10f;
        [SerializeField] private float shootCooldown = 2f;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float projectileSpeed = 8f;
        [SerializeField] private float projectileDamage = 10f;
        
        [Header("Detection")]
        [SerializeField] private float detectionRange = 12f;
        
        private float lastShootTime;
        private Vector2 aimDirection;
        
        protected override void UpdateBehavior()
        {
            if (player == null)
            {
                FindPlayer();
                return;
            }
            
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            aimDirection = (player.position - transform.position).normalized;
            
            // Too close - retreat
            if (distanceToPlayer < minDistance)
            {
                Retreat();
            }
            // Too far - approach
            else if (distanceToPlayer > maxDistance)
            {
                Approach();
            }
            // Optimal range - strafe and shoot
            else
            {
                Strafe();
                
                if (Time.time >= lastShootTime + shootCooldown)
                {
                    Shoot();
                }
            }
            
            // Always face player
            UpdateRotation();
        }
        
        private void Retreat()
        {
            if (player == null) return;
            
            Vector2 awayFromPlayer = (transform.position - player.position).normalized;
            
            if (rb != null)
            {
                rb.linearVelocity = awayFromPlayer * moveSpeed;
            }
        }
        
        private void Approach()
        {
            if (player == null) return;
            
            Vector2 towardPlayer = (player.position - transform.position).normalized;
            
            if (rb != null)
            {
                rb.linearVelocity = towardPlayer * moveSpeed;
            }
        }
        
        private void Strafe()
        {
            // Move perpendicular to player for dodging
            Vector2 perpendicular = Vector2.Perpendicular(aimDirection);
            
            // Alternate direction based on position
            float strafeDir = Mathf.Sin(Time.time * 2f) > 0 ? 1f : -1f;
            
            if (rb != null)
            {
                rb.linearVelocity = perpendicular * strafeDir * moveSpeed * 0.5f;
            }
        }
        
        private void UpdateRotation()
        {
            float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
        
        private void Shoot()
        {
            if (projectilePrefab == null) return;
            
            lastShootTime = Time.time;
            
            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
            GameObject projectileObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            
            // Configure projectile
            var projectile = projectileObj.GetComponent<SciFiRogueLite.Combat.Projectile>();
            if (projectile != null)
            {
                projectile.Initialize(aimDirection, gameObject, projectileSpeed, projectileDamage);
                projectile.HitPlayer = true; // Enemy projectiles hit player
            }
        }
        
        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();
            
            // Min/max range
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, minDistance);
            Gizmos.DrawWireSphere(transform.position, maxDistance);
            
            // Optimal distance
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, optimalDistance);
            
            // Detection
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
        }
    }
}
