using UnityEngine;
using TMPro;

/// <summary>
/// Individual floating damage number that appears at hit location and floats upward.
/// Per GFX-004: Color-coded (white normal, yellow crit, red weakness), scales with damage value.
/// </summary>
[RequireComponent(typeof(TMP_Text), typeof(CanvasGroup))]
public class DamageNumber : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float lifetime = 1f;
    [SerializeField] private float fadeStart = 0.7f; // Start fading at 70% of lifetime
    
    [Header("Size Scaling")]
    [SerializeField] private int minFontSize = 24;
    [SerializeField] private int maxFontSize = 48;
    [SerializeField] private int minDamage = 10;
    [SerializeField] private int maxDamage = 50;
    
    [Header("Horizontal Variance")]
    [SerializeField] private float horizontalVariance = 0.2f;
    
    private TMP_Text textComponent;
    private CanvasGroup canvasGroup;
    private float currentLifetime;
    private Vector3 startPosition;
    private float horizontalOffset;
    
    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
        canvasGroup = GetComponent<CanvasGroup>();
        
        if (textComponent == null)
        {
            Debug.LogError("DamageNumber: TMP_Text component not found!");
        }
        
        if (canvasGroup == null)
        {
            Debug.LogError("DamageNumber: CanvasGroup component not found!");
        }
    }
    
    /// <summary>
    /// Initialize the damage number with damage value and world position.
    /// Per D-11: Applies horizontal variance for readability.
    /// </summary>
    /// <param name="damage">Damage value to display</param>
    /// <param name="worldPosition">World position where damage occurred</param>
    public void Initialize(int damage, Vector3 worldPosition)
    {
        if (textComponent == null)
        {
            Debug.LogError("DamageNumber: Cannot initialize - TMP_Text is null");
            return;
        }
        
        // Set damage text
        textComponent.text = damage.ToString();
        
        // Convert world position to screen position
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(worldPosition);
        startPosition = screenPosition;
        
        // Apply horizontal variance per D-11
        horizontalOffset = Random.Range(-horizontalVariance, horizontalVariance);
        startPosition.x += horizontalOffset * 100f; // Scale for pixel space
        
        transform.position = startPosition;
        
        // Reset lifetime and alpha
        currentLifetime = 0f;
        canvasGroup.alpha = 1f;
        
        // Set default size based on damage
        SetSize(minDamage, maxDamage);
        
        // Clamp damage value (threat mitigation T-02-02-01)
        int clampedDamage = Mathf.Clamp(damage, 1, 999);
        if (damage != clampedDamage)
        {
            textComponent.text = clampedDamage.ToString();
        }
        
        gameObject.SetActive(true);
    }
    
    /// <summary>
    /// Set the color of the damage number.
    /// Per D-08: Used for color coding (white normal, yellow crit, red weakness).
    /// </summary>
    /// <param name="color">Color to apply to the text</param>
    public void SetColor(Color color)
    {
        if (textComponent != null)
        {
            textComponent.color = color;
        }
    }
    
    /// <summary>
    /// Set the font size based on damage value.
    /// Per D-09: Scales font size based on damage value (10-50 range).
    /// </summary>
    /// <param name="baseDamage">Base damage for size calculation</param>
    /// <param name="maxDamage">Maximum damage for size calculation</param>
    public void SetSize(int baseDamage, int maxDamage)
    {
        if (textComponent == null)
            return;
        
        // Normalize damage to 0-1 range
        float normalizedDamage = Mathf.InverseLerp(minDamage, maxDamage, baseDamage);
        
        // Map to font size range
        int fontSize = Mathf.RoundToInt(Mathf.Lerp(minFontSize, maxFontSize, normalizedDamage));
        
        textComponent.fontSize = fontSize;
    }
    
    private void Update()
    {
        // Update lifetime
        currentLifetime += Time.deltaTime;
        
        // Float upward per D-11
        transform.position += Vector3.up * floatSpeed * Time.deltaTime * 100f; // Scale for pixel space
        
        // Fade out over last 0.3s per D-10
        if (currentLifetime >= (lifetime * fadeStart))
        {
            float fadeProgress = (currentLifetime - (lifetime * fadeStart)) / (lifetime * (1f - fadeStart));
            canvasGroup.alpha = 1f - Mathf.Clamp01(fadeProgress);
        }
        
        // Auto-return to pool after lifetime expires
        if (currentLifetime >= lifetime)
        {
            ReturnToPool();
        }
    }
    
    /// <summary>
    /// Return this damage number to the pool.
    /// Called automatically after lifetime expires.
    /// </summary>
    public void ReturnToPool()
    {
        if (DamageNumberPool.Instance != null)
        {
            DamageNumberPool.Instance.ReturnDamageNumber(this);
        }
        else
        {
            // Fallback: just disable if pool not available
            gameObject.SetActive(false);
        }
    }
    
    #region Test Methods (Editor-only validation)
    
    #if UNITY_EDITOR
    /// <summary>
    /// Test method: Initialize(25, worldPosition) shows "25" at position, floats up
    /// </summary>
    [ContextMenu("Test: Initialize with 25 damage")]
    public void TestInitialize()
    {
        Initialize(25, Vector3.zero);
        Debug.Log($"[TEST] Damage number initialized with value: {textComponent?.text}, position: {transform.position}");
    }
    
    /// <summary>
    /// Test method: SetColor(Color.yellow) changes text color to yellow
    /// </summary>
    [ContextMenu("Test: Set color to yellow (crit)")]
    public void TestSetColorYellow()
    {
        SetColor(Color.yellow);
        Debug.Log($"[TEST] Color set to: {textComponent?.color}");
    }
    
    /// <summary>
    /// Test method: SetSize(50, 10) scales number based on damage value
    /// </summary>
    [ContextMenu("Test: Set size for max damage")]
    public void TestSetSize()
    {
        SetSize(50, 50);
        Debug.Log($"[TEST] Font size set to: {textComponent?.fontSize} for damage 50");
    }
    
    /// <summary>
    /// Test method: Number fades out over last 0.3s of 1s lifetime
    /// </summary>
    [ContextMenu("Test: Verify fade settings")]
    public void TestFadeSettings()
    {
        Debug.Log($"[TEST] Lifetime: {lifetime}s, Fade starts at: {fadeStart * lifetime}s, Fade duration: {lifetime * (1f - fadeStart)}s");
        Debug.Log($"[TEST] Expected fade duration: 0.3s, Actual: {lifetime * (1f - fadeStart)}s");
    }
    
    /// <summary>
    /// Test method: Horizontal variance of ±0.2 units for readability
    /// </summary>
    [ContextMenu("Test: Check horizontal variance")]
    public void TestHorizontalVariance()
    {
        Debug.Log($"[TEST] Horizontal variance setting: ±{horizontalVariance} units");
        Debug.Log($"[TEST] Last applied offset: {horizontalOffset}");
    }
    #endif
    
    #endregion
}
