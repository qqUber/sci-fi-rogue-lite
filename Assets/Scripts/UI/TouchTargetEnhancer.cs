using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TouchTargetEnhancer : MonoBehaviour
{
    private static TouchTargetEnhancer _instance;
    public static TouchTargetEnhancer Instance => _instance;

    [Header("Touch Settings")]
    [Tooltip("Minimum touch target size in pixels (approximately 8mm at typical viewing distance)")]
    public int minTouchSize = 60;
    
    [Tooltip("Whether to automatically enhance touch targets on Awake")]
    public bool autoEnhanceOnAwake = true;
    
    [Tooltip("Layers that should be considered for touch enhancement")]
    public LayerMask touchLayers = ~0; // All layers by default

    private Camera _uiCamera;
    private readonly List<IRaycastExtension> _enhancedElements = new List<IRaycastExtension>();
    private bool _isInitialized;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        if (autoEnhanceOnAwake)
        {
            Initialize();
            EnhanceAllTouchTargets();
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
        
        // Clean up enhanced elements
        foreach (var element in _enhancedElements)
        {
            element.RemoveExtension();
        }
        _enhancedElements.Clear();
    }

    private void Initialize()
    {
        // Find camera that renders UI
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas != null)
        {
            _uiCamera = canvas.worldCamera;
            if (_uiCamera == null && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                _uiCamera = null; // Use null for overlay canvas
            }
        }
        
        _isInitialized = true;
    }

    private void Update()
    {
        // Re-enhance if screen resolution changed significantly
        // This could be expanded to check for DPI changes as well
    }

    /// <summary>
    /// Enhances the touch target of a UI element to meet minimum size requirements
    /// </summary>
    /// <param name="element">UI element to enhance</param>
    public void EnhanceTouchTarget(RectTransform element)
    {
        if (!_isInitialized) Initialize();
        if (element == null) return;

        // Check if element already has an extension
        var existingExt = element.GetComponent<TouchTargetExtension>();
        if (existingExt != null)
        {
            existingExt.SetMinimumSize(minTouchSize);
            return;
        }

        // Add touch target extension
        var extension = element.gameObject.AddComponent<TouchTargetExtension>();
        extension.Initialize(this, minTouchSize, _uiCamera);
        _enhancedElements.Add(extension);
    }

    /// <summary>
    /// Gets the minimum touch target size in pixels
    /// </summary>
    /// <returns>Minimum touch target size</returns>
    public int GetMinimumTouchSize()
    {
        return minTouchSize;
    }

    /// <summary>
    /// Applies touch padding to a UI element's rect transform
    /// </summary>
    /// <param name="element">UI element to modify</param>
    /// <param name="padding">Padding to apply</param>
    public void ApplyTouchPadding(RectTransform element, Vector4 padding)
    {
        if (element == null) return;
        
        // Store original offset if not already stored
        var ext = element.GetComponent<TouchTargetExtension>();
        if (ext != null)
        {
            ext.SetTouchPadding(padding);
        }
    }

    /// <summary>
    /// Automatically enhances all touch targets in the scene
    /// </summary>
    public void EnhanceAllTouchTargets()
    {
        if (!_isInitialized) Initialize();
        
        // Find all selectable UI elements (buttons, toggles, etc.)
        var selectables = FindObjectsByType<Selectable>(FindObjectsInactive.Include);
        foreach (var selectable in selectables)
        {
            if (selectable.IsActive() && selectable.IsInteractable())
            {
                var rectTransform = selectable.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    EnhanceTouchTarget(rectTransform);
                }
            }
        }
        
        // Also enhance any UI elements that might receive touch input
        var uiElements = FindObjectsByType<RectTransform>(FindObjectsInactive.Include);
        foreach (var element in uiElements)
        {
            // Skip if it's already enhanced or not a leaf UI element
            if (element.GetComponent<TouchTargetExtension>() != null) continue;
            
            // Check if it has components that could receive input
            var hasInputComponent = element.GetComponent<Button>() != null ||
                                  element.GetComponent<Toggle>() != null ||
                                  element.GetComponent<Slider>() != null ||
                                  element.GetComponent<Scrollbar>() != null ||
                                  element.GetComponent<Dropdown>() != null ||
                                  element.GetComponent<InputField>() != null;
                                  
            if (hasInputComponent)
            {
                EnhanceTouchTarget(element);
            }
        }
    }

    /// <summary>
    /// Interface for raycast extension components
    /// </summary>
    private interface IRaycastExtension
    {
        void RemoveExtension();
    }

    /// <summary>
    /// Component that extends the raycast target area of a UI element
    /// </summary>
    private class TouchTargetExtension : MonoBehaviour, IRaycastExtension
    {
        private TouchTargetEnhancer _enhancer;
        private int _minSize;
        private Camera _uiCamera;
        private RectTransform _rectTransform;
        private Vector4 _originalOffset;
        private bool _isInitialized;

        public void Initialize(TouchTargetEnhancer enhancer, int minSize, Camera uiCamera)
        {
            _enhancer = enhancer;
            _minSize = minSize;
            _uiCamera = uiCamera;
            _rectTransform = GetComponent<RectTransform>();
            _isInitialized = true;
            
            // Store original offset
            _originalOffset = new Vector4(
                _rectTransform.offsetMin.x,
                _rectTransform.offsetMin.y,
                _rectTransform.offsetMax.x,
                _rectTransform.offsetMax.y
            );
            
            UpdateExtension();
        }

        public void SetMinimumSize(int minSize)
        {
            _minSize = minSize;
            UpdateExtension();
        }

        public void SetTouchPadding(Vector4 padding)
        {
            // Apply padding to the original offset
            Vector4 newOffset = new Vector4(
                _originalOffset.x - padding.x,
                _originalOffset.y - padding.y,
                _originalOffset.z + padding.z,
                _originalOffset.w + padding.w
            );
            
            _rectTransform.offsetMin = new Vector2(newOffset.x, newOffset.y);
            _rectTransform.offsetMax = new Vector2(newOffset.z, newOffset.w);
        }

        public void RemoveExtension()
        {
            if (_rectTransform != null)
            {
                // Restore original offset
                _rectTransform.offsetMin = new Vector2(_originalOffset.x, _originalOffset.y);
                _rectTransform.offsetMax = new Vector2(_originalOffset.z, _originalOffset.w);
            }
            
            Destroy(this);
        }

        private void Update()
        {
            if (!_isInitialized) return;
            UpdateExtension();
        }

        private void UpdateExtension()
        {
            if (_rectTransform == null) return;
            
            // Calculate current size
            Vector2 size = _rectTransform.rect.size;
            
            // Check if enhancement is needed
            bool needsHorizontal = size.x < _minSize;
            bool needsVertical = size.y < _minSize;
            
            if (!needsHorizontal && !needsVertical) return;
            
            // Calculate required padding
            float padX = needsHorizontal ? (_minSize - size.x) / 2f : 0f;
            float padY = needsVertical ? (_minSize - size.y) / 2f : 0f;
            
            // Apply padding
            Vector4 newOffset = new Vector4(
                _originalOffset.x - padX,
                _originalOffset.y - padY,
                _originalOffset.z + padX,
                _originalOffset.w + padY
            );
            
            _rectTransform.offsetMin = new Vector2(newOffset.x, newOffset.y);
            _rectTransform.offsetMax = new Vector2(newOffset.z, newOffset.w);
        }
    }
}
