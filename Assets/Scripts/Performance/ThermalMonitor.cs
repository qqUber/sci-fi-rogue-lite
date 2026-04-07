using UnityEngine;
using System.IO;
using System.Collections.Generic;

namespace SciFiRogueLite.Performance
{
    /// <summary>
    /// Thermal state monitor for Steam Deck hardware testing (TEST-003).
    /// Uses FPS patterns as proxy for thermal throttling detection since Unity
    /// does not expose direct thermal sensor data on most platforms.
    /// </summary>
    public class ThermalMonitor : MonoBehaviour
    {
        /// <summary>
        /// Thermal state enumeration based on FPS performance patterns.
        /// </summary>
        public enum ThermalState
        {
            Normal,      // FPS > 45 sustained
            Warning,     // FPS 30-45 sustained (performance degradation)
            Throttling,  // FPS < 30 for 5+ seconds (thermal throttle likely)
            Critical     // FPS < 20 for 5+ seconds (severe thermal issue)
        }

        [Header("Detection Thresholds")]
        [Tooltip("FPS threshold for throttling detection")]
        [SerializeField] private float throttlingFPSThreshold = 25f;

        [Tooltip("FPS threshold for critical thermal state")]
        [SerializeField] private float criticalFPSThreshold = 20f;

        [Tooltip("FPS threshold for warning state")]
        [SerializeField] private float warningFPSThreshold = 45f;

        [Header("Timing")]
        [Tooltip("Duration in seconds FPS must remain below threshold to trigger state change")]
        [SerializeField] private float sustainedDropDuration = 5f;

        [Header("Logging")]
        [SerializeField] private bool enableDebugLogs = true;
        [SerializeField] private float logInterval = 30f;

        // State tracking
        private ThermalState _currentState = ThermalState.Normal;
        private float _fpsDropStartTime = -1f;
        private bool _throttlingDetected;
        private float _lastLogTime;

        // FPS tracking
        private float _currentFPS;
        private float _sustainedLowFPSDuration;

        // Event history
        private List<ThermalEvent> _thermalEvents = new List<ThermalEvent>();
        private const int MaxEvents = 20; // Keep last 20 events

        // PerformanceMonitor reference
        private PerformanceMonitor _performanceMonitor;

        /// <summary>
        /// Current thermal state.
        /// </summary>
        public ThermalState CurrentState => _currentState;

        /// <summary>
        /// Whether thermal throttling is currently detected.
        /// </summary>
        public bool IsThrottling => _throttlingDetected;

        private void Start()
        {
            _performanceMonitor = PerformanceMonitor.Instance;

            if (_performanceMonitor == null)
            {
                Debug.LogWarning("[ThermalMonitor] PerformanceMonitor not found - thermal detection unavailable");
                enabled = false;
                return;
            }

            _lastLogTime = Time.unscaledTime;

            if (enableDebugLogs)
            {
                Debug.Log("[ThermalMonitor] Initialized. Monitoring FPS patterns for thermal throttling.");
            }
        }

        private void Update()
        {
            if (_performanceMonitor == null)
                return;

            _currentFPS = _performanceMonitor.GetCurrentFPS();

            // Update thermal state based on FPS
            UpdateThermalState();

            // Periodic logging
            if (Time.unscaledTime - _lastLogTime >= logInterval)
            {
                LogThermalMetrics();
                _lastLogTime = Time.unscaledTime;
            }
        }

        /// <summary>
        /// Update thermal state based on current FPS patterns.
        /// </summary>
        private void UpdateThermalState()
        {
            ThermalState newState = DetermineStateFromFPS(_currentFPS);

            // Check if we need to track sustained drop
            if (newState != ThermalState.Normal && _currentState == ThermalState.Normal)
            {
                // Start tracking sustained drop
                if (_fpsDropStartTime < 0)
                {
                    _fpsDropStartTime = Time.unscaledTime;
                }

                _sustainedLowFPSDuration = Time.unscaledTime - _fpsDropStartTime;

                // Only change state if sustained for required duration
                if (_sustainedLowFPSDuration >= sustainedDropDuration)
                {
                    TransitionToState(newState);
                }
            }
            else if (newState == ThermalState.Normal)
            {
                // Reset tracking when FPS recovers
                _fpsDropStartTime = -1f;
                _sustainedLowFPSDuration = 0f;

                if (_currentState != ThermalState.Normal)
                {
                    TransitionToState(ThermalState.Normal);
                }
            }
            else
            {
                // Already in non-normal state, update if severity increases
                if (newState > _currentState)
                {
                    TransitionToState(newState);
                }
            }
        }

        /// <summary>
        /// Determine thermal state from FPS value.
        /// </summary>
        private ThermalState DetermineStateFromFPS(float fps)
        {
            if (fps < criticalFPSThreshold)
            {
                return ThermalState.Critical;
            }
            else if (fps < throttlingFPSThreshold)
            {
                return ThermalState.Throttling;
            }
            else if (fps < warningFPSThreshold)
            {
                return ThermalState.Warning;
            }
            else
            {
                return ThermalState.Normal;
            }
        }

