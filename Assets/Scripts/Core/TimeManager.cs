using UnityEngine;
using System.Collections;

namespace SciFiRogueLite.Core
{
    /// <summary>
    /// Time management for hit stop and slow-motion effects.
    /// GDD 2.2: HIT_STOP_DURATION = 0.11s
    /// </summary>
    public class TimeManager : MonoBehaviour
    {
        public static TimeManager Instance { get; private set; }

        private const float HIT_STOP_DURATION = 0.11f;
        private float defaultTimeScale = 1f;
        private Coroutine hitStopCoroutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void AddHitStop(float duration = HIT_STOP_DURATION)
        {
            if (hitStopCoroutine != null)
            {
                StopCoroutine(hitStopCoroutine);
            }
            hitStopCoroutine = StartCoroutine(HitStopCoroutine(duration));
        }

        private IEnumerator HitStopCoroutine(float duration)
        {
            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = defaultTimeScale;
            hitStopCoroutine = null;
        }

        public void SetTimeScale(float scale)
        {
            defaultTimeScale = scale;
            if (hitStopCoroutine == null)
            {
                Time.timeScale = scale;
            }
        }
    }
}
