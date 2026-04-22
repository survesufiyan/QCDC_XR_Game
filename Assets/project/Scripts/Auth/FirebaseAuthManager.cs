using System;
using System.Collections;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;

/// <summary>
/// Handles Firebase authentication for the application
/// Manages login, logout, and user session
/// </summary>
public class FirebaseAuthManager : MonoBehaviour
{
    private static FirebaseAuthManager _instance;
    private FirebaseAuth _firebaseAuth;
    private FirebaseUser _currentUser;

    public delegate void AuthStateChanged(bool isLoggedIn);
    public static event AuthStateChanged OnAuthStateChanged;

    public delegate void AuthError(string error);
    public static event AuthError OnAuthError;

    public static FirebaseAuthManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<FirebaseAuthManager>();
                if (_instance == null)
                {
                    GameObject authGO = new GameObject("FirebaseAuthManager");
                    _instance = authGO.AddComponent<FirebaseAuthManager>();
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

    private void Start()
    {
        InitializeFirebase();
    }

    private void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                _firebaseAuth = FirebaseAuth.DefaultInstance;
                _currentUser = _firebaseAuth.CurrentUser;
                
                if (_currentUser != null)
                {
                    Logger.Instance.Log($"User already logged in: {_currentUser.Email}", "Auth");
                    OnAuthStateChanged?.Invoke(true);
                }
                else
                {
                    Logger.Instance.Log("No user logged in", "Auth");
                    OnAuthStateChanged?.Invoke(false);
                }
            }
            else
            {
                Logger.Instance.LogError($"Failed to resolve Firebase dependencies: {dependencyStatus}", "Auth");
                OnAuthError?.Invoke("Firebase dependencies not available");
            }
        });
    }

    /// <summary>
    /// Register a new user with email and password
    /// </summary>
    public void RegisterUser(string email, string password, string displayName, Action<bool> callback)
    {
        if (_firebaseAuth == null)
        {
            Logger.Instance.LogError("Firebase not initialized", "Auth");
            callback?.Invoke(false);
            return;
        }

        _firebaseAuth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Logger.Instance.LogWarning("Registration canceled", "Auth");
                OnAuthError?.Invoke("Registration canceled");
                callback?.Invoke(false);
            }
            else if (task.IsFaulted)
            {
                Logger.Instance.LogError($"Registration failed: {task.Exception}", "Auth");
                OnAuthError?.Invoke(task.Exception?.ToString() ?? "Registration failed");
                callback?.Invoke(false);
            }
            else
            {
                _currentUser = task.Result;
                Logger.Instance.Log($"User registered successfully: {email}", "Auth");
                
                // Set display name
                UserProfile profile = new UserProfile { DisplayName = displayName };
                _currentUser.UpdateUserProfileAsync(profile).ContinueWithOnMainThread(profileTask =>
                {
                    if (!profileTask.IsFaulted)
                    {
                        Logger.Instance.Log("Display name set successfully", "Auth");
                        SaveUserToDatabase(email, displayName);
                        callback?.Invoke(true);
                    }
                });
            }
        });
    }

    /// <summary>
    /// Login user with email and password
    /// </summary>
    public void LoginUser(string email, string password, Action<bool> callback)
    {
        if (_firebaseAuth == null)
        {
            Logger.Instance.LogError("Firebase not initialized", "Auth");
            callback?.Invoke(false);
            return;
        }

        _firebaseAuth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Logger.Instance.LogWarning("Login canceled", "Auth");
                OnAuthError?.Invoke("Login canceled");
                callback?.Invoke(false);
            }
            else if (task.IsFaulted)
            {
                Logger.Instance.LogError($"Login failed: {task.Exception}", "Auth");
                OnAuthError?.Invoke("Invalid email or password");
                callback?.Invoke(false);
            }
            else
            {
                _currentUser = task.Result;
                Logger.Instance.Log($"User logged in successfully: {email}", "Auth");
                
                // Update user data in local storage
                var userData = DataManager.Instance.GetCurrentUser();
                userData.userId = _currentUser.UserId;
                userData.email = _currentUser.Email;
                userData.displayName = _currentUser.DisplayName;
                userData.lastLogin = DateTime.Now;
                userData.isLoggedIn = true;
                DataManager.Instance.SetCurrentUser(userData);
                
                APIManager.Instance.SetAuthToken(_currentUser.UserId);
                OnAuthStateChanged?.Invoke(true);
                callback?.Invoke(true);
            }
        });
    }

    /// <summary>
    /// Logout current user
    /// </summary>
    public void LogoutUser()
    {
        if (_firebaseAuth != null)
        {
            _firebaseAuth.SignOut();
            _currentUser = null;
            
            var userData = DataManager.Instance.GetCurrentUser();
            userData.isLoggedIn = false;
            DataManager.Instance.SetCurrentUser(userData);
            
            Logger.Instance.Log("User logged out", "Auth");
            OnAuthStateChanged?.Invoke(false);
        }
    }

    /// <summary>
    /// Send password reset email
    /// </summary>
    public void SendPasswordResetEmail(string email, Action<bool> callback)
    {
        if (_firebaseAuth == null)
        {
            callback?.Invoke(false);
            return;
        }

        _firebaseAuth.SendPasswordResetEmailAsync(email).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Logger.Instance.LogError($"Failed to send reset email: {task.Exception}", "Auth");
                OnAuthError?.Invoke("Failed to send password reset email");
                callback?.Invoke(false);
            }
            else
            {
                Logger.Instance.Log($"Password reset email sent to {email}", "Auth");
                callback?.Invoke(true);
            }
        });
    }

    /// <summary>
    /// Save user information to database (Firebase Realtime Database or Firestore)
    /// </summary>
    private void SaveUserToDatabase(string email, string displayName)
    {
        // This would integrate with Firestore or Realtime Database
        // For now, we store locally
        var userData = new DataManager.UserData
        {
            userId = _currentUser.UserId,
            email = email,
            displayName = displayName,
            role = "trainee",
            lastLogin = DateTime.Now,
            isLoggedIn = true
        };
        DataManager.Instance.SetCurrentUser(userData);
    }

    public FirebaseUser GetCurrentUser()
    {
        return _currentUser;
    }

    public bool IsLoggedIn()
    {
        return _currentUser != null;
    }

    public string GetUserEmail()
    {
        return _currentUser?.Email ?? "";
    }

    public string GetDisplayName()
    {
        return _currentUser?.DisplayName ?? "User";
    }
}
