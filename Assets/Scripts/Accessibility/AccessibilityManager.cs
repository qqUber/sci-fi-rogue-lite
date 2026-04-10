using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SciFiRogueLite.Accessibility
{
    /// <summary>
    /// Accessibility system for game accessibility features.
    /// </summary>
    public class AccessibilityManager : MonoBehaviour
    {
        [Header("Text Settings")]
        public float textScale = 1f;
        public bool highContrastMode = false;

        [Header("Audio Settings")]
        public bool subtitlesEnabled = true;
        public float audioDescriptionVolume = 0.7f;

        [Header("Controls")]
        public bool invertYAxis = false;
        public float controllerDeadzone = 0.2f;

        public static AccessibilityManager Instance { get; private set; }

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
        /// Apply accessibility settings to the game.
        /// </summary>
        public void ApplySettings()
        {
        // Apply text scaling to all UI elements
        var scalers = FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include);
        foreach (var canvasScaler in scalers)
        {
                canvasScaler.scaleFactor = textScale;
            }

            // Apply high contrast mode if enabled
            if (highContrastMode)
            {
                Camera.main.backgroundColor = Color.black;
            }
        }
    }
}