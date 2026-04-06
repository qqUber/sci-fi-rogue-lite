using UnityEngine;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Camera shake component with exponential decay and perlin noise direction.
    /// Per D-01: Regular hits use 0.1-0.2 intensity, boss attacks use 0.3-0.5.
    /// Per D-02: Regular duration 0.1-0.2s, boss duration 0.3-0.5s.
    /// Per D-04: CameraFollow extension for shake support.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        private const float MAX_INTENSITY = 0.5f;

        [Header("Shake Settings")]
        [Tooltip("Maximum shake intensity (motion sickness prevention)")]
        [Range(0f, 0.5f)]
        public float maxIntensity = 0.5f;

        [Header("Noise Settings")]
        [Tooltip("Perlin noise frequency for smooth shake")]
        public float noiseFrequency = 25f;

        [Header("Decay")]
        [Tooltip("Exponential decay rate")]
        public float decayRate = 5f;

        private float currentIntensity;
        private float remainingDuration;
        private float shakeTime;
        private bool isShaking;

        /// <summary>
        /// Current shake intensity (for testing).
        /// </summary>
        public float CurrentIntensity => currentIntensity;

        /// <summary>
        /// Is camera currently shaking?
        /// </summary>
        public bool IsShaking => isShaking && remainingDuration > 0f;

        /// <summary>
        /// Trigger camera shake with specified intensity and duration.
        /// Multiple shakes stack up to max intensity cap.
        /// Per T-02-01-01: Clamp intensity input to prevent motion sickness.
        /// </summary>
        /// <param name="intensity">Shake intensity (0.0-0.5)</param>
        /// <param name="duration">Shake duration in seconds</param>
        public void Shake(float intensity, float duration)
        {
            // T-02-01-01: Clamp intensity to valid range
            intensity = Mathf.Clamp(intensity, 0f, MAX_INTENSITY);
            
            // Stack shakes up to max intensity
            currentIntensity = Mathf.Min(currentIntensity + intensity, maxIntensity);
            remainingDuration = Mathf.Max(remainingDuration, duration);
            
            isShaking = true;
            shakeTime = 0f;
        }

        /// <summary>
        /// Stop all shake immediately.
        /// </summary>
        public void StopShake()
        {
            currentIntensity = 0f;
            remainingDuration = 0f;
            isShaking = false;
        }

        /// <summary>
        /// Get current shake offset based on perlin noise.
        /// Per D-04: Uses perlin noise for smooth, non-random direction.
        /// </summary>
        public Vector2 GetShakeOffset()
        {
            if (!IsShaking)
                return Vector2.zero;

            // Exponential decay: strong start, quick decay
            float decayFactor = Mathf.Exp(-decayRate * shakeTime);
            float effectiveIntensity = currentIntensity * decayFactor;

            // Perlin noise for smooth shake direction (not random)
            float noiseX = Mathf.PerlinNoise(shakeTime * noiseFrequency, 0f);
            float noiseY = Mathf.PerlinNoise(0f, shakeTime * noiseFrequency);

            // Remap from [0, 1] to [-1, 1]
            noiseX = (noiseX - 0.5f) * 2f;
            noiseY = (noiseY - 0.5f) * 2f;

            return new Vector2(noiseX, noiseY) * effectiveIntensity;
        }

        /// <summary>
        /// Manual update for testing purposes.
        /// </summary>
        public void ManualUpdate(float deltaTime)
        {
            if (!isShaking)
                return;

            shakeTime += deltaTime;
            remainingDuration -= deltaTime;

            if (remainingDuration <= 0f)
            {
                StopShake();
            }
        }

        private void LateUpdate()
        {
            if (isShaking)
            {
                ManualUpdate(Time.deltaTime);
            }
        }
    }
}
