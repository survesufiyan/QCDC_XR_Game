using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages the Authentication UI
/// Handles login, registration, and password reset screens
/// </summary>
public class AuthUIManager : MonoBehaviour
{
    [SerializeField] private GameObject loginPanel;
    [SerializeField] private GameObject registerPanel;
    [SerializeField] private GameObject resetPasswordPanel;
    [SerializeField] private GameObject loadingPanel;

    [SerializeField] private TMP_InputField loginEmailInput;
    [SerializeField] private TMP_InputField loginPasswordInput;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button registerToggleButton;
    [SerializeField] private Button forgotPasswordButton;

    [SerializeField] private TMP_InputField registerEmailInput;
    [SerializeField] private TMP_InputField registerPasswordInput;
    [SerializeField] private TMP_InputField registerConfirmPasswordInput;
    [SerializeField] private TMP_InputField registerDisplayNameInput;
    [SerializeField] private Button registerSubmitButton;
    [SerializeField] private Button backToLoginButton;

    [SerializeField] private TMP_InputField resetEmailInput;
    [SerializeField] private Button resetPasswordSubmitButton;
    [SerializeField] private Button backToLoginFromResetButton;

    [SerializeField] private TextMeshProUGUI errorMessageText;
    [SerializeField] private TextMeshProUGUI successMessageText;

    [SerializeField] private CanvasGroup mainCanvasGroup;
    [SerializeField] private float fadeDuration = 0.3f;

    private void Start()
    {
        SetupUI();
        ShowLoginPanel();
    }

    private void SetupUI()
    {
        // Login panel buttons
        loginButton.onClick.AddListener(HandleLogin);
        registerToggleButton.onClick.AddListener(ShowRegisterPanel);
        forgotPasswordButton.onClick.AddListener(ShowResetPasswordPanel);

        // Register panel buttons
        registerSubmitButton.onClick.AddListener(HandleRegister);
        backToLoginButton.onClick.AddListener(ShowLoginPanel);

        // Reset password panel buttons
        resetPasswordSubmitButton.onClick.AddListener(HandlePasswordReset);
        backToLoginFromResetButton.onClick.AddListener(ShowLoginPanel);

        // Clear input fields
        ClearInputFields();

        // Subscribe to auth events
        FirebaseAuthManager.OnAuthStateChanged += OnAuthStateChanged;
        FirebaseAuthManager.OnAuthError += OnAuthError;
    }

    private void OnDestroy()
    {
        FirebaseAuthManager.OnAuthStateChanged -= OnAuthStateChanged;
        FirebaseAuthManager.OnAuthError -= OnAuthError;
    }

    private void HandleLogin()
    {
        string email = loginEmailInput.text.Trim();
        string password = loginPasswordInput.text;

        if (!ValidateEmail(email))
        {
            ShowErrorMessage("Please enter a valid email address");
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            ShowErrorMessage("Please enter your password");
            return;
        }

        ShowLoadingPanel(true);
        FirebaseAuthManager.Instance.LoginUser(email, password, (success) =>
        {
            ShowLoadingPanel(false);
            if (success)
            {
                ShowSuccessMessage("Login successful!");
                StartCoroutine(TransitionToMainScene());
            }
        });
    }

    private void HandleRegister()
    {
        string email = registerEmailInput.text.Trim();
        string password = registerPasswordInput.text;
        string confirmPassword = registerConfirmPasswordInput.text;
        string displayName = registerDisplayNameInput.text.Trim();

        if (!ValidateEmail(email))
        {
            ShowErrorMessage("Please enter a valid email address");
            return;
        }

        if (password.Length < 6)
        {
            ShowErrorMessage("Password must be at least 6 characters long");
            return;
        }

        if (password != confirmPassword)
        {
            ShowErrorMessage("Passwords do not match");
            return;
        }

        if (string.IsNullOrEmpty(displayName))
        {
            ShowErrorMessage("Please enter your name");
            return;
        }

        ShowLoadingPanel(true);
        FirebaseAuthManager.Instance.RegisterUser(email, password, displayName, (success) =>
        {
            ShowLoadingPanel(false);
            if (success)
            {
                ShowSuccessMessage("Registration successful! Please log in.");
                ClearInputFields();
                ShowLoginPanel();
            }
        });
    }

