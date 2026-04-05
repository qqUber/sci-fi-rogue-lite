using UnityEngine;

public class FrameRateLimiter : MonoBehaviour
{
    private static FrameRateLimiter _instance;
    public static FrameRateLimiter Instance => _instance;

    [Header("Target Settings")]
    [Tooltip("Target frame rate to maintain when performance allows")]
    public int targetFPS = 60;
    
    [Tooltip("Minimum allowed frame rate (performance floor)")]
    public int minFPS = 30;
    
    [Tooltip("Performance headroom in milliseconds to prevent frame drops")]
    public float performanceHeadroomMS = 5f;

    [Header("Adaptation Settings")]
    [Tooltip("How quickly to adapt to performance changes (lower = faster)")]
    public float adaptationSpeed = 0.1f;

    private PerformanceMonitor _performanceMonitor;
    private int _currentTargetFPS;
    private float _adaptationTimer;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        _currentTargetFPS = targetFPS;
    }

    private void Start()
    {
        _performanceMonitor = PerformanceMonitor.Instance;
        if (_performanceMonitor == null)
        {
            // Create performance monitor if it doesn't exist
            GameObject perfMonitorObj = new GameObject("PerformanceMonitor");
            _performanceMonitor = perfMonitorObj.AddComponent<PerformanceMonitor>();
        }
    }

    private void Update()
    {
        if (_performanceMonitor == null) return;

        float currentFPS = _performanceMonitor.GetCurrentFPS();
        float averageFrameTime = _performanceMonitor.GetAverageFrameTime() * 1000f; // Convert to ms

        // If we're below the performance headroom, reduce target FPS
        if (averageFrameTime > (1000f / targetFPS) + performanceHeadroomMS)
        {
            _currentTargetFPS = Mathf.Max(minFPS, 
                Mathf.RoundToInt(_currentTargetFPS - adaptationSpeed * Time.unscaledDeltaTime * 60f));
        }
        // If we have performance headroom, gradually increase back to target
        else if (averageFrameTime < (1000f / targetFPS) - performanceHeadroomMS && 
                 _currentTargetFPS < targetFPS)
        {
            _currentTargetFPS = Mathf.Min(targetFPS, 
                Mathf.RoundToInt(_currentTargetFPS + adaptationSpeed * Time.unscaledDeltaTime * 60f));
        }

        // Apply the frame rate limit
        Application.targetFrameRate = _currentTargetFPS;
    }

    /// <summary>
    /// Sets the target frame rate when performance allows
    /// </summary>
    /// <param name="fps">Target FPS value</param>
    public void SetTargetFPS(int fps)
    {
        targetFPS = Mathf.Clamp(fps, minFPS, 144); // Clamp to reasonable range
        _currentTargetFPS = targetFPS;
    }

    /// <summary>
    /// Applies frame rate limiting based on current performance
    /// </summary>
    public void ApplyFrameRateLimit()
    {
        // This method is called automatically in Update, but can be called manually if needed
        if (_performanceMonitor != null)
        {
            float currentFPS = _performanceMonitor.GetCurrentFPS();
            float averageFrameTime = _performanceMonitor.GetAverageFrameTime() * 1000f;

            if (averageFrameTime > (1000f / targetFPS) + performanceHeadroomMS)
            {
                Application.targetFrameRate = Mathf.Max(minFPS, 
                    Application.targetFrameRate - 1);
            }
            else if (averageFrameTime < (1000f / targetFPS) - performanceHeadroomMS && 
                     Application.targetFrameRate < targetFPS)
            {
                Application.targetFrameRate = Mathf.Min(targetFPS, 
                    Application.targetFrameRate + 1);
            }
        }
    }

    /// <summary>
    /// Gets the current target frame rate being applied
    /// </summary>
    /// <returns>Current target FPS</returns>
    public int GetCurrentTargetFPS()
    {
        return Application.targetFrameRate;
    }
}