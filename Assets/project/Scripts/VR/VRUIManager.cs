using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI manager for VR mode
/// </summary>
public class VRUIManager : MonoBehaviour
{
    [SerializeField] private VRInteractionManager vrInteractionManager;
    [SerializeField] private QCDCModelController qcdcController;

    [SerializeField] private Canvas vrCanvas;
    [SerializeField] private Button playAnimationButton;
    [SerializeField] private Button resetModelButton;
    [SerializeField] private Button backToMenuButton;

    [SerializeField] private TextMeshProUGUI instructionText;

    private void Start()
    {
        SetupUI();
    }

    private void SetupUI()
    {
        playAnimationButton.onClick.AddListener(() => qcdcController.PlayConnectionAnimation());
        resetModelButton.onClick.AddListener(() => qcdcController.ResetModel());
        backToMenuButton.onClick.AddListener(BackToMenu);

        instructionText.text = "Use grip button to connect QCDC\nUse thumbstick to rotate model";
        Logger.Instance.Log("VR UI initialized", "VR");
    }

    private void Update()
    {
        // Handle VR back button
        if (OVRInput.GetDown(OVRInput.Button.Back, OVRInput.Controller.RTouch))
        {
            BackToMenu();
        }
    }

    private void BackToMenu()
    {
        Logger.Instance.Log("Returning to main menu from VR", "VR");
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }
}
