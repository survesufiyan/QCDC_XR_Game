using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Performance monitor for testing
/// Displays FPS, memory usage, and other metrics
/// </summary>
public class PerformanceMonitor : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI performanceText;
    [SerializeField] private bool showOnScreen = true;

    private float _deltaTime = 0f;
    private float _fps = 0f;
    private float _updateInterval = 0.1f;
    private float _timeSinceLastUpdate = 0f;

    private void Start()
    {
        if (performanceText == null)
        {
            // Create canvas and text if not assigned
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasGO = new GameObject("PerformanceCanvas");
                canvas = canvasGO.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }

            GameObject textGO = new GameObject("PerformanceText");
            textGO.transform.SetParent(canvas.transform, false);
            performanceText = textGO.AddComponent<TextMeshProUGUI>();

            RectTransform rectTransform = textGO.GetComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.one;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = new Vector2(-400, -100);
            rectTransform.offsetMax = Vector2.zero;

            performanceText.fontSize = 4;
            performanceText.alignment = TextAlignmentOptions.TopRight;
        }
    }

    private void Update()
    {
        _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
        _fps = 1f / _deltaTime;

        _timeSinceLastUpdate += Time.unscaledDeltaTime;
        if (_timeSinceLastUpdate >= _updateInterval)
        {
            UpdatePerformanceDisplay();
            _timeSinceLastUpdate = 0f;
        }
    }

    private void UpdatePerformanceDisplay()
    {
        if (!showOnScreen || performanceText == null) return;

        long memoryUsed = System.GC.GetTotalMemory(false) / 1024 / 1024;
        string performanceInfo = $"FPS: {_fps:F1}\n" +
                                 $"Memory: {memoryUsed}MB\n" +
                                 $"Frame Time: {_deltaTime * 1000f:F2}ms\n" +
                                 $"Time Scale: {Time.timeScale}x";

        performanceText.text = performanceInfo;

        // Log warning if performance is low
        if (_fps < 30)
        {
            Logger.Instance.LogWarning($"Low FPS detected: {_fps:F1}", "Performance");
        }

        if (memoryUsed > 600)
        {
            Logger.Instance.LogWarning($"High memory usage: {memoryUsed}MB", "Performance");
        }
    }

    public void ToggleDisplay()
    {
        showOnScreen = !showOnScreen;
        if (performanceText != null)
        {
            performanceText.gameObject.SetActive(showOnScreen);
        }
    }

    public float GetCurrentFPS()
    {
        return _fps;
    }

    public long GetMemoryUsage()
    {
        return System.GC.GetTotalMemory(false) / 1024 / 1024;
    }
}

/// <summary>
/// Input simulator for testing gestures without physical device
/// </summary>
public class InputSimulator : MonoBehaviour
{
    private ARInteractionManager _arManager;
    private VRInteractionManager _vrManager;

    private void Start()
    {
        _arManager = FindObjectOfType<ARInteractionManager>();
        _vrManager = FindObjectOfType<VRInteractionManager>();
    }

    private void Update()
    {
        // Keyboard shortcuts for testing
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SimulateTap();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SimulateReset();
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            SimulateAnimation();
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            SimulateHighlight();
        }
    }

    private void SimulateTap()
    {
        Logger.Instance.Log("Simulated tap input", "InputSimulator");
    }

    private void SimulateReset()
    {
        if (_arManager != null)
        {
            _arManager.ResetModel();
            Logger.Instance.Log("Model reset via simulation", "InputSimulator");
        }
    }

    private void SimulateAnimation()
    {
        if (_arManager != null)
        {
            _arManager.PlayConnectionAnimation();
            Logger.Instance.Log("Animation triggered via simulation", "InputSimulator");
        }
    }

    private void SimulateHighlight()
    {
        QCDCModelController modelController = FindObjectOfType<QCDCModelController>();
        if (modelController != null)
        {
            modelController.HighlightPart("test_part");
            Logger.Instance.Log("Part highlighted via simulation", "InputSimulator");
        }
    }
}

/// <summary>
/// Test scenario runner for automated testing
/// </summary>
public class TestScenarioRunner : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scenarioOutputText;

    private ARInteractionManager _arManager;
    private VRInteractionManager _vrManager;
    private QCDCModelController _modelController;

    private void Start()
    {
        _arManager = FindObjectOfType<ARInteractionManager>();
        _vrManager = FindObjectOfType<VRInteractionManager>();
        _modelController = FindObjectOfType<QCDCModelController>();
    }

    public void RunARScenario()
    {
        Log("Starting AR Scenario...");

        if (_arManager == null || _modelController == null)
        {
            Log("AR managers not found!");
            return;
        }

        StartCoroutine(RunARScenarioCoroutine());
    }

    public void RunVRScenario()
    {
        Log("Starting VR Scenario...");

        if (_vrManager == null || _modelController == null)
        {
            Log("VR managers not found!");
            return;
        }

        StartCoroutine(RunVRScenarioCoroutine());
    }

    private System.Collections.IEnumerator RunARScenarioCoroutine()
    {
        Log("1. Enabling AR interaction...");
        _arManager.EnableInteraction(true);
        yield return new WaitForSeconds(1f);

        Log("2. Playing connection animation...");
        _arManager.PlayConnectionAnimation();
        yield return new WaitForSeconds(4f);

        Log("3. Highlighting parts...");
        for (int i = 0; i < 3; i++)
        {
            _modelController.HighlightPart($"part_{i}");
            yield return new WaitForSeconds(1f);
            _modelController.DehighlightAll();
            yield return new WaitForSeconds(0.5f);
        }

        Log("4. Resetting model...");
        _arManager.ResetModel();
        yield return new WaitForSeconds(1f);

        Log("AR Scenario Complete!");
    }

    private System.Collections.IEnumerator RunVRScenarioCoroutine()
    {
        Log("1. Resetting model...");
        _vrManager.ResetModelVR();
        yield return new WaitForSeconds(1f);

        Log("2. Highlighting parts...");
        _vrManager.HighlightPartVR("vr_part_1");
        yield return new WaitForSeconds(2f);

        Log("3. Playing animation...");
        _modelController.PlayConnectionAnimation();
        yield return new WaitForSeconds(4f);

        Log("4. Resetting...");
        _vrManager.ResetModelVR();
        yield return new WaitForSeconds(1f);

        Log("VR Scenario Complete!");
    }

    private void Log(string message)
    {
        string timestamp = System.DateTime.Now.ToString("HH:mm:ss");
        string logMessage = $"[{timestamp}] {message}";

        if (scenarioOutputText != null)
        {
            scenarioOutputText.text += logMessage + "\n";
        }

        Debug.Log(logMessage);
        Logger.Instance.Log(logMessage, "TestScenario");
    }

    public void ClearLog()
    {
        if (scenarioOutputText != null)
        {
            scenarioOutputText.text = "";
        }
    }
}
