using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using Gyroscope = UnityEngine.InputSystem.Gyroscope;
#endif

namespace SciFiRogueLite.Platform
{
    /// <summary>
    /// Gyroscope-based aiming controller for Steam Deck.
    /// Per INPUT-002: Gyro aiming applies rotation to camera based on motion data.
    /// Per RESEARCH.md Pattern 3: Steam Input gyroscope integration.
    /// </summary>
    public class SteamDeckGyroAim : MonoBehaviour
    {
        [Header("Gyro Settings")]
        [Tooltip("Enable/disable gyro aiming")]
        [SerializeField] private bool gyroEnabled = true;

        [Tooltip("Gyro sensitivity multiplier (player-adjustable)")]
        [SerializeField] [Range(0.1f, 5.0f)] private float gyroSensitivity = 1.0f;

        [Tooltip("Only apply gyro when aiming down sights")]
        [SerializeField] private bool gyroOnlyWhenAiming = false;

        [Header("Input Settings")]
        [Tooltip("Input button name for aiming")]
        [SerializeField] private string aimButtonName = "Aim";

        [Header("Threat Mitigation (T-03-04-01, T-03-04-04)")]
        [Tooltip("Maximum rotation per frame to prevent extreme movement")]
        [SerializeField] private float maxRotationPerFrame = 45f;

        [Tooltip("Minimum sensitivity (clamped)")]
        [SerializeField] private float minSensitivity = 0.1f;

        [Tooltip("Maximum sensitivity (clamped)")]
        [SerializeField] private float maxSensitivity = 5.0f;

        /// <summary>
        /// Whether gyro aiming is currently enabled.
        /// </summary>
        public bool IsGyroEnabled => gyroEnabled;

        /// <summary>
        /// Current gyro sensitivity.
        /// </summary>
        public float GyroSensitivity => gyroSensitivity;

        private Camera mainCamera;
        private bool useSteamInput;
        private bool gyroAvailable;

        /// <summary>
        /// Initialize gyro aiming system.
        /// </summary>
        private void Start()
        {
            mainCamera = Camera.main;

            if (mainCamera == null)
            {
                Debug.LogWarning("[SteamDeckGyroAim] No main camera found");
            }

            // Check if Steam Input is available
            useSteamInput = CheckSteamInputAvailability();

            if (!useSteamInput)
            {
                // Fall back to Unity Input System
                gyroAvailable = CheckUnityGyroAvailability();
            }
            else
            {
                gyroAvailable = true;
            }
        }

        /// <summary>
        /// Update gyro aiming each frame.
        /// </summary>
        private void Update()
        {
            if (!gyroEnabled || !gyroAvailable || mainCamera == null)
            {
                return;
            }

            // Check if should apply gyro (ADS mode check)
            if (gyroOnlyWhenAiming && !IsAimingDownSights())
            {
                return;
            }

            // Get gyro input
            Vector3 gyroEuler;
            if (useSteamInput && SteamInputManager.Instance != null)
            {
                float rotX, rotY, rotZ;
                if (SteamInputManager.Instance.GetMotionData(out rotX, out rotY, out rotZ))
                {
                    gyroEuler = new Vector3(rotX, rotY, rotZ);
                    ApplyGyroToCamera(gyroEuler);
                }
            }
            else
            {
                // Use Unity Input System fallback
                gyroEuler = GetUnityGyroInput();
                if (gyroEuler != Vector3.zero)
                {
                    ApplyGyroToCamera(gyroEuler);
                }
            }
        }

        /// <summary>
        /// Apply gyro rotation to the main camera.
        /// Per RESEARCH.md: Convert gyro quaternion to pitch/yaw.
        /// </summary>
        /// <param name="gyroEuler">Gyroscope rotation values (pitch, yaw, roll)</param>
        public void ApplyGyroToCamera(Vector3 gyroEuler)
        {
            if (!gyroEnabled || mainCamera == null)
            {
                return;
            }

            // Clamp gyro input values (T-03-04-01: prevent extreme camera movement)
            float clampedX = Mathf.Clamp(gyroEuler.x, -maxRotationPerFrame, maxRotationPerFrame);
            float clampedY = Mathf.Clamp(gyroEuler.y, -maxRotationPerFrame, maxRotationPerFrame);

            // Convert gyro input to camera rotation
            // Per RESEARCH.md: pitchDelta = -rotQuatX * sensitivity * 50f * Time.deltaTime
            // Negative because Steam Deck gyro rotation is inverted relative to camera
            float pitchDelta = -clampedX * gyroSensitivity * 50f * Time.deltaTime;
            float yawDelta = -clampedY * gyroSensitivity * 50f * Time.deltaTime;

            // Apply rotation to camera (Space.Self for local rotation)
            mainCamera.transform.Rotate(pitchDelta, yawDelta, 0f, Space.Self);
        }

