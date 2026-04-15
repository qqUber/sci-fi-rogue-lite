using UnityEngine;

namespace SciFiRogueLite.Simple.Enemy
{
    public class SimpleChasingEnemy : SciFiRogueLite.Simple.Combat.SimpleEnemyBase
    {
        [SerializeField] private float detectionRange = 10f;
        [SerializeField] private float attackRange = 1.5f;
        [SerializeField] private float attackCooldown = 1f;
        [SerializeField] private float attackDamage = 15f;
        [SerializeField] private float stoppingDistance = 0.8f;
        [SerializeField] private bool rotateTowardsPlayer = true;

        private float lastAttackTime;
        private bool isAttacking = false;

        protected override void UpdateBehavior()
        {
            if (player == null)
            {
                FindPlayer();
                return;
            }

            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            if (distanceToPlayer > detectionRange)
            {
                Idle();
                return;
            }

            if (distanceToPlayer <= attackRange)
            {
                if (!isAttacking && Time.time >= lastAttackTime + attackCooldown)
                {
                    Attack();
                }
            }
            else if (distanceToPlayer > stoppingDistance)
            {
                Chase();
            }
        }

        private void Idle()
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }

        private void Chase()
        {
            if (player == null) return;

            Vector2 direction = (player.position - transform.position).normalized;

            if (rb != null)
            {
                rb.linearVelocity = direction * moveSpeed;
            }

            if (rotateTowardsPlayer)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }

        private void Attack()
        {
            if (player == null) return;

            isAttacking = true;
            lastAttackTime = Time.time;

            var playerHealth = player.GetComponent<Simple.Combat.SimpleCharacterHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }

            StartCoroutine(AttackCooldown());
        }

        private System.Collections.IEnumerator AttackCooldown()
        {
            yield return new WaitForSeconds(attackCooldown);
            isAttacking = false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
