using UnityEngine;

namespace SciFiRogueLite.Logging
{
    /// <summary>
    /// Structured logging system for production. No print statements allowed.
    /// </summary>
    public static class StructuredLogger
    {
        public enum LogLevel
        {
            Debug,
            Info,
            Warning,
            Error,
            Critical
        }

        public static void Log(LogLevel level, string message, object context = null)
        {
            string timestamp = System.DateTime.UtcNow.ToString("o");
            string logMessage = $"[{timestamp}] [{level}] {message}";
            
            if (context != null)
            {
                logMessage += $" | Context: {JsonUtility.ToJson(context)}";
            }

        switch (level)
        {
            case LogLevel.Debug: UnityEngine.Debug.Log(logMessage); break;
            case LogLevel.Info: UnityEngine.Debug.Log(logMessage); break;
            case LogLevel.Warning: UnityEngine.Debug.LogWarning(logMessage); break;
            case LogLevel.Error: UnityEngine.Debug.LogError(logMessage); break;
            case LogLevel.Critical: UnityEngine.Debug.LogError(logMessage); break;
        }
        }

        public static void Debug(string message, object context = null) => Log(LogLevel.Debug, message, context);
        public static void Info(string message, object context = null) => Log(LogLevel.Info, message, context);
        public static void Warning(string message, object context = null) => Log(LogLevel.Warning, message, context);
        public static void Error(string message, object context = null) => Log(LogLevel.Error, message, context);
        public static void Critical(string message, object context = null) => Log(LogLevel.Critical, message, context);
    }
}