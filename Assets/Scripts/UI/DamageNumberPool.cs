using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Damage type enum for color-coded damage numbers.
/// Per D-08: Normal (white), Critical (yellow), Weakness (red).
/// </summary>
public enum DamageType
{
    Normal, // White - standard damage
    Critical, // Yellow - critical hits
    Weakness, // Red - weakness/exploited hits
    Heal // Green - healing
}

/// <summary>
/// Object pooling system for damage numbers.
/// Pre-warms 50 instances to prevent mid-combat allocations.
/// Per D-08: Color-coded damage numbers with proper positioning.
/// </summary>
public class DamageNumberPool : MonoBehaviour
{
    public static DamageNumberPool Instance { get; private set; }
    
    [Header("Pool Settings")]
    [SerializeField] private DamageNumber damageNumberPrefab;
    [SerializeField] private int poolSize = 50; // Per D-12: 50 instances for active combat
    
    [Header("Color Coding (D-08)")]
    [SerializeField] private Color normalColor = Color.white;       // RGB(1, 1, 1)
    [SerializeField] private Color criticalColor = Color.yellow;    // RGB(1, 1, 0)
    [SerializeField] private Color weaknessColor = new Color(1f, 0.3f, 0.3f); // RGB(1, 0.3, 0.3)
    
    [Header("Canvas Reference")]
    [SerializeField] private Canvas uiCanvas;
    
    private Queue<DamageNumber> availableNumbers = new Queue<DamageNumber>();
    private List<DamageNumber> allNumbers = new List<DamageNumber>();
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        
        // Find UI canvas if not assigned
        if (uiCanvas == null)
        {
            uiCanvas = FindMainUICanvas();
        }
        
