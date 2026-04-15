using UnityEngine;

namespace SciFiRogueLite.Simple.Enemy
{
    public class SimpleRangedEnemy : Simple.Combat.SimpleEnemyBase
    {
        [SerializeField] private float optimalDistance = 6f;
        [SerializeField] private float minDistance = 3f;
        [SerializeField] private float maxDistance = 10f;
        [SerializeField] private float shootCooldown = 2f;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float projectileSpeed = 8f;
        [SerializeField] private float projectileDamage = 10f;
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

            if (distanceToPlayer < minDistance)
            {
                Retreat();
            }
            else if (distanceToPlayer > maxDistance)
            {
                Approach();
            }
            else
            {
                Strafe();

                if (Time.time >= lastShootTime + shootCooldown)
                {
                    Shoot();
                }
            }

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
            Vector2 perpendicular = Vector2.Perpendicular(aimDirection);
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

            var projectile = projectileObj.GetComponent<Simple.Combat.SimpleProjectile>();
            if (projectile != null)
            {
                projectile.Initialize(aimDirection, gameObject, projectileSpeed, projectileDamage);
                projectile.HitPlayer = true;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, minDistance);
            Gizmos.DrawWireSphere(transform.position, maxDistance);

            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, optimalDistance);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
        }
    }
}
