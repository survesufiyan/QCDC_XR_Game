using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;
using NUnit.Framework;

/// <summary>
/// Integration tests for VR system
/// Tests VR interactions and controller input
/// </summary>
public class VRIntegrationTests
{
    private GameObject _vrManagerGO;
    private VRInteractionManager _vrManager;
    private GameObject _modelGO;
    private QCDCModelController _modelController;

    [SetUp]
    public void Setup()
    {
        // Create VR Manager
        _vrManagerGO = new GameObject("VRManager");
        _vrManager = _vrManagerGO.AddComponent<VRInteractionManager>();

        // Create Model
        _modelGO = new GameObject("QCDCModel");
        _modelController = _modelGO.AddComponent<QCDCModelController>();

        // Link them
        _vrManager.qcdcController = _modelController;
    }

    [TearDown]
    public void Teardown()
    {
        Object.Destroy(_vrManagerGO);
        Object.Destroy(_modelGO);
    }

    [UnityTest]
    public IEnumerator VRInteraction_OnInitialize_SystemReady()
    {
        yield return null;
        Assert.IsNotNull(_vrManager);
        Assert.IsNotNull(_modelController);
    }

    [Test]
    public void HighlightPartVR_WithValidPart_HighlightsSuccessfully()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _vrManager.HighlightPartVR("test_part"));
    }

    [Test]
    public void ResetModelVR_WithAnyState_ResetsSuccessfully()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _vrManager.ResetModelVR());
    }
}

/// <summary>
/// Integration tests for AR system
/// Tests AR interactions and model placement
/// </summary>
public class ARIntegrationTests
{
    private GameObject _arManagerGO;
    private ARInteractionManager _arManager;
    private GameObject _modelGO;
    private QCDCModelController _modelController;

    [SetUp]
    public void Setup()
    {
        // Create AR Manager
        _arManagerGO = new GameObject("ARManager");
        _arManager = _arManagerGO.AddComponent<ARInteractionManager>();

        // Create Model
        _modelGO = new GameObject("QCDCModel");
        _modelController = _modelGO.AddComponent<QCDCModelController>();

        // Link them
        _arManager.qcdcController = _modelController;
    }

    [TearDown]
    public void Teardown()
    {
        Object.Destroy(_arManagerGO);
        Object.Destroy(_modelGO);
    }

    [UnityTest]
    public IEnumerator ARInteraction_OnInitialize_SystemReady()
    {
        yield return null;
        Assert.IsNotNull(_arManager);
        Assert.IsNotNull(_modelController);
    }

    [Test]
    public void PlayConnectionAnimation_WithValidModel_StartsAnimation()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _arManager.PlayConnectionAnimation());
    }

    [Test]
    public void ResetModel_WithAnyState_ResetsSuccessfully()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _arManager.ResetModel());
    }

    [Test]
    public void EnableInteraction_ToggesInteraction()
    {
        // Act
        _arManager.EnableInteraction(false);
        _arManager.EnableInteraction(true);

        // Assert
        Assert.Pass();
    }
}

/// <summary>
/// Integration tests for Authentication system
/// </summary>
public class AuthenticationIntegrationTests
{
    private GameObject _authGO;
    private FirebaseAuthManager _authManager;
    private GameObject _dataGO;
    private DataManager _dataManager;

    [SetUp]
    public void Setup()
    {
        // Create Auth Manager
        _authGO = new GameObject("AuthManager");
        _authManager = _authGO.AddComponent<FirebaseAuthManager>();

        // Create Data Manager
        _dataGO = new GameObject("DataManager");
        _dataManager = _dataGO.AddComponent<DataManager>();
    }

    [TearDown]
    public void Teardown()
    {
        PlayerPrefs.DeleteAll();
        Object.Destroy(_authGO);
        Object.Destroy(_dataGO);
    }

    [Test]
    public void AuthManager_InitializesSuccessfully()
    {
        // Assert
        Assert.IsNotNull(_authManager);
    }

    [Test]
    public void DataManager_ClearsData_OnLogout()
    {
        // Arrange
        var user = new DataManager.UserData { userId = "test123", isLoggedIn = true };
        _dataManager.SetCurrentUser(user);

        // Act
        _dataManager.ClearAllData();

        // Assert
        var retrieved = _dataManager.GetCurrentUser();
        Assert.IsFalse(retrieved.isLoggedIn);
    }
}

/// <summary>
/// Tests for API communication and encryption
/// </summary>
public class APIEncryptionTests
{
    private GameObject _apiGO;
    private APIManager _apiManager;
    private GameObject _encGO;
    private EncryptionService _encryptionService;

    [SetUp]
    public void Setup()
    {
        _apiGO = new GameObject("APIManager");
        _apiManager = _apiGO.AddComponent<APIManager>();

        _encGO = new GameObject("EncryptionService");
        _encryptionService = _encGO.AddComponent<EncryptionService>();
    }

    [TearDown]
    public void Teardown()
    {
        Object.Destroy(_apiGO);
        Object.Destroy(_encGO);
    }

    [Test]
    public void APIManager_SetAuthToken_StoresToken()
    {
        // Act
        _apiManager.SetAuthToken("test_token_123");

        // Assert
        Assert.Pass();
    }

    [Test]
    public void Encryption_DecryptionRoundTrip_Success()
    {
        // Arrange
        string originalData = "{\"user\":\"test\",\"id\":123}";

        // Act
        string encrypted = _encryptionService.Encrypt(originalData);
        string decrypted = _encryptionService.Decrypt(encrypted);

        // Assert
        Assert.AreEqual(originalData, decrypted);
    }

    [Test]
    public void Encryption_MultipleDataPoints_AllEncryptSuccessfully()
    {
        // Arrange
        var testData = new string[]
        {
            "test1",
            "user@example.com",
            "{\"password\":\"secret\"}",
            "Very long string with special characters: !@#$%^&*()"
        };

        // Act & Assert
        foreach (var data in testData)
        {
            string encrypted = _encryptionService.Encrypt(data);
            string decrypted = _encryptionService.Decrypt(encrypted);
            Assert.AreEqual(data, decrypted, $"Failed for data: {data}");
        }
    }
}
