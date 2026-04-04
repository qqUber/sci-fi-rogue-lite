using UnityEngine;

namespace SciFiRogueLite.Platform
{
    /// <summary>
    /// Steam Deck performance optimization component.
    /// </summary>
    public class SteamDeckOptimizer : MonoBehaviour
    {
        [Header("Quality Settings")]
        public int targetFrameRate = 60;
        public bool enableVSync = false;
        public float resolutionScale = 0.8f;

        private void Awake()
        {
            // Apply Steam Deck specific optimizations
            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = enableVSync ? 1 : 0;
            Screen.fullScreen = true;
            
            // Set resolution to Deck native
            Screen.SetResolution(1280, 800, FullScreenMode.FullScreenWindow);
        }

        /// <summary>
        /// Check if running on Steam Deck hardware.
        /// </summary>
        public static bool IsRunningOnSteamDeck()
        {
            return SystemInfo.deviceModel.Contains("Steam Deck");
        }
    }
}