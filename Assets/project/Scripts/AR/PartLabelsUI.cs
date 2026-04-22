using UnityEngine;
using TMPro;

/// <summary>
/// Manages UI labels for model parts in AR
/// </summary>
public class PartLabelsUI : MonoBehaviour
{
    [SerializeField] private GameObject labelPrefab;
    [SerializeField] private Canvas canvas;
    [SerializeField] private QCDCModelController qcdcController;

    private void Start()
    {
        SetupPartLabels();
    }

    private void SetupPartLabels()
    {
        var parts = qcdcController.GetModelParts();
        
        foreach (var part in parts)
        {
            if (part.partObject != null)
            {
                CreateLabelForPart(part);
            }
        }
    }

    private void CreateLabelForPart(QCDCModelController.ModelPart part)
    {
        GameObject labelGO = Instantiate(labelPrefab, canvas.transform);
        TextMeshProUGUI labelText = labelGO.GetComponent<TextMeshProUGUI>();
        
        if (labelText != null)
        {
            labelText.text = part.partName;
        }

        // Position label above the part
        PartLabelFollower follower = labelGO.AddComponent<PartLabelFollower>();
        follower.SetTarget(part.partObject.transform);

        Logger.Instance.Log($"Label created for part: {part.partName}", "AR");
    }
}

/// <summary>
/// Makes UI labels follow 3D model parts
/// </summary>
public class PartLabelFollower : MonoBehaviour
{
    private Transform _targetTransform;
    private RectTransform _rectTransform;
    private Canvas _canvas;
    private Camera _mainCamera;

    private void Start()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();
        _mainCamera = Camera.main;
    }

    public void SetTarget(Transform target)
    {
        _targetTransform = target;
    }

    private void Update()
    {
        if (_targetTransform == null || _mainCamera == null) return;

        // Convert 3D position to screen position
        Vector3 screenPos = _mainCamera.WorldToScreenPoint(_targetTransform.position);
        
        if (screenPos.z > 0) // Object is in front of camera
        {
            _rectTransform.position = screenPos;
        }
    }
}
