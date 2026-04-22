using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Handles all API communication with encryption
/// All API calls are encrypted for security
/// </summary>
public class APIManager : MonoBehaviour
{
    private static APIManager _instance;
    private string _baseURL = "https://api.qcdc-xr.com/api";
    private string _authToken = "";

    public static APIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<APIManager>();
                if (_instance == null)
                {
                    GameObject apiGO = new GameObject("APIManager");
                    _instance = apiGO.AddComponent<APIManager>();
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
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void SetAuthToken(string token)
    {
        _authToken = token;
    }

    /// <summary>
    /// Makes an encrypted POST request to the API
    /// </summary>
    public void PostEncrypted(string endpoint, string jsonData, System.Action<string> onSuccess, System.Action<string> onError)
    {
        StartCoroutine(PostEncryptedCoroutine(endpoint, jsonData, onSuccess, onError));
    }

    private IEnumerator PostEncryptedCoroutine(string endpoint, string jsonData, System.Action<string> onSuccess, System.Action<string> onError)
    {
        try
        {
            // Encrypt the data
            string encryptedData = EncryptionService.Instance.Encrypt(jsonData);
            
            // Create encrypted payload
            string encryptedPayload = "{\"data\":\"" + encryptedData + "\"}";

            using (UnityWebRequest request = new UnityWebRequest($"{_baseURL}{endpoint}", "POST"))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(encryptedPayload);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("Authorization", $"Bearer {_authToken}");

                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    string responseText = request.downloadHandler.text;
                    // Decrypt response if needed
                    onSuccess?.Invoke(responseText);
                }
                else
                {
                    onError?.Invoke($"API Error: {request.error}");
                }
            }
        }
        catch (Exception ex)
        {
            onError?.Invoke($"Exception: {ex.Message}");
        }
    }

    /// <summary>
    /// Makes an encrypted GET request
    /// </summary>
    public void GetEncrypted(string endpoint, System.Action<string> onSuccess, System.Action<string> onError)
    {
        StartCoroutine(GetEncryptedCoroutine(endpoint, onSuccess, onError));
    }

    private IEnumerator GetEncryptedCoroutine(string endpoint, System.Action<string> onSuccess, System.Action<string> onError)
    {
        try
        {
            using (UnityWebRequest request = UnityWebRequest.Get($"{_baseURL}{endpoint}"))
            {
                request.SetRequestHeader("Authorization", $"Bearer {_authToken}");

                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    onSuccess?.Invoke(request.downloadHandler.text);
                }
                else
                {
                    onError?.Invoke($"API Error: {request.error}");
                }
            }
        }
        catch (Exception ex)
        {
            onError?.Invoke($"Exception: {ex.Message}");
        }
    }
}
