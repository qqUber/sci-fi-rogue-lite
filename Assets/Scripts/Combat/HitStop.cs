using System.Collections;
using UnityEngine;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Hit stop system that pauses Time.timeScale for specified frame counts.
    /// Per D-05: Standard durations 2 frames (regular), 4 frames (critical), 6 frames (boss kill).
    /// Per D-06: Applies to gameplay time scale, not UI/animations (use Time.unscaledDeltaTime).
    /// Per D-07: Stack limit of 6 frames even with multiple simultaneous hits.
    /// </summary>
    public class HitStop : MonoBehaviour
    {
        private const int MAX_STACK_FRAMES = 6;

        /// <summary>
        /// Singleton instance.
        /// </summary>
        public static HitStop Instance { get; private set; }

        private int activePauseFrames;
        private bool isPaused;
        private Coroutine pauseCoroutine;

        /// <summary>
        /// Maximum stack frames (for testing).
        /// </summary>
        public static int MaxStackFrames => MAX_STACK_FRAMES;

        /// <summary>
        /// Is gameplay currently paused?
        /// </summary>
        public bool IsPaused => isPaused;

        /// <summary>
        /// Active pause frame count (for testing).
        /// </summary>
        public int ActivePauseFrames => activePauseFrames;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// Pause gameplay for specified frame count.
        /// Per D-07: Multiple pauses stack up to 6 frames max.
        /// Per T-02-01-03: Clamp frame count to 0-6, reject negative values.
        /// </summary>
        /// <param name="frames">Frame count to pause (2-6)</param>
        public void PauseGameplay(int frames)
        {
            // T-02-01-03: Clamp and validate frame count
            frames = Mathf.Clamp(frames, 0, MAX_STACK_FRAMES);
            
            if (frames <= 0)
                return;

            // Stack up to max
            int previousFrames = activePauseFrames;
            activePauseFrames = Mathf.Min(activePauseFrames + frames, MAX_STACK_FRAMES);

            // Start pause coroutine if not already running
            if (!isPaused)
            {
                if (pauseCoroutine != null)
                {
                    StopCoroutine(pauseCoroutine);
                }
                pauseCoroutine = StartCoroutine(PauseCoroutine());
            }
        }

        private IEnumerator PauseCoroutine()
        {
            isPaused = true;
            Time.timeScale = 0f;

            // Per D-06: Use unscaled time for frame counting (gameplay paused, UI continues)
            float frameDuration = 1f / 60f; // Assume 60fps target
            float totalPauseTime = activePauseFrames * frameDuration;

            float elapsed = 0f;
            while (elapsed < totalPauseTime)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            // Resume
            Time.timeScale = 1f;
            isPaused = false;
            activePauseFrames = 0;
            pauseCoroutine = null;
        }

        /// <summary>
        /// Reset for testing purposes.
        /// </summary>
        public void ResetForTest()
        {
            if (pauseCoroutine != null)
            {
                StopCoroutine(pauseCoroutine);
                pauseCoroutine = null;
            }
            Time.timeScale = 1f;
            isPaused = false;
            activePauseFrames = 0;
        }

        private void OnDestroy()
        {
            if (pauseCoroutine != null)
            {
                StopCoroutine(pauseCoroutine);
            }
            Time.timeScale = 1f;
            
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
