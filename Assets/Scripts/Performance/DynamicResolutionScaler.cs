using UnityEngine;

namespace SciFiRogueLite.Performance.Tests
{
    /// <summary>
    /// STUB: DynamicResolutionScaler for TDD RED phase
    /// Will be fully implemented in Task 2
    /// 
    /// Requirements (PERF-001):
    /// - D-01: Linear scaling 100% → 50% (use QualitySettings.renderScale, clamp to 0.5-1.0)
    /// - D-02: Scale down when FPS < 55, scale up when FPS > 58
    /// - D-03: 2 second stable delay before scaling up
    /// - D-04: Full-screen scaling (QualitySettings.renderScale affects entire view)
    /// - D-05: Extend FrameRateLimiter pattern (singleton, references PerformanceMonitor.Instance)
    /// </summary>
    public class DynamicResolutionScaler : MonoBehaviour
    {
        [Header("Scaling Settings (D-01, D-02)")]
        [SerializeField] private float minScale = 0.5f; // 50% minimum per D-01
        [SerializeField] private float maxScale = 1.0f; // 100% native
        [SerializeField] private float scaleDownThreshold = 55f; // D-02
        [SerializeField] private float scaleUpThreshold = 58f; // D-02
        [SerializeField] private float stableDuration = 2f; // D-03
        
        private float currentScale = 1.0f;
        private float stableTimer = 0f;
        private float lastScaleChangeTime = 0f;
        private float minTimeBetweenChanges = 0.5f; // Anti-jitter from RESEARCH.md pitfall #1
        
        private object perfMonitor; // Will be PerformanceMonitor in implementation

        /// <summary>
        /// Test helper: Inject mock performance monitor
        /// </summary>
        public void SetPerformanceMonitor(object monitor)
        {
            perfMonitor = monitor;
        }
        
        /// <summary>
        /// Test helper: Simulate Update cycle
        /// </summary>
        public void Tick()
        {
            // STUB - to be implemented in Task 2
        }

        /// <summary>
        /// Returns the current render scale factor
        /// </summary>
        public float GetCurrentScale()
        {
            return currentScale;
        }

        /// <summary>
        /// Sets the allowed scale range (for testing)
        /// </summary>
        public void SetScaleRange(float min, float max)
        {
            minScale = min;
            maxScale = max;
        }
    }
}