        /// <summary>
        /// Set gyro aiming enabled state.
        /// Called from settings UI.
        /// </summary>
        /// <param name="enabled">Enable/disable gyro aiming</param>
        public void SetGyroEnabled(bool enabled)
        {
            gyroEnabled = enabled;
            Debug.Log($"[SteamDeckGyroAim] Gyro enabled: {enabled}");
        }

        /// <summary>
        /// Set gyro sensitivity.
        /// Per T-03-04-04: Clamp sensitivity to reasonable range [0.1, 5.0].
        /// </summary>
        /// <param name="sensitivity">Sensitivity value</param>
        public void SetGyroSensitivity(float sensitivity)
        {
            gyroSensitivity = Mathf.Clamp(sensitivity, minSensitivity, maxSensitivity);
            Debug.Log($"[SteamDeckGyroAim] Sensitivity: {gyroSensitivity}");
        }

        /// <summary>
        /// Set whether gyro only applies when aiming.
        /// </summary>
        /// <param name="onlyWhenAiming">Enable/disable ADS-only mode</param>
        public void SetGyroOnlyWhenAiming(bool onlyWhenAiming)
        {
            gyroOnlyWhenAiming = onlyWhenAiming;
            Debug.Log($"[SteamDeckGyroAim] Gyro only when aiming: {onlyWhenAiming}");
        }

        /// <summary>
        /// Check if gyro data source is available.
        /// </summary>
        /// <returns>True if gyro input is available</returns>
        public bool IsGyroAvailable()
        {
            return gyroAvailable;
        }

        /// <summary>
        /// Check if Steam Input is available.
        /// </summary>
        private bool CheckSteamInputAvailability()
        {
            if (SteamInputManager.Instance == null)
            {
                return false;
            }

            return SteamInputManager.Instance.IsInitialized;
        }

        /// <summary>
        /// Check if Unity Input System gyro is available.
        /// Per T-03-04-02: Fallback when Steam unavailable.
        /// </summary>
        private bool CheckUnityGyroAvailability()
        {
#if ENABLE_INPUT_SYSTEM
            if (Gyroscope.current != null)
            {
                InputSystem.EnableDevice(Gyroscope.current);
                return Gyroscope.current.enabled;
            }
#endif
            return false;
        }

        /// <summary>
        /// Get gyro input from Unity Input System.
        /// Fallback when Steam Input not available.
        /// </summary>
        private Vector3 GetUnityGyroInput()
        {
#if ENABLE_INPUT_SYSTEM
            if (Gyroscope.current != null && Gyroscope.current.enabled)
            {
                // Get angular velocity (rotation rate in radians/second)
                Vector3 angularVelocity = Gyroscope.current.angularVelocity.ReadValue();
                // Convert to degrees and invert for proper camera feel
                return new Vector3(
                    -angularVelocity.x * Mathf.Rad2Deg,
                    -angularVelocity.y * Mathf.Rad2Deg,
                    -angularVelocity.z * Mathf.Rad2Deg
                );
            }
#endif
            return Vector3.zero;
        }

        /// <summary>
        /// Check if player is aiming down sights.
        /// Per RESEARCH.md: Input.GetButton("Aim") or mouse button check.
        /// </summary>
        private bool IsAimingDownSights()
        {
#if ENABLE_INPUT_SYSTEM
            // Use new Input System
            if (Mouse.current != null && Mouse.current.rightButton.isPressed)
            {
                return true;
            }
            if (Gamepad.current != null && Gamepad.current.rightShoulder.isPressed)
            {
                return true;
            }
#else
            // Legacy input fallback
            if (Input.GetButton(aimButtonName) || Input.GetMouseButton(1))
            {
                return true;
            }
#endif
            return false;
        }

        /// <summary>
        /// Cleanup on destroy.
        /// </summary>
        private void OnDestroy()
        {
#if ENABLE_INPUT_SYSTEM
            // Disable gyro device if we enabled it
            if (Gyroscope.current != null && Gyroscope.current.enabled)
            {
                InputSystem.DisableDevice(Gyroscope.current);
            }
#endif
        }
    }
}