    private void HandlePasswordReset()
    {
        string email = resetEmailInput.text.Trim();

        if (!ValidateEmail(email))
        {
            ShowErrorMessage("Please enter a valid email address");
            return;
        }

        ShowLoadingPanel(true);
        FirebaseAuthManager.Instance.SendPasswordResetEmail(email, (success) =>
        {
            ShowLoadingPanel(false);
            if (success)
            {
                ShowSuccessMessage("Password reset email sent! Check your email.");
                StartCoroutine(TransitionWithDelay(() => ShowLoginPanel(), 2f));
            }
        });
    }

    private void ShowLoginPanel()
    {
        FadePanel(loginPanel, true);
        FadePanel(registerPanel, false);
        FadePanel(resetPasswordPanel, false);
    }

    private void ShowRegisterPanel()
    {
        ClearInputFields();
        FadePanel(loginPanel, false);
        FadePanel(registerPanel, true);
        FadePanel(resetPasswordPanel, false);
    }

    private void ShowResetPasswordPanel()
    {
        ClearInputFields();
        FadePanel(loginPanel, false);
        FadePanel(registerPanel, false);
        FadePanel(resetPasswordPanel, true);
    }

    private void ShowLoadingPanel(bool show)
    {
        loadingPanel.SetActive(show);
    }

    private void FadePanel(GameObject panel, bool show)
    {
        CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = panel.AddComponent<CanvasGroup>();
        }

        panel.SetActive(true);
        StartCoroutine(FadePanelCoroutine(canvasGroup, show ? 1f : 0f));
    }

    private IEnumerator FadePanelCoroutine(CanvasGroup canvasGroup, float targetAlpha)
    {
        float elapsedTime = 0f;
        float startAlpha = canvasGroup.alpha;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        if (targetAlpha == 0f)
        {
            canvasGroup.gameObject.SetActive(false);
        }
    }

    private void ShowErrorMessage(string message)
    {
        errorMessageText.text = message;
        errorMessageText.gameObject.SetActive(true);
        StartCoroutine(HideMessageAfterDelay(errorMessageText, 3f));
        Logger.Instance.LogWarning(message, "UI");
    }

    private void ShowSuccessMessage(string message)
    {
        successMessageText.text = message;
        successMessageText.gameObject.SetActive(true);
        StartCoroutine(HideMessageAfterDelay(successMessageText, 2f));
    }

    private IEnumerator HideMessageAfterDelay(TextMeshProUGUI messageText, float delay)
    {
        yield return new WaitForSeconds(delay);
        messageText.gameObject.SetActive(false);
    }

    private IEnumerator TransitionToMainScene()
    {
        yield return new WaitForSeconds(1f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }

    private IEnumerator TransitionWithDelay(System.Action action, float delay)
    {
        yield return new WaitForSeconds(delay);
        action?.Invoke();
    }

    private void OnAuthStateChanged(bool isLoggedIn)
    {
        if (isLoggedIn)
        {
            Logger.Instance.Log("Authentication state changed: User logged in", "UI");
        }
    }

    private void OnAuthError(string error)
    {
        ShowErrorMessage(error);
        ShowLoadingPanel(false);
    }

    private bool ValidateEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private void ClearInputFields()
    {
        loginEmailInput.text = "";
        loginPasswordInput.text = "";
        registerEmailInput.text = "";
        registerPasswordInput.text = "";
        registerConfirmPasswordInput.text = "";
        registerDisplayNameInput.text = "";
        resetEmailInput.text = "";
        errorMessageText.gameObject.SetActive(false);
        successMessageText.gameObject.SetActive(false);
    }
}
