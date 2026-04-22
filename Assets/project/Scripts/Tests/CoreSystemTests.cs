using UnityEngine;
using NUnit.Framework;
using System.Collections.Generic;

/// <summary>
/// Unit tests for EncryptionService
/// Verifies encryption and decryption functionality
/// </summary>
public class EncryptionServiceTests
{
    private EncryptionService _encryptionService;

    [SetUp]
    public void Setup()
    {
        GameObject encryptionGO = new GameObject("EncryptionServiceTest");
        _encryptionService = encryptionGO.AddComponent<EncryptionService>();
    }

    [TearDown]
    public void Teardown()
    {
        Object.Destroy(_encryptionService.gameObject);
    }

    [Test]
    public void Encrypt_WithPlainText_ReturnsEncryptedData()
    {
        // Arrange
        string plaintext = "test data";

        // Act
        string encrypted = _encryptionService.Encrypt(plaintext);

        // Assert
        Assert.IsNotNull(encrypted);
        Assert.AreNotEqual(plaintext, encrypted);
        Assert.IsNotEmpty(encrypted);
    }

    [Test]
    public void Decrypt_WithEncryptedData_ReturnsOriginalText()
    {
        // Arrange
        string plaintext = "test data";
        string encrypted = _encryptionService.Encrypt(plaintext);

        // Act
        string decrypted = _encryptionService.Decrypt(encrypted);

        // Assert
        Assert.AreEqual(plaintext, decrypted);
    }

    [Test]
    public void Encrypt_WithEmpty_ReturnsEncryptedEmpty()
    {
        // Arrange
        string plaintext = "";

        // Act
        string encrypted = _encryptionService.Encrypt(plaintext);

        // Assert
        Assert.IsNotNull(encrypted);
    }

    [Test]
    public void Encrypt_WithLongText_ReturnsValid()
    {
        // Arrange
        string longText = new string('a', 1000);

        // Act
        string encrypted = _encryptionService.Encrypt(longText);
        string decrypted = _encryptionService.Decrypt(encrypted);

        // Assert
        Assert.AreEqual(longText, decrypted);
    }

    [Test]
    public void GenerateHash_WithData_ReturnsConsistentHash()
    {
        // Arrange
        string data = "test data";

        // Act
        string hash1 = _encryptionService.GenerateHash(data);
        string hash2 = _encryptionService.GenerateHash(data);

        // Assert
        Assert.AreEqual(hash1, hash2);
    }

    [Test]
    public void GenerateHash_WithDifferentData_ReturnsDifferentHash()
    {
        // Arrange
        string data1 = "test data 1";
        string data2 = "test data 2";

        // Act
        string hash1 = _encryptionService.GenerateHash(data1);
        string hash2 = _encryptionService.GenerateHash(data2);

        // Assert
        Assert.AreNotEqual(hash1, hash2);
    }
}

/// <summary>
/// Unit tests for DataManager
/// Verifies data persistence and retrieval
/// </summary>
public class DataManagerTests
{
    private DataManager _dataManager;

    [SetUp]
    public void Setup()
    {
        GameObject dataGO = new GameObject("DataManagerTest");
        _dataManager = dataGO.AddComponent<DataManager>();
    }

    [TearDown]
    public void Teardown()
    {
        PlayerPrefs.DeleteAll();
        Object.Destroy(_dataManager.gameObject);
    }

    [Test]
    public void SetCurrentUser_WithValidData_SavesAndRetrieves()
    {
        // Arrange
        var user = new DataManager.UserData
        {
            userId = "test123",
            email = "test@example.com",
            displayName = "Test User",
            isLoggedIn = true
        };

        // Act
        _dataManager.SetCurrentUser(user);
        var retrieved = _dataManager.GetCurrentUser();

        // Assert
        Assert.AreEqual(user.userId, retrieved.userId);
        Assert.AreEqual(user.email, retrieved.email);
        Assert.AreEqual(user.displayName, retrieved.displayName);
    }

