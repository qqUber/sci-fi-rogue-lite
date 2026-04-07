using UnityEngine;
using System;

namespace SciFiRogueLite.Platform
{
    /// <summary>
    /// Steam Input API lifecycle manager.
    /// Per INPUT-001: Steam Input integration for Steam Deck.
    /// Per RESEARCH.md: Steamworks.NET ISteamInput interface for gyro/trackpad.
    /// </summary>
    public class SteamInputManager : MonoBehaviour
    {
        public static SteamInputManager Instance { get; private set; }

        /// <summary>
        /// Whether Steam Input API was successfully initialized.
        /// </summary>
        public bool IsInitialized { get; private set; }

        /// <summary>
        /// Handle to the active controller.
        /// </summary>
        public ulong ActiveController { get; private set; }

        /// <summary>
        /// Whether Steam client was detected as running.
        /// </summary>
        public bool SteamRunning { get; private set; }

        [Header("Configuration")]
        [Tooltip("Enable Steam Input on startup")]
        [SerializeField] private bool enableOnStart = true;

        [Tooltip("Frame rate for Steam Input updates")]
        [SerializeField] private float updateFrameRate = 60f;

        private bool usingUnityFallback;

        /// <summary>
        /// Singleton pattern initialization.
        /// </summary>
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Initialize Steam Input on start.
        /// </summary>
        private void Start()
        {
            if (enableOnStart)
            {
                InitializeSteamInput();
            }
        }

        /// <summary>
        /// Initialize Steam Input API.
        /// Per RESEARCH.md: Check SteamManager.Initialized, call SteamInput.Init().
        /// </summary>
        public void InitializeSteamInput()
        {
            // Check if running on Steam Deck
            if (!SteamDeckOptimizer.IsRunningOnSteamDeck())
            {
                Debug.Log("[SteamInputManager] Not running on Steam Deck - Steam Input disabled");
                IsInitialized = false;
                SteamRunning = false;
                return;
            }

            // Try to initialize Steam Input
            // Note: Steamworks.NET would be used here in production
            // This implementation provides graceful fallback when Steamworks not available
            try
            {
                SteamRunning = CheckSteamRunning();

                if (!SteamRunning)
                {
                    Debug.LogWarning("[SteamInputManager] Steam not running - gyro unavailable. Fallback to Unity Input System.");
                    IsInitialized = false;
                    usingUnityFallback = true;
                    return;
                }

                // Initialize Steam Input API
                // In production: IsInitialized = SteamInput.Init();
                // For now, simulate success when Steam is detected
                IsInitialized = InitializeSteamInputAPI();

                if (IsInitialized)
                {
                    // Get first connected controller
                    // In production: ActiveController = SteamInput.GetController(0);
                    ActiveController = GetFirstControllerHandle();

                    if (ActiveController != 0)
                    {
                        Debug.Log($"[SteamInputManager] Steam Input initialized. Controller: {ActiveController}");

                        // Start RunFrame updates at 60fps
                        float updateInterval = 1f / updateFrameRate;
                        InvokeRepeating(nameof(RunFrame), 0f, updateInterval);
                    }
                    else
                    {
                        Debug.LogWarning("[SteamInputManager] No controller detected");
                        IsInitialized = false;
                    }
                }
                else
                {
                    Debug.LogWarning("[SteamInputManager] Steam Input initialization failed");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SteamInputManager] Initialization error: {e.Message}");
                IsInitialized = false;
                usingUnityFallback = true;
            }
        }

        /// <summary>
        /// Check if Steam client is running.
        /// In production, this would check SteamManager.Initialized from Steamworks.NET.
        /// </summary>
        private bool CheckSteamRunning()
        {
            // Check environment variable (D-10)
            string steamDeckEnv = Environment.GetEnvironmentVariable("SteamDeck");
            if (steamDeckEnv == "1")
            {
                return true;
            }

            // Check if we're in Steam environment
            // In production, this would be: SteamManager.Initialized
            // For fallback, assume Steam is running if on Steam Deck
            return SteamDeckOptimizer.IsRunningOnSteamDeck();
        }

        /// <summary>
        /// Initialize Steam Input API.
        /// In production: SteamInput.Init()
        /// </summary>
        private bool InitializeSteamInputAPI()
        {
            // Placeholder for Steamworks.NET integration
            // Returns true when Steam is detected and Deck is connected
            return SteamRunning;
        }

        /// <summary>
        /// Get first controller handle.
        /// In production: SteamInput.GetController(0)
        /// </summary>
        private ulong GetFirstControllerHandle()
        {
            // Placeholder - in production would return actual controller handle
            // Return non-zero to indicate success
            return SteamRunning ? 1 : 0;
        }

        /// <summary>
        /// Called 60 times per second for Steam Input updates.
        /// Per RESEARCH.md: SteamInput.RunFrame() should be called every frame.
        /// </summary>
        private void RunFrame()
        {
            if (!IsInitialized) return;

            // In production: SteamInput.RunFrame();
            // Placeholder for Steam Input frame updates
        }

        /// <summary>
        /// Get motion data from Steam Deck gyroscope.
        /// Per INPUT-002: Gyro aiming uses motion data.
        /// In production: SteamInput.GetMotionData(handle, out motionData)
        /// </summary>
        /// <param name="rotQuatX">Rotation around X axis (pitch)</param>
        /// <param name="rotQuatY">Rotation around Y axis (yaw)</param>
        /// <param name="rotQuatZ">Rotation around Z axis (roll)</param>
        /// <returns>True if motion data was retrieved</returns>
        public bool GetMotionData(out float rotQuatX, out float rotQuatY, out float rotQuatZ)
        {
            rotQuatX = 0f;
            rotQuatY = 0f;
            rotQuatZ = 0f;

            if (!IsInitialized || ActiveController == 0)
            {
                return false;
            }

            // Placeholder for Steamworks.NET GetMotionData
            // In production:
            // InputMotionData_t motionData;
            // if (SteamInput.GetMotionData(ActiveController, out motionData))
            // {
            //     rotQuatX = motionData.rotQuatX;
            //     rotQuatY = motionData.rotQuatY;
            //     rotQuatZ = motionData.rotQuatZ;
            //     return true;
            // }

            return false;
        }

        /// <summary>
        /// Check if using Unity Input System fallback.
        /// </summary>
        public bool IsUsingFallback()
        {
            return usingUnityFallback;
        }

        /// <summary>
        /// Cleanup on destroy.
        /// Per RESEARCH.md: SteamInput.Shutdown() on cleanup.
        /// </summary>
        private void OnDestroy()
        {
            if (IsInitialized)
            {
                CancelInvoke(nameof(RunFrame));

                // In production: SteamInput.Shutdown();
                Debug.Log("[SteamInputManager] Shutdown complete");
                IsInitialized = false;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
