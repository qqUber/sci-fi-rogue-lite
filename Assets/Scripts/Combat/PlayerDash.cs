using UnityEngine;
using System.Collections;
using SciFiRogueLite.Core;
using SciFiRogueLite.Audio;

namespace SciFiRogueLite.Combat
{
    public class PlayerDash : MonoBehaviour
    {
        private const float DASH_INVULNERABILITY = 0.2f;
        private const float DASH_DISTANCE = 5f;
        private const float DASH_COOLDOWN = 0.5f;

        [Header("Dash Settings")]
        public float dashSpeed = 25f;
        public float dashDuration = 0.2f;
        public float dashCooldown = DASH_COOLDOWN;

        private Rigidbody2D rb;
        private HitDetection hitDetection;
        private bool isDashing;
        private bool canDash = true;
        private Vector2 dashDirection;
        private Coroutine dashCoroutine;

        public bool IsDashing => isDashing;
        public event System.Action OnDashStart;
        public event System.Action OnDashEnd;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            hitDetection = GetComponent<HitDetection>();
        }

        public bool TryDash(Vector2 direction)
        {
            if (!canDash || isDashing) return false;

            if (dashCoroutine != null)
            {
                StopCoroutine(dashCoroutine);
            }
            dashCoroutine = StartCoroutine(DashCoroutine(direction));
            return true;
        }

    private IEnumerator DashCoroutine(Vector2 direction)
    {
        isDashing = true;
        canDash = false;
        dashDirection = direction.normalized;

        OnDashStart?.Invoke();

        // Play dash sound
        SoundManager.PlayDash();

        if (hitDetection != null)
        {
            hitDetection.StartInvincibility();
        }

        float elapsed = 0f;
        Vector2 startPosition = rb.position;

        while (elapsed < dashDuration)
        {
            elapsed += Time.deltaTime;
            rb.linearVelocity = dashDirection * dashSpeed;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        isDashing = false;

        OnDashEnd?.Invoke();

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
        dashCoroutine = null;
    }
}
}
