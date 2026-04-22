using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Test manager for running manual tests on VR/AR systems
/// Provides UI for testing individual features
/// </summary>
public class TestManager : MonoBehaviour
{
    [System.Serializable]
    public class TestResult
    {
        public string testName;
        public bool passed;
        public string message;
        public float duration;
    }

    [SerializeField] private Canvas testCanvas;
    [SerializeField] private TextMeshProUGUI testOutputText;
    [SerializeField] private ScrollRect testScrollRect;

    private List<TestResult> _testResults = new List<TestResult>();
    private EncryptionService _encryptionService;
    private DataManager _dataManager;
    private QCDCModelController _modelController;
    private ARInteractionManager _arManager;
    private VRInteractionManager _vrManager;

    private void Start()
    {
        InitializeServices();
        SetupTestUI();
    }

    private void InitializeServices()
    {
        _encryptionService = EncryptionService.Instance;
        _dataManager = DataManager.Instance;
        _modelController = FindObjectOfType<QCDCModelController>();
        _arManager = FindObjectOfType<ARInteractionManager>();
        _vrManager = FindObjectOfType<VRInteractionManager>();

        Logger.Instance.Log("Test Manager initialized", "Testing");
    }

    private void SetupTestUI()
    {
        if (testOutputText != null)
        {
            testOutputText.text = "Test System Ready\n";
        }
    }

    public void RunAllTests()
    {
        _testResults.Clear();
        
        // Core System Tests
        TestEncryptionService();
        TestDataManager();
        TestLogger();
        TestAPIManager();

        // AR/VR Tests
        TestModelController();
        TestARSystem();
        TestVRSystem();

        // Integration Tests
        TestAuthenticationFlow();
        TestDataPersistence();
        TestEncryption();

        DisplayTestResults();
    }

    #region Core System Tests

    private void TestEncryptionService()
    {
        if (_encryptionService == null)
        {
            AddResult("EncryptionService", false, "Service not initialized");
            return;
        }

        try
        {
            string original = "Test Encryption Data";
            string encrypted = _encryptionService.Encrypt(original);
            string decrypted = _encryptionService.Decrypt(encrypted);

            bool passed = original == decrypted && encrypted != original;
            AddResult("EncryptionService - Encrypt/Decrypt", passed, 
                passed ? "Encryption working correctly" : "Encryption/Decryption mismatch");
        }
        catch (System.Exception ex)
        {
            AddResult("EncryptionService", false, $"Exception: {ex.Message}");
        }
    }

    private void TestDataManager()
    {
        if (_dataManager == null)
        {
            AddResult("DataManager", false, "Service not initialized");
            return;
        }

        try
        {
            var userData = new DataManager.UserData
            {
                userId = "test_user_123",
                email = "test@example.com",
                displayName = "Test User"
            };

            _dataManager.SetCurrentUser(userData);
            var retrieved = _dataManager.GetCurrentUser();

            bool passed = retrieved.userId == userData.userId;
            AddResult("DataManager - Save/Load User", passed,
                passed ? "User data saved and retrieved correctly" : "User data mismatch");
        }
        catch (System.Exception ex)
        {
            AddResult("DataManager", false, $"Exception: {ex.Message}");
        }
    }

    private void TestLogger()
    {
        try
        {
            Logger.Instance.Log("Test log message", "TestCategory");
            Logger.Instance.LogWarning("Test warning", "TestCategory");
            Logger.Instance.LogError("Test error", "TestCategory");

            AddResult("Logger", true, "All log levels working");
        }
        catch (System.Exception ex)
        {
            AddResult("Logger", false, $"Exception: {ex.Message}");
        }
    }

    private void TestAPIManager()
    {
        try
        {
            APIManager.Instance.SetAuthToken("test_token_123");
            AddResult("APIManager - Token Management", true, "Token set successfully");
        }
        catch (System.Exception ex)
        {
            AddResult("APIManager", false, $"Exception: {ex.Message}");
        }
    }

    #endregion

    #region AR/VR Tests

    private void TestModelController()
    {
        if (_modelController == null)
        {
            AddResult("QCDCModelController", false, "Model controller not found in scene");
            return;
        }

        try
        {
            _modelController.HighlightPart("test_part");
            _modelController.DehighlightAll();
            _modelController.ResetModel();

            AddResult("QCDCModelController - Interactions", true, "All model interactions working");
        }
        catch (System.Exception ex)
        {
            AddResult("QCDCModelController", false, $"Exception: {ex.Message}");
        }
    }