        // Pre-warm pool
        PreWarmPool();
    }
    
    private void Start()
    {
        // Try to find canvas again in Start if not found in Awake
        if (uiCanvas == null)
        {
            uiCanvas = FindMainUICanvas();
        }
    }
    
    /// <summary>
    /// Pre-warm damage number pool.
    /// Creates 50 instances ready for spawning (per D-13).
    /// </summary>
    private void PreWarmPool()
    {
        if (damageNumberPrefab == null)
        {
            Debug.LogError("DamageNumberPool: Damage number prefab not assigned!");
            return;
        }
        
        for (int i = 0; i < poolSize; i++)
        {
            DamageNumber number = Instantiate(damageNumberPrefab, transform);
            number.gameObject.SetActive(false);
            availableNumbers.Enqueue(number);
            allNumbers.Add(number);
        }
        
        Debug.Log($"[DamageNumberPool] Pre-warmed {poolSize} damage numbers");
    }
    
    /// <summary>
    /// Spawn a damage number at the specified position with appropriate color.
    /// Per D-08: Color-coded by damage type.
    /// Per T-02-02-02: Returns null gracefully when pool exhausted (visual-only, no crash).
    /// </summary>
    /// <param name="damage">Damage value to display</param>
    /// <param name="worldPosition">World position where damage occurred</param>
    /// <param name="damageType">Type of damage (Normal, Critical, Weakness)</param>
    /// <returns>Spawned damage number, or null if pool exhausted</returns>
    public DamageNumber SpawnDamageNumber(int damage, Vector3 worldPosition, DamageType damageType)
    {
        // Return null gracefully if pool exhausted (T-02-02-02)
        if (availableNumbers.Count == 0)
        {
            Debug.LogWarning($"[DamageNumberPool] Pool exhausted! Cannot spawn damage number for {damage}");
            return null;
        }
        
        // Validate world position (T-02-02-03)
        if (!IsValidPosition(worldPosition))
        {
            Debug.LogWarning($"[DamageNumberPool] Invalid world position: {worldPosition}");
            return null;
        }
        
        // Get available number from pool
        DamageNumber number = availableNumbers.Dequeue();
        
        // Parent to UI canvas for proper rendering
        if (uiCanvas != null)
        {
            number.transform.SetParent(uiCanvas.transform, false);
        }
        
        // Set sibling index to render on top (T-02-02-04)
        number.transform.SetAsLastSibling();
        
        // Initialize with damage value and position
        number.Initialize(damage, worldPosition);
        
        // Apply color based on damage type (D-08)
        Color color = GetColorForDamageType(damageType);
        number.SetColor(color);
        
        // Set size based on damage value (D-09)
        number.SetSize(damage, 50); // Max damage for scaling
        
        number.gameObject.SetActive(true);
        
        return number;
    }
    
    /// <summary>
    /// Return a damage number to the pool.
    /// Disables and marks as available for reuse.
    /// </summary>
    /// <param name="number">Damage number to return</param>
    public void ReturnDamageNumber(DamageNumber number)
    {
        if (number == null)
            return;
        
        number.gameObject.SetActive(false);
        number.transform.SetParent(transform, false);
        
        if (!availableNumbers.Contains(number))
        {
            availableNumbers.Enqueue(number);
        }
    }
    
    /// <summary>
    /// Get color for damage type.
    /// Per D-08: Normal=white, Critical=yellow, Weakness=red.
    /// </summary>
    /// <param name="damageType">Type of damage</param>
    /// <returns>Color for the damage number</returns>
    public Color GetColorForDamageType(DamageType damageType)
    {
        switch (damageType)
        {
            case DamageType.Critical:
                return criticalColor;
            case DamageType.Weakness:
                return weaknessColor;
            case DamageType.Normal:
            default:
                return normalColor;
        }
    }
    
    /// <summary>
    /// Validate world position is within reasonable bounds.
    /// Threat mitigation T-02-02-03.
    /// </summary>
    /// <param name="position">World position to validate</param>
    /// <returns>True if position is valid</returns>
    private bool IsValidPosition(Vector3 position)
    {
        // Check for NaN or Infinity
        if (float.IsNaN(position.x) || float.IsNaN(position.y) || float.IsNaN(position.z))
            return false;
        
        if (float.IsInfinity(position.x) || float.IsInfinity(position.y) || float.IsInfinity(position.z))
            return false;
        
        // Check reasonable world bounds (-1000 to 1000)
        if (Mathf.Abs(position.x) > 1000f || Mathf.Abs(position.y) > 1000f || Mathf.Abs(position.z) > 1000f)
            return false;
        
        return true;
    }
    
    /// <summary>
    /// Find the main UI canvas in the scene.
    /// Searches for Canvas with "UI" in name or Overlay render mode.
    /// </summary>
    /// <returns>Main UI canvas, or null if not found</returns>
    private Canvas FindMainUICanvas()
    {
        Canvas[] allCanvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include);
        
        // Priority 1: Find canvas with "UI" in name
        foreach (Canvas canvas in allCanvases)
        {
            if (canvas.name.Contains("UI") || canvas.name.Contains("ui"))
            {
                Debug.Log($"[DamageNumberPool] Found UI canvas: {canvas.name}");
                return canvas;
            }
        }
        
        // Priority 2: Find canvas with Screen Space - Overlay
        foreach (Canvas canvas in allCanvases)
        {
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                Debug.Log($"[DamageNumberPool] Found overlay canvas: {canvas.name}");
                return canvas;
            }
        }
        
        // Priority 3: Find canvas with Screen Space - Camera
        foreach (Canvas canvas in allCanvases)
        {
            if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                Debug.Log($"[DamageNumberPool] Found camera canvas: {canvas.name}");
                return canvas;
            }
        }
        
        Debug.LogWarning("[DamageNumberPool] No suitable UI canvas found in scene!");
        return null;
    }
    
    #region Test Methods (Editor-only validation)
    
    #if UNITY_EDITOR
    /// <summary>
    /// Test: SpawnDamageNumber(25, position, Normal) spawns white "25"
    /// </summary>
    [ContextMenu("Test: Spawn Normal damage (25)")]
    public void TestSpawnNormal()
    {
        SpawnDamageNumber(25, Vector3.zero, DamageType.Normal);
        Debug.Log("[TEST] Spawned Normal damage number (should be white)");
    }
    
    /// <summary>
    /// Test: SpawnDamageNumber(50, position, Critical) spawns yellow "50"
    /// </summary>
    [ContextMenu("Test: Spawn Critical damage (50)")]
    public void TestSpawnCritical()
    {
        SpawnDamageNumber(50, Vector3.zero, DamageType.Critical);
        Debug.Log("[TEST] Spawned Critical damage number (should be yellow, larger font)");
    }
    
    /// <summary>
    /// Test: SpawnDamageNumber(30, position, Weakness) spawns red "30"
    /// </summary>
    [ContextMenu("Test: Spawn Weakness damage (30)")]
    public void TestSpawnWeakness()
    {
        SpawnDamageNumber(30, Vector3.zero, DamageType.Weakness);
        Debug.Log("[TEST] Spawned Weakness damage number (should be red)");
    }
    
    /// <summary>
    /// Test: Pool returns null gracefully when exhausted
    /// </summary>
    [ContextMenu("Test: Exhaust pool")]
    public void TestPoolExhaustion()
    {
        int spawned = 0;
        for (int i = 0; i < poolSize + 10; i++)
        {
            if (SpawnDamageNumber(i, Vector3.zero, DamageType.Normal) != null)
            {
                spawned++;
            }
        }
        Debug.Log($"[TEST] Spawned {spawned} numbers, pool size was {poolSize}. Expected: {poolSize}");
        Debug.Log($"[TEST] Pool returned null gracefully: {spawned == poolSize}");
    }
    
    /// <summary>
    /// Test: Pre-warming in Awake creates 50 instances
    /// </summary>
    [ContextMenu("Test: Verify pool size")]
    public void TestPoolSize()
    {
        Debug.Log($"[TEST] Pool size setting: {poolSize}");
        Debug.Log($"[TEST] Total numbers created: {allNumbers.Count}");
        Debug.Log($"[TEST] Available numbers: {availableNumbers.Count}");
        Debug.Log($"[TEST] Pre-warm successful: {allNumbers.Count == poolSize}");
    }
    #endif
    
    #endregion
}
