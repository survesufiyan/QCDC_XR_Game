using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Manages AR interactions including touch detection and UI
/// </summary>
public class ARInteractionManager : MonoBehaviour
{
    [SerializeField] private ARRaycastManager _arRaycastManager;
    [SerializeField] private GameObject _arUICanvas;
    [SerializeField] private QCDCModelController _qcdcController;
    
    private Camera _arCamera;
    private bool _isInteractionEnabled = true;

    private void Start()
    {
        _arCamera = Camera.main;
        if (_arRaycastManager == null)
        {
            _arRaycastManager = FindObjectOfType<ARRaycastManager>();
        }

        Logger.Instance.Log("AR Interaction Manager initialized", "AR");
    }

    private void Update()
    {
        if (!_isInteractionEnabled) return;

        HandleTouchInput();
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                HandleTapGesture(touch.position);
            }
        }
    }

    private void HandleTapGesture(Vector2 touchPosition)
    {
        var hits = new System.Collections.Generic.List<ARRaycastHit>();

        if (_arRaycastManager.Raycast(touchPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            var hitPose = hits[0].pose;
            
            // Cast ray to check if tapped on model part
            Ray ray = _arCamera.ScreenPointToRay(touchPosition);
            RaycastHit[] raycastHits = Physics.RaycastAll(ray);

            foreach (RaycastHit hit in raycastHits)
            {
                if (hit.collider.CompareTag("ModelPart"))
                {
                    HandlePartTap(hit.collider.gameObject);
                    return;
                }
            }

            Logger.Instance.Log($"Tapped at position: {hitPose.position}", "AR");
        }
    }

    private void HandlePartTap(GameObject partObject)
    {
        // Find which part was tapped
        string partName = partObject.name;
        _qcdcController.HighlightPart(partName);
        
        // Show UI for part details
        ShowPartDetails(partName);

        Logger.Instance.Log($"Part tapped: {partName}", "AR");
    }

    private void ShowPartDetails(string partName)
    {
        string description = _qcdcController.GetPartDescription(partName);
        // Show UI panel with part details
        // This would be handled by a separate UI manager
    }

    public void PlayConnectionAnimation()
    {
        _qcdcController.PlayConnectionAnimation();
    }

    public void ResetModel()
    {
        _qcdcController.ResetModel();
    }

    public void EnableInteraction(bool enable)
    {
        _isInteractionEnabled = enable;
    }

    public void ToggleUICanvas(bool show)
    {
        if (_arUICanvas != null)
        {
            _arUICanvas.SetActive(show);
        }
    }
}
