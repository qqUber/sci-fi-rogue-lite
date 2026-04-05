using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Monitoring
{
    /// <summary>
    /// Real-time system health monitoring for 99.99% uptime SLA.
    /// </summary>
    public class HealthMonitor : MonoBehaviour
    {
        public static HealthMonitor Instance { get; private set; }

        [Header("Performance Budgets")]
        public float targetFrameTime = 16f; // 60fps
        public float maxFrameTime = 33f; // 30fps minimum

        private readonly Dictionary<string, float> metrics = new Dictionary<string, float>();
        private float lastFrameTime;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            lastFrameTime = Time.unscaledDeltaTime * 1000f;
            RecordMetric("FrameTime", lastFrameTime);
            RecordMetric("FPS", 1000f / lastFrameTime);

            if (lastFrameTime > maxFrameTime)
            {
                OnPerformanceDegradation();
            }
        }

        private void RecordMetric(string metricName, float value)
        {
            metrics[metricName] = value;
        }

        private void OnPerformanceDegradation()
        {
            // Automatic performance recovery
            QualitySettings.SetQualityLevel(Mathf.Max(0, QualitySettings.GetQualityLevel() - 1));
            Debug.LogWarning($"Performance degradation detected. Frame time: {lastFrameTime:F1}ms");
        }

        public float GetMetric(string metricName)
        {
            return metrics.TryGetValue(metricName, out float value) ? value : -1f;
        }
    }
}