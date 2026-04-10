using UnityEngine;
using UnityEngine.UI;

public class UIDescaler : MonoBehaviour
{
    private static UIDescaler _instance;
    public static UIDescaler Instance => _instance;

    [Header("Reference Settings")]
    [Tooltip("Reference resolution for UI design (typically the design resolution)")]
    public Vector2Int referenceResolution = new Vector2Int(1920, 1080);
    
    [Tooltip("Whether to match width or height when scaling")]
    public CanvasScaler.ScaleMode scaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
    
    [Tooltip("Reference pixels per unit for sprite scaling")]
    public float referencePixelsPerUnit = 100f;

    private CanvasScaler _canvasScaler;
    private float _scaleFactor;
    private Rect _safeArea;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        Initialize();
    }

    private void Initialize()
    {
        // Find or create CanvasScaler
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas != null)
        {
            _canvasScaler = canvas.GetComponent<CanvasScaler>();
            if (_canvasScaler == null)
            {
                _canvasScaler = canvas.gameObject.AddComponent<CanvasScaler>();
            }
        }
        else
        {
            // Create a canvas if none exists
            GameObject canvasObj = new GameObject("UI Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvasScaler = canvasObj.AddComponent<CanvasScaler>();
        }

        if (_canvasScaler != null)
        {
            _canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            _canvasScaler.referenceResolution = referenceResolution;
            _canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            _canvasScaler.matchWidthOrHeight = 0.5f; // Balance between width and height matching
        }

        UpdateSafeArea();
    }

    private void Update()
    {
        // Update safe area if screen orientation changed
        if (Screen.width != _safeArea.width || Screen.height != _safeArea.height)
        {
            UpdateSafeArea();
        }
    }

    private void UpdateSafeArea()
    {
        _safeArea = Screen.safeArea;
    }

    /// <summary>
    /// Scales a UI element based on current screen resolution and reference resolution
    /// </summary>
    /// <param name="element">UI element to scale</param>
    public void ScaleUIElement(RectTransform element)
    {
        if (_canvasScaler == null || element == null) return;

        float scaleX = (float)Screen.width / referenceResolution.x;
        float scaleY = (float)Screen.height / referenceResolution.y;
        _scaleFactor = Mathf.Min(scaleX, scaleY); // Use uniform scaling to maintain aspect ratio

        // Apply scale
        element.localScale = Vector3.one * _scaleFactor;

        // Apply safe area insets if needed
        ApplySafeAreaInsets(element);
    }

    /// <summary>
    /// Gets the current scale factor based on screen resolution
    /// </summary>
    /// <returns>Scale factor for UI elements</returns>
    public float GetScaleFactor()
    {
        if (_canvasScaler == null) return 1f;
        
        float scaleX = (float)Screen.width / referenceResolution.x;
        float scaleY = (float)Screen.height / referenceResolution.y;
        return Mathf.Min(scaleX, scaleY);
    }

    /// <summary>
    /// Applies safe area insets to avoid notches and rounded corners
    /// </summary>
    /// <param name="element">UI element to adjust</param>
    public void ApplySafeAreaInsets(RectTransform element)
    {
        if (element == null) return;

        // Convert safe area from pixel space to anchor space
        Vector2 anchorMin = _safeArea.position;
        Vector2 anchorMax = _safeArea.position + _safeArea.size;
        
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;
        
        element.anchorMin = anchorMin;
        element.anchorMax = anchorMax;
        element.anchoredPosition = Vector2.zero;
        element.sizeDelta = Vector2.zero;
    }

    /// <summary>
    /// Gets the current safe area as a rectangle
    /// </summary>
    /// <returns>Safe area rectangle</returns>
    public Rect GetSafeArea()
    {
        return _safeArea;
    }

    /// <summary>
    /// Checks if the current screen resolution matches Steam Deck specifications
    /// </summary>
    /// <returns>True if running on Steam Deck resolution</returns>
    public bool IsSteamDeckResolution()
    {
        return Screen.width == 1280 && Screen.height == 800;
    }

    /// <summary>
    /// Automatically scales all UI elements under a canvas
    /// </summary>
    /// <param name="canvas">Canvas containing UI elements to scale</param>
    public void ScaleAllUI(Canvas canvas)
    {
        if (canvas == null) return;
        
        RectTransform[] elements = canvas.GetComponentsInChildren<RectTransform>(true);
        foreach (RectTransform element in elements)
        {
            // Skip the canvas itself and elements that have explicit scaling disabled
            if (element == canvas.transform as RectTransform) continue;
            
            var noScale = element.GetComponent<UIDisableScaling>();
            if (noScale != null && noScale.disableScaling) continue;
            
            ScaleUIElement(element);
        }
    }
}

/// <summary>
/// Component to disable automatic scaling on specific UI elements
/// </summary>
public class UIDisableScaling : MonoBehaviour
{
    [Tooltip("Disable automatic UI scaling for this element")]
    public bool disableScaling = false;
}
