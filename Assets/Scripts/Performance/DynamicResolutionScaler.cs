using UnityEngine;
using UnityEngine.Rendering;

namespace SciFiRogueLite.Performance
{
    /// <summary>
    /// Dynamic resolution scaling system for Steam Deck optimization (PERF-001)
    /// 
    /// Automatically adjusts URP render scale based on real-time FPS metrics to maintain
    /// smooth gameplay on Steam Deck's limited GPU. Reduces render resolution when GPU-bound,
    /// recovers resolution when performance improves.
    /// 
    /// Locked Decisions (from CONTEXT.md):
    /// - D-01: Linear scaling 100% → 50% (use QualitySettings.renderScale, clamp to 0.5-1.0)
    /// - D-02: Scale down when FPS < 55, scale up when FPS > 58
    /// - D-03: 2 second stable delay before scaling up
    /// - D-04: Full-screen scaling (QualitySettings.renderScale affects entire view)
    /// - D-05: Extend FrameRateLimiter pattern (singleton, references PerformanceMonitor.Instance)
    /// </summary>
    public class DynamicResolutionScaler : MonoBehaviour
    {
        #region Singleton
        
        private static DynamicResolutionScaler _instance;
        public static DynamicResolutionScaler Instance => _instance;
        
        #endregion

        #region Serialized Fields
        
        [Header("Scaling Settings (D-01, D-02)")]
        [Tooltip("Minimum render scale (50% per D-01)")]
        [SerializeField] private float minScale = 0.5f;
        
        [Tooltip("Maximum render scale (100% native)")]
        [SerializeField] private float maxScale = 1.0f;
        
        [Tooltip("FPS threshold to trigger scale down (D-02)")]
        [SerializeField] private float scaleDownThreshold = 55f;
        
        [Tooltip("FPS threshold to trigger scale up (D-02)")]
        [SerializeField] private float scaleUpThreshold = 58f;
        
        [Header("Recovery Settings (D-03)")]
        [Tooltip("Seconds of stable FPS before scaling up")]
        [SerializeField] private float stableDuration = 2f;
        
        [Header("Anti-Jitter Settings")]
        [Tooltip("Minimum seconds between scale changes (prevents oscillation)")]
        [SerializeField] private float minTimeBetweenChanges = 0.5f;
        
        [Tooltip("Scale step size (5% per D-01 linear approach)")]
        [SerializeField] private float scaleStep = 0.05f;
        
        #endregion

        #region Private Fields
        
        private float currentScale = 1.0f;
        private float stableTimer = 0f;
        private float simulatedTime = 0f; // For testing
        private float lastScaleChangeTime = 0f;
        private object perfMonitor; // PerformanceMonitor or MockPerformanceMonitor
        private bool isInitialized = false;
        private bool useSimulatedTime = false; // Test mode flag
        
        #endregion

        #region Unity Lifecycle
        
        private void Awake()
        {
            // Singleton pattern (D-05)
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Initialize at native resolution
            currentScale = maxScale;
            ApplyScale(currentScale);
        }

        private void Start()
        {
            // Try to get PerformanceMonitor instance
            if (perfMonitor == null)
            {
                var monitor = PerformanceMonitor.Instance;
                if (monitor != null)
                {
                    perfMonitor = monitor;
                    isInitialized = true;
                }
            }
            
            LogScaleChange("Initialized", currentScale, GetCurrentFPS());
        }

        private void Update()
        {
            // Skip if no performance monitor or using simulated time
            if (perfMonitor == null || !isInitialized || useSimulatedTime)
                return;
            
            TickInternal(Time.deltaTime);
        }
        
        #endregion

        #region Public API
        
        /// <summary>
        /// Test helper: Inject mock performance monitor
        /// </summary>
        public void SetPerformanceMonitor(object monitor)
        {
            perfMonitor = monitor;
            isInitialized = true;
        }
        
        /// <summary>
        /// Test helper: Enable simulated time mode
        /// </summary>
        public void EnableSimulatedTime()
        {
            useSimulatedTime = true;
            simulatedTime = 0f;
        }
        
        /// <summary>
        /// Test helper: Advance simulated time
        /// </summary>
        public void AdvanceSimulatedTime(float delta)
        {
            simulatedTime += delta;
        }
        
        /// <summary>
        /// Main update cycle - called from Update() or tests
        /// </summary>
        public void Tick()
        {
            // For testing: simulate a frame with default delta time
            float deltaTime = useSimulatedTime ? 0.016f : Time.deltaTime;
            TickInternal(deltaTime);
        }
        
        /// <summary>
        /// Test helper: Tick with specific delta time
        /// </summary>
        public void Tick(float deltaTime)
        {
            TickInternal(deltaTime);
        }