    private void TestARSystem()
    {
        if (_arManager == null)
        {
            AddResult("ARInteractionManager", false, "AR Manager not found in scene");
            return;
        }

        try
        {
            _arManager.EnableInteraction(true);
            _arManager.PlayConnectionAnimation();
            _arManager.ResetModel();

            AddResult("ARInteractionManager", true, "All AR interactions working");
        }
        catch (System.Exception ex)
        {
            AddResult("ARInteractionManager", false, $"Exception: {ex.Message}");
        }
    }

    private void TestVRSystem()
    {
        if (_vrManager == null)
        {
            AddResult("VRInteractionManager", false, "VR Manager not found in scene");
            return;
        }

        try
        {
            _vrManager.HighlightPartVR("test_part");
            _vrManager.ResetModelVR();

            AddResult("VRInteractionManager", true, "All VR interactions working");
        }
        catch (System.Exception ex)
        {
            AddResult("VRInteractionManager", false, $"Exception: {ex.Message}");
        }
    }

    #endregion

    #region Integration Tests

    private void TestAuthenticationFlow()
    {
        try
        {
            bool isLoggedIn = FirebaseAuthManager.Instance.IsLoggedIn();
            AddResult("Authentication - Login Status", true, 
                $"Login status: {isLoggedIn}");
        }
        catch (System.Exception ex)
        {
            AddResult("Authentication Flow", false, $"Exception: {ex.Message}");
        }
    }

    private void TestDataPersistence()
    {
        try
        {
            var prefs = DataManager.Instance.GetPreferences();
            bool hasValidPrefs = prefs.masterVolume >= 0 && prefs.masterVolume <= 1;

            AddResult("Data Persistence - Preferences", hasValidPrefs,
                hasValidPrefs ? $"Volume: {prefs.masterVolume}" : "Invalid preference values");
        }
        catch (System.Exception ex)
        {
            AddResult("Data Persistence", false, $"Exception: {ex.Message}");
        }
    }

    private void TestEncryption()
    {
        try
        {
            string testJson = "{\"user\":\"test\",\"id\":123}";
            string encrypted = EncryptionService.Instance.Encrypt(testJson);
            string hash = EncryptionService.Instance.GenerateHash(testJson);

            bool encryptionWorks = encrypted != testJson && !string.IsNullOrEmpty(encrypted);
            bool hashWorks = !string.IsNullOrEmpty(hash);

            AddResult("Encryption - JSON", encryptionWorks && hashWorks,
                encryptionWorks && hashWorks ? "Encryption and hashing working" : "Encryption failed");
        }
        catch (System.Exception ex)
        {
            AddResult("Encryption Test", false, $"Exception: {ex.Message}");
        }
    }

    #endregion

    private void AddResult(string testName, bool passed, string message)
    {
        var result = new TestResult
        {
            testName = testName,
            passed = passed,
            message = message,
            duration = 0f
        };

        _testResults.Add(result);
        Logger.Instance.Log($"Test {testName}: {(passed ? "PASSED" : "FAILED")} - {message}", "Testing");
    }

    private void DisplayTestResults()
    {
        string output = "=== TEST RESULTS ===\n\n";
        int passed = 0;
        int failed = 0;

        foreach (var result in _testResults)
        {
            string status = result.passed ? "✓ PASS" : "✗ FAIL";
            output += $"{status}: {result.testName}\n";
            output += $"   Message: {result.message}\n\n";

            if (result.passed) passed++;
            else failed++;
        }

        output += $"\n=== SUMMARY ===\n";
        output += $"Total Tests: {_testResults.Count}\n";
        output += $"Passed: {passed}\n";
        output += $"Failed: {failed}\n";
        output += $"Success Rate: {(passed * 100 / _testResults.Count)}%\n";

        if (testOutputText != null)
        {
            testOutputText.text = output;
        }

        Debug.Log(output);
    }

    public void TestEncryptionOnly()
    {
        _testResults.Clear();
        TestEncryptionService();
        DisplayTestResults();
    }

    public void TestAROnly()
    {
        _testResults.Clear();
        TestARSystem();
        TestModelController();
        DisplayTestResults();
    }

    public void TestVROnly()
    {
        _testResults.Clear();
        TestVRSystem();
        DisplayTestResults();
    }

    public void TestDataOnly()
    {
        _testResults.Clear();
        TestDataManager();
        TestDataPersistence();
        DisplayTestResults();
    }

    public void ClearResults()
    {
        _testResults.Clear();
        if (testOutputText != null)
        {
            testOutputText.text = "Test Results Cleared\n";
        }
    }
}
