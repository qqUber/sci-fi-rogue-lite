using UnityEngine;
using UnityEngine.UI;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Automatic UI scaling system optimized for Steam Deck handheld resolution
    /// Handles safe areas, DPI scaling, and resolution detection
    /// </summary>
    public class UIDescaler : MonoBehaviour
    {
        public static UIDescaler Instance { get; private set; }

        [Header("Steam Deck Settings")]
        [SerializeField] private Vector2 steamDeckResolution = new Vector2(1280f, 800f);
        [SerializeField] private float steamDeckScaleFactor = 0.85f;
        [SerializeField] private float safeAreaPadding = 20f;

        [Header("General Settings")]
        [SerializeField] private CanvasScaler canvasScaler;
        [SerializeField] private bool applySafeAreaInsets = true;

        // Calculated values
    public float CurrentScaleFactor { get; private set; }
    public Rect SafeArea { get; private set; }
    public static bool IsRunningOnSteamDeck { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            DetectPlatform();
            CalculateSafeArea();
        }

        private void Start()
        {
            if (canvasScaler == null)
            {
                canvasScaler = GetComponent<CanvasScaler>();
            }

            ApplyScaleFactor();
        }

        private void DetectPlatform()
        {
            // Steam Deck detection
            IsRunningOnSteamDeck = 
                Screen.width == Mathf.RoundToInt(steamDeckResolution.x) && 
                Screen.height == Mathf.RoundToInt(steamDeckResolution.y);

            // Also check for Steam Deck runtime environment
            if (System.Environment.GetEnvironmentVariable("SteamDeck") == "1")
            {
                IsRunningOnSteamDeck = true;
            }
        }

    private void CalculateSafeArea()
    {
        Rect area = Screen.safeArea;

        if (IsRunningOnSteamDeck)
        {
            // Apply additional padding for Steam Deck rounded corners and bezels
            area.x += safeAreaPadding;
            area.y += safeAreaPadding;
            area.width -= safeAreaPadding * 2f;
            area.height -= safeAreaPadding * 2f;
        }

        SafeArea = area;
    }

        private void ApplyScaleFactor()
        {
            if (canvasScaler == null) return;

            if (IsRunningOnSteamDeck)
            {
                CurrentScaleFactor = steamDeckScaleFactor;
            }
            else
            {
                // Calculate dynamic scale based on screen resolution
                float widthRatio = Screen.width / canvasScaler.referenceResolution.x;
                float heightRatio = Screen.height / canvasScaler.referenceResolution.y;
                CurrentScaleFactor = Mathf.Min(widthRatio, heightRatio);
            }

            canvasScaler.scaleFactor = CurrentScaleFactor;
        }

        /// <summary>
        /// Scales a single UI element using the current scale factor
        /// </summary>
        public void ScaleUIElement(RectTransform element)
        {
            element.localScale = Vector3.one * CurrentScaleFactor;
        }

        /// <summary>
        /// Gets the current calculated scale factor
        /// </summary>
        public float GetScaleFactor() => CurrentScaleFactor;

        /// <summary>
        /// Applies safe area insets to a RectTransform
        /// </summary>
        public void ApplySafeAreaInsets(RectTransform rectTransform)
        {
            if (!applySafeAreaInsets) return;

            Vector2 anchorMin = SafeArea.position;
            Vector2 anchorMax = SafeArea.position + SafeArea.size;

            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;

            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
        }

        private void OnRectTransformDimensionsChange()
        {
            if (Instance == this)
            {
                DetectPlatform();
                CalculateSafeArea();
                ApplyScaleFactor();
            }
        }
    }
}
