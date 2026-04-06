using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using SciFiRogueLite.UI;

namespace SciFiRogueLite.Platform
{
    /// <summary>
    /// Haptic intensity levels for combat feedback.
    /// Per D-22: Light for hits, Medium for criticals, Heavy for boss attacks.
    /// </summary>
    public enum HapticIntensity
    {
        Light,   // Regular hits
        Medium,  // Critical hits
        Heavy    // Boss kills
    }

    /// <summary>
    /// Steam Deck haptic feedback integration.
    /// Per UI-003: Steam Deck rumble support.
    /// Per D-22: Combat-only haptics (Light/Medium/Heavy).
    /// Per D-23: Use Steam Input API for Steam Deck, fallback to standard gamepad rumble.
    /// </summary>
    public class SteamDeckHaptics : MonoBehaviour
    {
        public static SteamDeckHaptics Instance { get; private set; }

        [Header("Haptic Settings")]
        [Tooltip("Enable/disable haptic feedback")]
        [SerializeField] private bool hapticsEnabled = true;

        [Header("Intensity Settings")]
        [Tooltip("Haptic strength for Light intensity")]
        [SerializeField] private float lightStrength = 0.1f;

        [Tooltip("Haptic strength for Medium intensity")]
        [SerializeField] private float mediumStrength = 0.3f;

        [Tooltip("Haptic strength for Heavy intensity")]
        [SerializeField] private float heavyStrength = 0.6f;

        [Header("Duration Settings")]
        [Tooltip("Duration for Light haptics (seconds)")]
        [SerializeField] private float lightDuration = 0.05f;

        [Tooltip("Duration for Medium haptics (seconds)")]
        [SerializeField] private float mediumDuration = 0.1f;

        [Tooltip("Duration for Heavy haptics (seconds)")]
        [SerializeField] private float heavyDuration = 0.15f;

        private bool isRunningOnSteamDeck;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Detect Steam Deck
            DetectSteamDeck();
        }

        private void DetectSteamDeck()
        {
            // Use UIDescaler for Steam Deck detection
            if (UIDescaler.Instance != null)
            {
                isRunningOnSteamDeck = UIDescaler.Instance.IsRunningOnSteamDeck;
            }
            else
            {
                // Fallback detection
                isRunningOnSteamDeck = Screen.width == 1280 && Screen.height == 800;
            }
        }

        /// <summary>
        /// Trigger haptic feedback with specified intensity.
        /// Per D-22: Light for hits, Medium for criticals, Heavy for boss attacks.
        /// Per D-23: Steam Deck specific or standard gamepad rumble.
        /// </summary>
        /// <param name="intensity">Haptic intensity level</param>
        public void TriggerHaptic(HapticIntensity intensity)
        {
            if (!hapticsEnabled)
            {
                return;
            }

            // Get strength and duration based on intensity
            float strength = GetStrength(intensity);
            float duration = GetDuration(intensity);

            // Trigger haptics based on platform
            if (isRunningOnSteamDeck)
            {
                TriggerSteamDeckHaptic(strength, duration);
            }
            else
            {
                TriggerStandardGamepadRumble(strength, duration);
            }
        }

        /// <summary>
        /// Stop all haptic feedback immediately.
        /// </summary>
        public void StopHaptics()
        {
#if ENABLE_INPUT_SYSTEM
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
#endif
        }

        /// <summary>
        /// Set haptic feedback enabled state (called from settings UI).
        /// </summary>
        /// <param name="enabled">Enable/disable haptics</param>
        public void SetHapticsEnabled(bool enabled)
        {
            hapticsEnabled = enabled;
        }

        /// <summary>
        /// Get current haptic feedback enabled state.
        /// </summary>
        /// <returns>True if haptics are enabled</returns>
        public bool IsHapticsEnabled()
        {
            return hapticsEnabled;
        }

        /// <summary>
        /// Get strength value for intensity level.
        /// </summary>
        private float GetStrength(HapticIntensity intensity)
        {
            switch (intensity)
            {
                case HapticIntensity.Light:
                    return lightStrength;
                case HapticIntensity.Medium:
                    return mediumStrength;
                case HapticIntensity.Heavy:
                    return heavyStrength;
                default:
                    return lightStrength;
            }
        }

        /// <summary>
        /// Get duration value for intensity level.
        /// </summary>
        private float GetDuration(HapticIntensity intensity)
        {
            switch (intensity)
            {
                case HapticIntensity.Light:
                    return lightDuration;
                case HapticIntensity.Medium:
                    return mediumDuration;
                case HapticIntensity.Heavy:
                    return heavyDuration;
                default:
                    return lightDuration;
            }
        }

        /// <summary>
        /// Trigger Steam Deck specific haptic feedback.
        /// Per D-23: Use Steam Input API for haptic control.
        /// Note: Unity Input System handles Steam Deck haptics via standard gamepad API.
        /// </summary>
        private void TriggerSteamDeckHaptic(float strength, float duration)
        {
#if ENABLE_INPUT_SYSTEM
            if (Gamepad.current != null)
            {
                // Steam Deck haptics use the same API as standard gamepads
                // Left motor: low frequency, Right motor: high frequency
                Gamepad.current.SetMotorSpeeds(strength, strength);

                // Schedule stop after duration
                StartCoroutine(StopHapticsAfterDuration(duration));
            }
#endif
        }

        /// <summary>
        /// Trigger standard gamepad rumble.
        /// Fallback for non-Steam Deck controllers.
        /// </summary>
        private void TriggerStandardGamepadRumble(float strength, float duration)
        {
#if ENABLE_INPUT_SYSTEM
            if (Gamepad.current != null)
            {
                // Standard gamepad rumble
                Gamepad.current.SetMotorSpeeds(strength, strength);

                // Schedule stop after duration
                StartCoroutine(StopHapticsAfterDuration(duration));
            }
#endif
        }

        /// <summary>
        /// Coroutine to stop haptics after specified duration.
        /// </summary>
        private System.Collections.IEnumerator StopHapticsAfterDuration(float duration)
        {
            yield return new WaitForSecondsRealtime(duration);
            StopHaptics();
        }

        /// <summary>
        /// Cleanup on destroy.
        /// </summary>
        private void OnDestroy()
        {
            StopHaptics();
        }
    }
}
