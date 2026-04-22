using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI manager for AR mode showing part details and controls
/// </summary>
public class ARUIManager : MonoBehaviour
{
    [SerializeField] private ARInteractionManager arInteractionManager;
    [SerializeField] private QCDCModelController qcdcController;

    [SerializeField] private GameObject partDetailsPanel;
    [SerializeField] private TextMeshProUGUI partNameText;
    [SerializeField] private TextMeshProUGUI partDescriptionText;
    [SerializeField] private Button closeDetailsButton;

    [SerializeField] private Button playAnimationButton;
    [SerializeField] private Button resetModelButton;
    [SerializeField] private Button backToMenuButton;

    [SerializeField] private ScrollRect partsListScroll;
    [SerializeField] private Transform partsListContent;
    [SerializeField] private GameObject partButtonPrefab;

    private void Start()
    {
        SetupUI();
        CreatePartsList();
    }

    private void SetupUI()
    {
        closeDetailsButton.onClick.AddListener(HidePartDetails);
        playAnimationButton.onClick.AddListener(() => arInteractionManager.PlayConnectionAnimation());
        resetModelButton.onClick.AddListener(() => arInteractionManager.ResetModel());
        backToMenuButton.onClick.AddListener(BackToMenu);

        partDetailsPanel.SetActive(false);
        Logger.Instance.Log("AR UI initialized", "AR");
    }

    private void CreatePartsList()
    {
        var parts = qcdcController.GetModelParts();

        foreach (var part in parts)
        {
            GameObject partButton = Instantiate(partButtonPrefab, partsListContent);
            TextMeshProUGUI buttonText = partButton.GetComponentInChildren<TextMeshProUGUI>();
            
            if (buttonText != null)
            {
                buttonText.text = part.partName;
            }

            Button button = partButton.GetComponent<Button>();
            if (button != null)
            {
                string partName = part.partName;
                button.onClick.AddListener(() => ShowPartDetails(partName));
            }
        }
    }

    public void ShowPartDetails(string partName)
    {
        string description = qcdcController.GetPartDescription(partName);
        partNameText.text = partName;
        partDescriptionText.text = description;
        partDetailsPanel.SetActive(true);

        qcdcController.HighlightPart(partName);
        Logger.Instance.Log($"Part details shown: {partName}", "AR");
    }

    public void HidePartDetails()
    {
        partDetailsPanel.SetActive(false);
        qcdcController.DehighlightAll();
    }

    private void BackToMenu()
    {
        Logger.Instance.Log("Returning to main menu from AR", "AR");
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }
}
