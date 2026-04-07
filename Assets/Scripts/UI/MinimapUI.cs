using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using SciFiRogueLite.Secrets;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Minimap UI displaying level layout and hidden room indicators.
    /// Per SECR-01: Shows "?" markers for undiscovered hidden rooms, "✓" after discovery.
    /// </summary>
    public class MinimapUI : MonoBehaviour
    {
        public static MinimapUI Instance { get; private set; }

        [Header("UI References")]
        [Tooltip("Container for minimap markers")]
        public Transform markerContainer;

        [Tooltip("Prefab for room marker")]
        public GameObject roomMarkerPrefab;

        [Tooltip("Prefab for hidden room marker")]
        public GameObject hiddenRoomMarkerPrefab;

        [Header("Marker Settings")]
        [Tooltip("Size of room markers")]
        public float roomMarkerSize = 10f;

        [Tooltip("Size of hidden room markers")]
        public float hiddenRoomMarkerSize = 12f;

        [Tooltip("Color for undiscovered hidden rooms")]
        public Color undiscoveredColor = new Color(1f, 0.8f, 0f, 0.8f); // Golden yellow

        [Tooltip("Color for discovered hidden rooms")]
        public Color discoveredColor = new Color(0f, 1f, 0.5f, 0.9f); // Bright green

        [Header("Visual Hints")]
        [Tooltip("Show subtle visual hints for hidden entrances")]
        public bool showEntranceHints = true;

        [Tooltip("Hint alpha for hidden entrance indicators")]
        [Range(0f, 1f)]
        public float entranceHintAlpha = 0.3f;

        [Header("Audio")]
        [Tooltip("Sound effect when discovering hidden room")]
        public AudioClip discoverySound;

        [Tooltip("Volume for discovery sound")]
        [Range(0f, 1f)]
        public float discoverySoundVolume = 0.7f;

        private Dictionary<string, GameObject> hiddenRoomMarkers = new Dictionary<string, GameObject>();
        private Dictionary<string, bool> markerDiscoveryState = new Dictionary<string, bool>();
        private AudioSource audioSource;

        public event System.Action<string> OnHiddenRoomMarkerClicked;

        #region Initialization

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            // Setup audio source
            if (discoverySound != null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.volume = discoverySoundVolume;
            }
        }

        private void Start()
        {
            // Subscribe to SecretTracker events
            if (SecretTracker.Instance != null)
            {
                SecretTracker.Instance.OnHiddenRoomDiscovered += HandleHiddenRoomDiscovered;
            }
        }

        private void OnDestroy()
        {
            if (SecretTracker.Instance != null)
            {
                SecretTracker.Instance.OnHiddenRoomDiscovered -= HandleHiddenRoomDiscovered;
            }
        }

        #endregion

        #region Public API

        /// <summary>
        /// Initialize minimap with hidden room positions from SecretTracker.
        /// </summary>
        public void InitializeHiddenRoomMarkers()
        {
            if (SecretTracker.Instance == null)
            {
                Debug.LogWarning("[MinimapUI] SecretTracker not found");
                return;
            }

            var hiddenRooms = SecretTracker.Instance.GetHiddenRoomPositions();
            foreach (var kvp in hiddenRooms)
            {
                CreateHiddenRoomMarker(kvp.Key, kvp.Value);
            }

            Debug.Log($"[MinimapUI] Initialized {hiddenRooms.Count} hidden room markers");
        }

        /// <summary>
        /// Update hidden room marker visibility based on discovery state.
        /// </summary>
        public void UpdateHiddenRoomMarkers()
        {
            foreach (var kvp in hiddenRoomMarkers)
            {
                string secretId = kvp.Key;
                GameObject marker = kvp.Value;

                bool isDiscovered = SecretTracker.Instance != null &&
                                    SecretTracker.Instance.IsSecretDiscovered(secretId);

                UpdateMarkerVisual(marker, isDiscovered);
            }
        }

        /// <summary>
        /// Get the marker symbol for a hidden room.
        /// Returns "?" for undiscovered, "✓" for discovered.
        /// </summary>
        public string GetHiddenRoomSymbol(string secretId)
        {
            if (SecretTracker.Instance == null)
            {
                return "?";
            }

            return SecretTracker.Instance.IsSecretDiscovered(secretId) ? "✓" : "?";
        }

        /// <summary>
        /// Clear all markers (called on level transition).
        /// </summary>
        public void ClearMarkers()
        {
            foreach (var kvp in hiddenRoomMarkers)
            {
                if (kvp.Value != null)
                {
                    Destroy(kvp.Value);
                }
            }

            hiddenRoomMarkers.Clear();
            markerDiscoveryState.Clear();
        }

        /// <summary>
        /// Show visual hint for hidden entrance (crack in wall, discoloration).
        /// </summary>
        public void ShowEntranceHint(string secretId, Vector3 entrancePosition)
        {
            if (!showEntranceHints)
            {
                return;
            }

            // In a full implementation, this would create a visual effect
            // (particle system, shader effect, or overlay) at the entrance position
            // For now, we just highlight the marker

            if (hiddenRoomMarkers.TryGetValue(secretId, out var marker))
            {
                var canvasGroup = marker.GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                {
                    canvasGroup = marker.AddComponent<CanvasGroup>();
                }

                // Pulse the marker to indicate nearby entrance
                canvasGroup.alpha = Mathf.PingPong(Time.time * 2f, 0.5f) + 0.5f;
            }
        }

        #endregion

        #region Private Methods

        private void CreateHiddenRoomMarker(string secretId, Vector3 position)
        {
            if (hiddenRoomMarkerPrefab == null || markerContainer == null)
            {
                Debug.LogWarning("[MinimapUI] Missing prefab or container reference");
                return;
            }

            // Instantiate marker
            GameObject marker = Instantiate(hiddenRoomMarkerPrefab, markerContainer);
            marker.name = $"HiddenRoomMarker_{secretId}";

            // Position on minimap (convert world position to UI coordinates)
            Vector2 uiPosition = WorldToMinimapPosition(position);
            marker.GetComponent<RectTransform>().anchoredPosition = uiPosition;

            // Set initial visual state
            bool isDiscovered = SecretTracker.Instance != null &&
                                SecretTracker.Instance.IsSecretDiscovered(secretId);
            UpdateMarkerVisual(marker, isDiscovered);

            // Add to tracking
            hiddenRoomMarkers[secretId] = marker;
            markerDiscoveryState[secretId] = isDiscovered;

            // Setup click handler (if marker has button)
            var button = marker.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(() => OnHiddenRoomMarkerClicked?.Invoke(secretId));
            }
        }

        private void UpdateMarkerVisual(GameObject marker, bool isDiscovered)
        {
            // Update text symbol
            var textComponent = marker.GetComponentInChildren<Text>();
            if (textComponent != null)
            {
                textComponent.text = isDiscovered ? "✓" : "?";
                textComponent.color = isDiscovered ? discoveredColor : undiscoveredColor;
            }

            // Update background color
            var image = marker.GetComponent<Image>();
            if (image != null)
            {
                Color bgColor = isDiscovered ?
                    new Color(0.2f, 0.8f, 0.4f, 0.8f) : // Green background for discovered
                    new Color(0.8f, 0.6f, 0.2f, 0.6f);  // Yellow background for undiscovered
                image.color = bgColor;
            }

            // Update size (discovered markers slightly smaller)
            var rectTransform = marker.GetComponent<RectTransform>();
            float size = isDiscovered ? hiddenRoomMarkerSize * 0.9f : hiddenRoomMarkerSize;
            rectTransform.sizeDelta = new Vector2(size, size);
        }

        private Vector2 WorldToMinimapPosition(Vector3 worldPosition)
        {
            // Simple conversion - in production, this would account for:
            // - Minimap scale/offset
            // - Camera position
            // - Level bounds

            float minimapScale = 0.1f; // World units to minimap pixels
            float minimapCenterX = 0f;
            float minimapCenterY = 0f;

            return new Vector2(
                worldPosition.x * minimapScale + minimapCenterX,
                worldPosition.z * minimapScale + minimapCenterY
            );
        }

        private void HandleHiddenRoomDiscovered(string secretId)
        {
            // Update marker visual
            if (hiddenRoomMarkers.TryGetValue(secretId, out var marker))
            {
                UpdateMarkerVisual(marker, true);
                markerDiscoveryState[secretId] = true;
            }

            // Play discovery sound
            PlayDiscoverySound();

            Debug.Log($"[MinimapUI] Hidden room discovered: {secretId}");
        }

        private void PlayDiscoverySound()
        {
            if (discoverySound != null && audioSource != null)
            {
                audioSource.PlayOneShot(discoverySound, discoverySoundVolume);
            }
        }

        #endregion

        #region Editor Visualization

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying || SecretTracker.Instance == null)
            {
                return;
            }

            // Draw hidden room positions in scene view for debugging
            var hiddenRooms = SecretTracker.Instance.GetHiddenRoomPositions();
            foreach (var kvp in hiddenRooms)
            {
                bool isDiscovered = SecretTracker.Instance.IsSecretDiscovered(kvp.Key);
                Gizmos.color = isDiscovered ? Color.green : Color.yellow;
                Gizmos.DrawWireSphere(kvp.Value, 2f);
            }
        }
#endif

        #endregion
    }
}