    [Test]
    public void SetPreferences_WithValidData_SavesAndRetrieves()
    {
        // Arrange
        var prefs = new DataManager.AppPreferences
        {
            masterVolume = 0.5f,
            sfxVolume = 0.8f,
            notificationsEnabled = false
        };

        // Act
        _dataManager.SetPreferences(prefs);
        var retrieved = _dataManager.GetPreferences();

        // Assert
        Assert.AreEqual(prefs.masterVolume, retrieved.masterVolume);
        Assert.AreEqual(prefs.sfxVolume, retrieved.sfxVolume);
        Assert.AreEqual(prefs.notificationsEnabled, retrieved.notificationsEnabled);
    }

    [Test]
    public void ClearAllData_RemovesAllStoredData()
    {
        // Arrange
        var user = new DataManager.UserData { userId = "test123" };
        _dataManager.SetCurrentUser(user);

        // Act
        _dataManager.ClearAllData();
        var retrieved = _dataManager.GetCurrentUser();

        // Assert
        Assert.AreEqual("", retrieved.userId);
    }

    [Test]
    public void GetPreferences_WithNoData_ReturnsDefaults()
    {
        // Act
        var prefs = _dataManager.GetPreferences();

        // Assert
        Assert.AreEqual(1f, prefs.masterVolume);
        Assert.AreEqual(0.8f, prefs.sfxVolume);
        Assert.IsTrue(prefs.notificationsEnabled);
    }
}

/// <summary>
/// Unit tests for QCDCModelController
/// Verifies model interaction functionality
/// </summary>
public class QCDCModelControllerTests
{
    private GameObject _modelGO;
    private QCDCModelController _modelController;

    [SetUp]
    public void Setup()
    {
        _modelGO = new GameObject("QCDCModel");
        _modelController = _modelGO.AddComponent<QCDCModelController>();
    }

    [TearDown]
    public void Teardown()
    {
        Object.Destroy(_modelGO);
    }

    [Test]
    public void HighlightPart_WithValidPartName_HighlightsCorrectPart()
    {
        // This test requires model parts to be set up in the controller
        // For now, we verify the method doesn't throw
        
        // Act & Assert
        Assert.DoesNotThrow(() => _modelController.HighlightPart("test_part"));
    }

    [Test]
    public void DehighlightAll_WithHighlightedParts_ClearesHighlight()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _modelController.DehighlightAll());
    }

    [Test]
    public void ResetModel_WithAnyState_ResetsSuccessfully()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _modelController.ResetModel());
    }

    [Test]
    public void IsAnimatingConnection_WithoutAnimation_ReturnsFalse()
    {
        // Act
        bool isAnimating = _modelController.IsAnimatingConnection();

        // Assert
        Assert.IsFalse(isAnimating);
    }

    [Test]
    public void GetModelParts_ReturnsValidList()
    {
        // Act
        var parts = _modelController.GetModelParts();

        // Assert
        Assert.IsNotNull(parts);
        Assert.IsInstanceOf<List<QCDCModelController.ModelPart>>(parts);
    }
}

/// <summary>
/// Unit tests for Logger
/// Verifies logging functionality
/// </summary>
public class LoggerTests
{
    private Logger _logger;

    [SetUp]
    public void Setup()
    {
        GameObject loggerGO = new GameObject("LoggerTest");
        _logger = loggerGO.AddComponent<Logger>();
    }

    [TearDown]
    public void Teardown()
    {
        Object.Destroy(_logger.gameObject);
    }

    [Test]
    public void Log_WithMessage_DoesNotThrow()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _logger.Log("Test message", "TestCategory"));
    }

    [Test]
    public void LogWarning_WithMessage_DoesNotThrow()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _logger.LogWarning("Test warning", "TestCategory"));
    }

    [Test]
    public void LogError_WithMessage_DoesNotThrow()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _logger.LogError("Test error", "TestCategory"));
    }
}