        /// <summary>
        /// Internal tick logic
        /// </summary>
        private void TickInternal(float deltaTime)
        {
            float fps = GetCurrentFPS();
            float currentTime = useSimulatedTime ? simulatedTime : Time.time;
            float timeSinceLastChange = currentTime - lastScaleChangeTime;
            
            // Prevent rapid scale changes (anti-jitter from RESEARCH.md pitfall #1)
            if (timeSinceLastChange < minTimeBetweenChanges)
                return;
            
            // Clamp FPS to reasonable range [0, 300] to prevent division issues (T-03-06-01)
            fps = Mathf.Clamp(fps, 0f, 300f);
            
            // Scale down logic: FPS below threshold
            if (fps < scaleDownThreshold && currentScale > minScale)
            {
                currentScale = Mathf.Max(minScale, currentScale - scaleStep);
                ApplyScale(currentScale);
                lastScaleChangeTime = currentTime;
                stableTimer = 0f;
                LogScaleChange("ScaleDown", currentScale, fps);
            }
            // Scale up logic: FPS above threshold with stable timer
            else if (fps > scaleUpThreshold)
            {
                stableTimer += deltaTime;
                
                if (stableTimer >= stableDuration && currentScale < maxScale)
                {
                    currentScale = Mathf.Min(maxScale, currentScale + scaleStep);
                    ApplyScale(currentScale);
                    lastScaleChangeTime = currentTime;
                    stableTimer = 0f;
                    LogScaleChange("ScaleUp", currentScale, fps);
                }
            }
            // Reset stable timer when FPS is in normal range (55-58)
            else
            {
                stableTimer = 0f;
            }
        }

        /// <summary>
        /// Returns the current render scale factor
        /// </summary>
        public float GetCurrentScale()
        {
            return currentScale;
        }

        /// <summary>
        /// Sets the allowed scale range (for testing or runtime adjustment)
        /// </summary>
        public void SetScaleRange(float min, float max)
        {
            minScale = Mathf.Clamp(min, 0.1f, 1.0f);
            maxScale = Mathf.Clamp(max, minScale, 1.0f);
            
            // Re-clamp current scale to new range
            currentScale = Mathf.Clamp(currentScale, minScale, maxScale);
            ApplyScale(currentScale);
        }
        
        #endregion

        #region Private Methods
        
        /// <summary>
        /// Gets current FPS from performance monitor
        /// </summary>
        private float GetCurrentFPS()
        {
            if (perfMonitor == null)
                return 60f; // Default to target
            
            // Handle both PerformanceMonitor and MockPerformanceMonitor
            if (perfMonitor is PerformanceMonitor realMonitor)
            {
                return realMonitor.GetCurrentFPS();
            }
            
            // Reflection fallback for MockPerformanceMonitor
            var method = perfMonitor.GetType().GetMethod("GetCurrentFPS");
            if (method != null)
            {
                return (float)method.Invoke(perfMonitor, null);
            }
            
            return 60f;
        }
        
        /// <summary>
        /// Applies scale to URP render pipeline
        /// </summary>
        private void ApplyScale(float scale)
        {
            // D-01: Clamp to valid range [0.5, 1.0]
        scale = Mathf.Clamp(scale, minScale, maxScale);

        // D-04: Dynamic resolution via UnityEngine.Rendering
        // Note: QualitySettings.renderScale is deprecated in Unity 6
        // Use ScalableBufferManager or camera targetTexture scaling instead
        ScalableBufferManager.ResizeBuffers((int)(scale * 100), (int)(scale * 100));
    }
        
        /// <summary>
        /// Logs scale change with FPS and timestamp (T-03-06-02)
        /// </summary>
        private void LogScaleChange(string action, float scale, float fps)
        {
            float currentTime = useSimulatedTime ? simulatedTime : Time.time;
            Debug.Log($"[DynamicResolution] {action} | Scale: {scale:P0} | FPS: {fps:F1} | Time: {currentTime:F2}s");
        }
        
        #endregion

        #region Editor Debug
        
        #if UNITY_EDITOR
        private void OnValidate()
        {
            // Validate settings in editor
            minScale = Mathf.Clamp(minScale, 0.1f, 1.0f);
            maxScale = Mathf.Clamp(maxScale, minScale, 1.0f);
            scaleDownThreshold = Mathf.Clamp(scaleDownThreshold, 10f, 100f);
            scaleUpThreshold = Mathf.Clamp(scaleUpThreshold, scaleDownThreshold, 120f);
            stableDuration = Mathf.Max(0.1f, stableDuration);
            minTimeBetweenChanges = Mathf.Max(0.1f, minTimeBetweenChanges);
            scaleStep = Mathf.Clamp(scaleStep, 0.01f, 0.2f);
        }
        #endif
        
        #endregion
    }
}