        /// <summary>
        /// Transition to a new thermal state.
        /// </summary>
        private void TransitionToState(ThermalState newState)
        {
            ThermalState previousState = _currentState;
            _currentState = newState;

            // Update throttling flag
            _throttlingDetected = (newState == ThermalState.Throttling || newState == ThermalState.Critical);

            // Record thermal event
            RecordThermalEvent(previousState, newState);

            // Log state change
            if (enableDebugLogs)
            {
                string color = GetStateColor(newState);
                Debug.Log($"<color={color}>[ThermalMonitor] State change: {previousState} → {newState} | FPS: {_currentFPS:F1}</color>");
            }

            // Write to log file
            WriteStateChangeToLog(previousState, newState);
        }

        /// <summary>
        /// Record thermal event in history.
        /// </summary>
        private void RecordThermalEvent(ThermalState fromState, ThermalState toState)
        {
            ThermalEvent thermalEvent = new ThermalEvent
            {
                Timestamp = Time.unscaledTime,
                FromState = fromState,
                ToState = toState,
                FPS = _currentFPS,
                Duration = _sustainedLowFPSDuration
            };

            _thermalEvents.Add(thermalEvent);

            // Trim old events
            if (_thermalEvents.Count > MaxEvents)
            {
                _thermalEvents.RemoveAt(0);
            }
        }

        /// <summary>
        /// Get current thermal state.
        /// </summary>
        /// <returns>Current ThermalState enum value.</returns>
        public ThermalState GetThermalState()
        {
            return _currentState;
        }

        /// <summary>
        /// Check if currently throttling.
        /// </summary>
        /// <returns>True if in Throttling or Critical state.</returns>
        public bool IsCurrentlyThrottling()
        {
            return _throttlingDetected;
        }

        /// <summary>
        /// Get sustained low FPS duration.
        /// </summary>
        /// <returns>Duration in seconds of current low FPS state.</returns>
        public float GetSustainedLowFPSDuration()
        {
            return _sustainedLowFPSDuration;
        }

        /// <summary>
        /// Log thermal metrics to file.
        /// </summary>
        public void LogThermalMetrics()
        {
            string logMessage = FormatLogMessage(_currentState, _currentFPS, _sustainedLowFPSDuration);
            WriteToLogFile(logMessage);

            if (enableDebugLogs)
            {
                Debug.Log($"[ThermalMonitor] {logMessage}");
            }
        }

        /// <summary>
        /// Format log message for file output.
        /// </summary>
        private string FormatLogMessage(ThermalState state, float fps, float duration)
        {
            // Format: {timestamp} | Thermal State: {state} | FPS: {fps:F1} | Duration: {duration}s
            string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            return $"{timestamp} | Thermal State: {state} | FPS: {fps:F1} | Duration: {duration:F1}s";
        }

        /// <summary>
        /// Write state change to thermal_log.txt.
        /// </summary>
        private void WriteStateChangeToLog(ThermalState fromState, ThermalState toState)
        {
            try
            {
                string logPath = Path.Combine(Application.persistentDataPath, "thermal_log.txt");
                string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string message = $"{timestamp} | STATE CHANGE: {fromState} → {toState} | FPS: {_currentFPS:F1} | Duration: {_sustainedLowFPSDuration:F1}s";
                File.AppendAllText(logPath, message + "\n");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[ThermalMonitor] Failed to write thermal log: {e.Message}");
            }
        }

        /// <summary>
        /// Write log message to thermal_log.txt.
        /// </summary>
        private void WriteToLogFile(string message)
        {
            try
            {
                string logPath = Path.Combine(Application.persistentDataPath, "thermal_log.txt");
                File.AppendAllText(logPath, message + "\n");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[ThermalMonitor] Failed to write thermal log: {e.Message}");
            }
        }

        /// <summary>
        /// Get color for debug log based on state.
        /// </summary>
        private string GetStateColor(ThermalState state)
        {
            switch (state)
            {
                case ThermalState.Normal: return "green";
                case ThermalState.Warning: return "yellow";
                case ThermalState.Throttling: return "orange";
                case ThermalState.Critical: return "red";
                default: return "white";
            }
        }

        /// <summary>
        /// Get thermal event history.
        /// </summary>
        /// <returns>List of recent thermal events.</returns>
        public List<ThermalEvent> GetThermalEvents()
        {
            return new List<ThermalEvent>(_thermalEvents);
        }

        /// <summary>
        /// Get count of throttling events.
        /// </summary>
        /// <returns>Number of transitions to Throttling or Critical state.</returns>
        public int GetThrottlingEventCount()
        {
            int count = 0;
            foreach (var evt in _thermalEvents)
            {
                if (evt.ToState == ThermalState.Throttling || evt.ToState == ThermalState.Critical)
                {
                    count++;
                }
            }
            return count;
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                // Log current state when application loses focus
                LogThermalMetrics();
            }
        }

        /// <summary>
        /// Internal structure for thermal event tracking.
        /// </summary>
        public struct ThermalEvent
        {
            public float Timestamp;
            public ThermalState FromState;
            public ThermalState ToState;
            public float FPS;
            public float Duration;
        }
    }
}
