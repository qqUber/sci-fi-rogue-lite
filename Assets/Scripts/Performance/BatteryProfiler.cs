using UnityEngine;
using System.IO;
using System.Collections.Generic;
using SciFiRogueLite.Platform;

namespace SciFiRogueLite.Performance
{
    /// <summary>
    /// Battery profiler for Steam Deck hardware testing (TEST-002).
    /// Tracks battery level, status, and discharge rate during gameplay sessions.
    /// Only activates when running on Steam Deck hardware.
    /// </summary>
    public class BatteryProfiler : MonoBehaviour
    {
        private static BatteryProfiler _instance;
        public static BatteryProfiler Instance => _instance;

        [Header("Logging Settings")]
        [Tooltip("Interval in seconds between battery metric logs")]
        [SerializeField] private float logInterval = 60f;

        [Header("Debug")]
        [SerializeField] private bool enableDebugLogs = true;

        // Tracking variables
        private float _lastLogTime;
        private float _lastBatteryLevel;
        private int _samplesCount;
        private bool _isProfiling;

        // Discharge rate calculation
        private List<BatterySample> _samples = new List<BatterySample>();
        private const int MaxSamples = 10; // Keep last 10 samples for rate calculation

        /// <summary>
        /// Current battery level (0.0 to 1.0, or -1 if unknown).
        /// </summary>
        public float BatteryLevel => SystemInfo.batteryLevel;

        /// <summary>
        /// Current battery status (Charging, Discharging, Full, etc.).
        /// </summary>
        public BatteryStatus BatteryStatus => SystemInfo.batteryStatus;

        /// <summary>
        /// Discharge rate in percent per hour (calculated from sample history).
        /// </summary>
        public float DischargeRatePercentPerHour { get; private set; }

        private void Awake()
        {
            // Singleton pattern matching PerformanceMonitor
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            // Only activate on Steam Deck hardware
            if (!SteamDeckOptimizer.IsRunningOnSteamDeck())
            {
                if (enableDebugLogs)
                {
                    Debug.Log("[BatteryProfiler] Not running on Steam Deck - profiler disabled");
                }
                enabled = false;
                return;
            }

            InitializeProfiling();
        }

        /// <summary>
        /// Initialize battery profiling on Steam Deck.
        /// </summary>
        private void InitializeProfiling()
        {
            _lastLogTime = Time.unscaledTime;
            _lastBatteryLevel = SystemInfo.batteryLevel;
            _samplesCount = 0;
            _isProfiling = true;

            if (enableDebugLogs)
            {
                Debug.Log($"[BatteryProfiler] Initialized on Steam Deck. Initial battery: {BatteryLevel:P0}");
            }

            // Start periodic logging
            InvokeRepeating(nameof(LogBatteryMetrics), logInterval, logInterval);
        }

        private void Update()
        {
            // Update sample count for continuous tracking
            if (_isProfiling && SystemInfo.batteryLevel > 0)
            {
                _samplesCount++;
            }
        }

        /// <summary>
        /// Get current battery level as percentage.
        /// </summary>
        /// <returns>Battery level 0-100, or -1 if unavailable.</returns>
        public float GetBatteryLevel()
        {
            float level = SystemInfo.batteryLevel;
            return level < 0 ? -1f : level * 100f;
        }

        /// <summary>
        /// Get current battery status.
        /// </summary>
        /// <returns>BatteryStatus enum value.</returns>
        public BatteryStatus GetBatteryStatus()
        {
            return SystemInfo.batteryStatus;
        }

