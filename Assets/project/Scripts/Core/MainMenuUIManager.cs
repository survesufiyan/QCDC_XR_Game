using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Main menu UI manager after authentication
/// </summary>
public class MainMenuUIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI userNameText;
    [SerializeField] private Button arModeButton;
    [SerializeField] private Button vrModeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button logoutButton;
    [SerializeField] private Button creditsButton;

    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle notificationsToggle;
    [SerializeField] private Button closeSettingsButton;

    private void Start()
    {
        SetupUI();
        UpdateUserInfo();
    }

    private void SetupUI()
    {
        arModeButton.onClick.AddListener(LaunchARMode);
        vrModeButton.onClick.AddListener(LaunchVRMode);
        settingsButton.onClick.AddListener(ShowSettings);
        logoutButton.onClick.AddListener(HandleLogout);
        creditsButton.onClick.AddListener(ShowCredits);
        closeSettingsButton.onClick.AddListener(HideSettings);

        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        notificationsToggle.onValueChanged.AddListener(OnNotificationsChanged);

        LoadSettings();
    }

    private void UpdateUserInfo()
    {
        string displayName = FirebaseAuthManager.Instance.GetDisplayName();
        userNameText.text = $"Welcome, {displayName}!";
        Logger.Instance.Log($"Main menu loaded for user: {displayName}", "UI");
    }

    private void LaunchARMode()
    {
        Logger.Instance.Log("Launching AR mode", "UI");
        UnityEngine.SceneManagement.SceneManager.LoadScene("ARScene");
    }

    private void LaunchVRMode()
    {
        Logger.Instance.Log("Launching VR mode", "UI");
        UnityEngine.SceneManagement.SceneManager.LoadScene("VRScene");
    }

    private void ShowSettings()
    {
        settingsPanel.SetActive(true);
        LoadSettings();
    }

    private void HideSettings()
    {
        settingsPanel.SetActive(false);
    }

    private void LoadSettings()
    {
        var prefs = DataManager.Instance.GetPreferences();
        volumeSlider.value = prefs.masterVolume;
        sfxSlider.value = prefs.sfxVolume;
        notificationsToggle.isOn = prefs.notificationsEnabled;
    }

    private void OnVolumeChanged(float value)
    {
        var prefs = DataManager.Instance.GetPreferences();
        prefs.masterVolume = value;
        DataManager.Instance.SetPreferences(prefs);
        AudioListener.volume = value;
    }

    private void OnSFXChanged(float value)
    {
        var prefs = DataManager.Instance.GetPreferences();
        prefs.sfxVolume = value;
        DataManager.Instance.SetPreferences(prefs);
    }

    private void OnNotificationsChanged(bool value)
    {
        var prefs = DataManager.Instance.GetPreferences();
        prefs.notificationsEnabled = value;
        DataManager.Instance.SetPreferences(prefs);
    }

    private void HandleLogout()
    {
        FirebaseAuthManager.Instance.LogoutUser();
        Logger.Instance.Log("User logged out from main menu", "UI");
        UnityEngine.SceneManagement.SceneManager.LoadScene("LoginScene");
    }

    private void ShowCredits()
    {
        Logger.Instance.Log("Credits screen opened", "UI");
        // Show credits panel or navigate to credits scene
    }
}
