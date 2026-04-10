using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class FontScaler : MonoBehaviour
{
    private static FontScaler _instance;
    public static FontScaler Instance => _instance;

    [Header("Reference Settings")]
    [Tooltip("Reference resolution for font design")]
    public Vector2Int referenceResolution = new Vector2Int(1920, 1080);
    
    [Tooltip("Minimum font size in points for readability on handheld screens")]
    public int minFontSize = 14;
    
    [Tooltip("Whether to automatically scale fonts on Awake")]
    public bool autoScaleOnAwake = true;

    private float _scaleFactor;
    private readonly List<Text> _scaledTexts = new List<Text>();
    private readonly List<TMP_Text> _scaledTmpTexts = new List<TMP_Text>();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        if (autoScaleOnAwake)
        {
            Initialize();
            ScaleAllFonts();
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void Initialize()
    {
        UpdateScaleFactor();
    }

    private void Update()
    {
        // Update scale factor if screen resolution changed
        float newScaleFactor = CalculateScaleFactor();
        if (Mathf.Abs(newScaleFactor - _scaleFactor) > 0.01f)
        {
            _scaleFactor = newScaleFactor;
            ScaleAllFonts();
        }
    }

    private float CalculateScaleFactor()
    {
        float scaleX = (float)Screen.width / referenceResolution.x;
        float scaleY = (float)Screen.height / referenceResolution.y;
        return Mathf.Min(scaleX, scaleY); // Uniform scaling to maintain aspect ratio
    }

    private void UpdateScaleFactor()
    {
        _scaleFactor = CalculateScaleFactor();
    }

    /// <summary>
    /// Scales a font size based on current screen resolution
    /// </summary>
    /// <param name="originalSize">Original font size in points</param>
    /// <returns>Scaled font size</returns>
    public int ScaleFontSize(int originalSize)
    {
        return Mathf.Max(minFontSize, Mathf.RoundToInt(originalSize * _scaleFactor));
    }

    /// <summary>
    /// Gets the readable font size for a given original size
    /// </summary>
    /// <param name="originalSize">Original font size in points</param>
    /// <returns>Readable font size (at least minFontSize)</returns>
    public int GetReadableFontSize(int originalSize)
    {
        return ScaleFontSize(originalSize);
    }

    /// <summary>
    /// Applies minimum font size to a UI text element
    /// </>
    /// <param name="text">UI Text component to scale</param>
    public void ApplyMinimumFontSize(Text text)
    {
        if (text == null) return;
        
        int scaledSize = ScaleFontSize(text.fontSize);
        text.fontSize = scaledSize;
        
        if (!_scaledTexts.Contains(text))
        {
            _scaledTexts.Add(text);
        }
    }

    /// <summary>
    /// Applies minimum font size to a TextMeshPro text element
    /// </summary>
    /// <param name="text">TMP_Text component to scale</param>
    public void ApplyMinimumFontSize(TMP_Text text)
    {
        if (text == null) return;

        int scaledSize = ScaleFontSize((int)text.fontSize);
        text.fontSize = scaledSize;

        if (!_scaledTmpTexts.Contains(text))
        {
            _scaledTmpTexts.Add(text);
        }
    }

    /// <summary>
    /// Automatically scales all fonts in the scene
    /// </summary>
    public void ScaleAllFonts()
    {
        // Scale regular UI Text components
        var textComponents = FindObjectsByType<Text>(FindObjectsInactive.Include);
        foreach (var text in textComponents)
        {
            ApplyMinimumFontSize(text);
        }
        
        // Scale TextMeshPro components
        var tmpTextComponents = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include);
        foreach (var text in tmpTextComponents)
        {
            ApplyMinimumFontSize(text);
        }
    }

    /// <summary>
    /// Gets the current scale factor
    /// </summary>
    /// <returns>Current scale factor for fonts</returns>
    public float GetScaleFactor()
    {
        return _scaleFactor;
    }

    /// <summary>
    /// Checks if the current screen resolution matches Steam Deck specifications
    /// </summary>
    /// <returns>True if running on Steam Deck resolution</returns>
    public bool IsSteamDeckResolution()
    {
        return Screen.width == 1280 && Screen.height == 800;
    }
}