        /// <summary>
        /// Calculate discharge rate based on sample history.
        /// </summary>
        /// <returns>Discharge rate in percent per hour.</returns>
        public float CalculateDischargeRate()
        {
            if (_samples.Count < 2)
            {
                return 0f;
            }

            // Calculate average discharge rate from samples
            float totalRate = 0f;
            int validSamples = 0;

            for (int i = 1; i < _samples.Count; i++)
            {
                float levelDelta = _samples[i - 1].Level - _samples[i].Level;
                float timeDeltaHours = (_samples[i].Timestamp - _samples[i - 1].Timestamp) / 3600f;

                if (timeDeltaHours > 0)
                {
                    float rate = (levelDelta * 100f) / timeDeltaHours;
                    totalRate += rate;
                    validSamples++;
                }
            }

            if (validSamples > 0)
            {
                DischargeRatePercentPerHour = totalRate / validSamples;
            }

            return DischargeRatePercentPerHour;
        }

        /// <summary>
        /// Log battery metrics to file. Called periodically via InvokeRepeating.
        /// </summary>
        public void LogBatteryMetrics()
        {
            if (!_isProfiling)
                return;

            float currentLevel = SystemInfo.batteryLevel;
            BatteryStatus currentStatus = SystemInfo.batteryStatus;
            float currentTime = Time.unscaledTime;

            // Record sample
            BatterySample sample = new BatterySample
            {
                Level = currentLevel,
                Status = currentStatus,
                Timestamp = currentTime
            };

            _samples.Add(sample);

            // Trim old samples
            if (_samples.Count > MaxSamples)
            {
                _samples.RemoveAt(0);
            }

            // Calculate discharge rate
            float dischargeRate = CalculateDischargeRate();

            // Format log message
            string logMessage = FormatLogMessage(currentLevel, currentStatus, dischargeRate);

            // Write to file
            WriteToLogFile(logMessage);

            // Debug log
            if (enableDebugLogs)
            {
                Debug.Log($"[BatteryProfiler] {logMessage}");
            }

            _lastLogTime = currentTime;
            _lastBatteryLevel = currentLevel;
        }

        /// <summary>
        /// Format log message for file output.
        /// </summary>
        private string FormatLogMessage(float level, BatteryStatus status, float dischargeRate)
        {
            // Format: {timestamp} | Battery: {level:P0} | Status: {status} | Discharge Rate: {rate}%/hr
            string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string levelStr = level >= 0 ? $"{level:P0}" : "Unknown";
            string statusStr = status.ToString();
            string rateStr = dischargeRate > 0 ? $"{dischargeRate:F1}" : "N/A";

            return $"{timestamp} | Battery: {levelStr} | Status: {statusStr} | Discharge Rate: {rateStr}%/hr";
        }

        /// <summary>
        /// Write log message to battery_log.txt file.
        /// </summary>
        private void WriteToLogFile(string message)
        {
            try
            {
                string logPath = Path.Combine(Application.persistentDataPath, "battery_log.txt");
                File.AppendAllText(logPath, message + "\n");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[BatteryProfiler] Failed to write battery log: {e.Message}");
            }
        }

        /// <summary>
        /// Get estimated remaining battery time based on current discharge rate.
        /// </summary>
        /// <returns>Estimated hours remaining, or -1 if unable to calculate.</returns>
        public float GetEstimatedRemainingTime()
        {
            if (DischargeRatePercentPerHour <= 0 || BatteryLevel < 0)
            {
                return -1f;
            }

            float remainingPercent = BatteryLevel * 100f;
            return remainingPercent / DischargeRatePercentPerHour;
        }

        /// <summary>
        /// Stop profiling and write final log entry.
        /// </summary>
        public void StopProfiling()
        {
            if (!_isProfiling)
                return;

            _isProfiling = false;
            CancelInvoke(nameof(LogBatteryMetrics));

            // Log final state
            if (enableDebugLogs)
            {
                Debug.Log($"[BatteryProfiler] Profiling stopped. Final battery: {BatteryLevel:P0}");
            }
        }

        private void OnDestroy()
        {
            StopProfiling();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                // Log pause state when application loses focus
                LogBatteryMetrics();
            }
        }

        /// <summary>
        /// Internal sample structure for discharge rate calculation.
        /// </summary>
        private struct BatterySample
        {
            public float Level;
            public BatteryStatus Status;
            public float Timestamp;
        }
    }
}
