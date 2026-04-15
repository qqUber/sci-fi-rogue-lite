// ============================================================================
// ChasingEnemy.cs - Simple chasing enemy AI (FastWeak, SlowStrong types)
// Place in: Assets/Scripts/Enemy/ChasingEnemy.cs
// ============================================================================

using UnityEngine;

namespace SciFiRogueLite.Enemy
{
    /// <summary>
    /// Enemy that chases and attacks the player.
    /// Use for melee-type enemies (FastWeak, SlowStrong).
    /// </summary>
    public class ChasingEnemy : SciFiRogueLite.Combat.EnemyBase
    {
        [Header("Chasing Settings")]
        [SerializeField] private float detectionRange = 10f;
        [SerializeField] private float attackRange = 1.5f;
        [SerializeField] private float attackCooldown = 1f;
        [SerializeField] private float attackDamage = 15f;
        
        [Header("Movement")]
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
            
            // Outside detection range - idle
            if (distanceToPlayer > detectionRange)
            {
                Idle();
                return;
            }
            
            // In attack range - attack
            if (distanceToPlayer <= attackRange)
            {
                if (!isAttacking && Time.time >= lastAttackTime + attackCooldown)
                {
                    Attack();
                }
            }
            // In detection range but not attack range - chase
            else if (distanceToPlayer > stoppingDistance)
            {
                Chase();
            }
        }
        
        private void Idle()
        {
            // Optional: patrol, wander, or just stand still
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
            
            // Rotate to face player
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
            
            // Deal damage to player
            var playerHealth = player.GetComponent<SciFiRogueLite.Combat.CharacterHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }
            
            // Attack animation/feedback would go here
            StartCoroutine(AttackCooldown());
        }
        
        private System.Collections.IEnumerator AttackCooldown()
        {
            yield return new WaitForSeconds(attackCooldown);
            isAttacking = false;
        }
        
        // Visualize ranges in editor
        protected virtual void OnDrawGizmosSelected()
        {
            // Detection range
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            
            // Attack range
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
