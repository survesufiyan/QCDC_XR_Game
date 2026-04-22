using UnityEngine;
using System;
using System.IO;

/// <summary>
/// Centralized logging system for the application
/// </summary>
public class Logger : MonoBehaviour
{
    private static Logger _instance;
    private string _logFilePath;

    public static Logger Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<Logger>();
                if (_instance == null)
                {
                    GameObject loggerGO = new GameObject("Logger");
                    _instance = loggerGO.AddComponent<Logger>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeLogger();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void InitializeLogger()
    {
        string logDirectory = Path.Combine(Application.persistentDataPath, "Logs");
        if (!Directory.Exists(logDirectory))
        {
            Directory.CreateDirectory(logDirectory);
        }

        _logFilePath = Path.Combine(logDirectory, $"log_{System.DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
    }

    public void Log(string message, string category = "General")
    {
        string logMessage = $"[{System.DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{category}] {message}";
        Debug.Log(logMessage);
        WriteToFile(logMessage);
    }

    public void LogWarning(string message, string category = "Warning")
    {
        string logMessage = $"[{System.DateTime.Now:yyyy-MM-dd HH:mm:ss}] [WARNING-{category}] {message}";
        Debug.LogWarning(logMessage);
        WriteToFile(logMessage);
    }

    public void LogError(string message, string category = "Error")
    {
        string logMessage = $"[{System.DateTime.Now:yyyy-MM-dd HH:mm:ss}] [ERROR-{category}] {message}";
        Debug.LogError(logMessage);
        WriteToFile(logMessage);
    }

    private void WriteToFile(string message)
    {
        try
        {
            File.AppendAllText(_logFilePath, message + "\n");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to write log: {ex.Message}");
        }
    }
}
