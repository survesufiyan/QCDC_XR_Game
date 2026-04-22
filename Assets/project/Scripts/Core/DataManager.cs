using UnityEngine;
using System;

/// <summary>
/// Manages user data and application preferences
/// Handles secure data persistence
/// </summary>
public class DataManager : MonoBehaviour
{
    private static DataManager _instance;

    [System.Serializable]
    public class UserData
    {
        public string userId;
        public string email;
        public string displayName;
        public string role;
        public DateTime lastLogin;
        public bool isLoggedIn;
    }

    [System.Serializable]
    public class AppPreferences
    {
        public float masterVolume = 1f;
        public float sfxVolume = 0.8f;
        public bool notificationsEnabled = true;
        public string selectedLanguage = "en";
    }

    private UserData _currentUser;
    private AppPreferences _preferences;

    public static DataManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<DataManager>();
                if (_instance == null)
                {
                    GameObject dataGO = new GameObject("DataManager");
                    _instance = dataGO.AddComponent<DataManager>();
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
            LoadData();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void LoadData()
    {
        LoadUserData();
        LoadPreferences();
    }

    public void LoadUserData()
    {
        string encryptedUserData = PlayerPrefs.GetString("user_data", "");
        if (!string.IsNullOrEmpty(encryptedUserData))
        {
            try
            {
                string decryptedData = EncryptionService.Instance.Decrypt(encryptedUserData);
                _currentUser = JsonUtility.FromJson<UserData>(decryptedData);
            }
            catch
            {
                _currentUser = new UserData();
            }
        }
        else
        {
            _currentUser = new UserData();
        }
    }

    public void LoadPreferences()
    {
        string prefsJson = PlayerPrefs.GetString("app_preferences", "");
        if (!string.IsNullOrEmpty(prefsJson))
        {
            _preferences = JsonUtility.FromJson<AppPreferences>(prefsJson);
        }
        else
        {
            _preferences = new AppPreferences();
        }
    }

    public void SaveUserData()
    {
        try
        {
            string userData = JsonUtility.ToJson(_currentUser);
            string encryptedData = EncryptionService.Instance.Encrypt(userData);
            PlayerPrefs.SetString("user_data", encryptedData);
            PlayerPrefs.Save();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to save user data: {ex.Message}");
        }
    }

    public void SavePreferences()
    {
        string prefsJson = JsonUtility.ToJson(_preferences);
        PlayerPrefs.SetString("app_preferences", prefsJson);
        PlayerPrefs.Save();
    }

    public UserData GetCurrentUser()
    {
        return _currentUser;
    }

    public void SetCurrentUser(UserData user)
    {
        _currentUser = user;
        SaveUserData();
    }

    public AppPreferences GetPreferences()
    {
        return _preferences;
    }

    public void SetPreferences(AppPreferences prefs)
    {
        _preferences = prefs;
        SavePreferences();
    }

    public void ClearAllData()
    {
        _currentUser = new UserData();
        _preferences = new AppPreferences();
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
