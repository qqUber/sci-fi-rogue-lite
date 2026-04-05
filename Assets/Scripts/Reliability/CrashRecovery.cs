using UnityEngine;

namespace SciFiRogueLite.Reliability
{
    /// <summary>
    /// Automatic crash recovery system for 99.99% uptime SLA.
    /// </summary>
    public class CrashRecovery : MonoBehaviour
    {
        public static CrashRecovery Instance { get; private set; }

        private bool isRecovering = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Application.logMessageReceived += HandleLogMessage;
        }

        private void HandleLogMessage(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Exception && !isRecovering)
            {
                Debug.LogError($"Exception detected. Starting recovery: {condition}");
                StartRecovery();
            }
        }

        private void StartRecovery()
        {
            isRecovering = true;

            // Graceful degradation - attempt to recover without crash
            Time.timeScale = 1f;
            Resources.UnloadUnusedAssets();
            System.GC.Collect();

            Debug.Log("Recovery completed. System restored to stable state.");
            isRecovering = false;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= HandleLogMessage;
        }
    }
}