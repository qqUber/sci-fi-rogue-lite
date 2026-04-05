using UnityEngine;
using UnityEngine.Profiling;
using System.IO;

public class PerformanceMonitor : MonoBehaviour
{
    private static PerformanceMonitor _instance;
    public static PerformanceMonitor Instance => _instance;

    private float _framesRendered;
    private float _deltaTimeSum;
    private float _lastFPSUpdateTime;
    private float _currentFPS;
    private float _averageFrameTime;
    private float _frameTimeVariance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        _framesRendered++;
        _deltaTimeSum += Time.unscaledDeltaTime;

        if (Time.unscaledTime - _lastFPSUpdateTime >= 1.0f)
        {
            _currentFPS = _framesRendered / (Time.unscaledTime - _lastFPSUpdateTime);
            _averageFrameTime = _deltaTimeSum / _framesRendered;
            _frameTimeVariance = CalculateFrameTimeVariance();
            
            _framesRendered = 0;
            _deltaTimeSum = 0f;
            _lastFPSUpdateTime = Time.unscaledTime;
            
            LogPerformanceMetrics();
        }
    }

    private float CalculateFrameTimeVariance()
    {
        // Simple variance calculation based on delta time
        // In a more complex implementation, we'd track a history of frame times
        return Mathf.Abs(Time.unscaledDeltaTime - _averageFrameTime);
    }

    public float GetCurrentFPS()
    {
        return _currentFPS;
    }

    public float GetAverageFrameTime()
    {
        return _averageFrameTime;
    }

    public float GetFrameTimeVariance()
    {
        return _frameTimeVariance;
    }

    public void LogPerformanceMetrics()
    {
        string logMessage = $"FPS: {_currentFPS:F1} | ";
        logMessage += $"Frame Time: {_averageFrameTime*1000:F2}ms | ";
        logMessage += $"Variance: {_frameTimeVariance*1000:F2}ms";

        if (_currentFPS >= 30f)
        {
            Debug.Log("<color=green>" + logMessage + "</color>");
        }
        else if (_currentFPS >= 25f)
        {
            Debug.Log("<color=yellow>" + logMessage + "</color>");
        }
        else
        {
            Debug.Log("<color=red>" + logMessage + "</color>");
        }

        // Also log to file for later analysis
        try
        {
            string logPath = Path.Combine(Application.persistentDataPath, "performance_log.txt");
            File.AppendAllText(logPath, $"{System.DateTime.Now:yyyy-MM-dd HH:mm:ss} - {logMessage}\n");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"Failed to write performance log: {e.Message}");
        }
    }
}