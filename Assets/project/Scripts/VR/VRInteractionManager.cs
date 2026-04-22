using UnityEngine;

/// <summary>
/// Manages VR interactions for Meta Quest and similar headsets
/// </summary>
public class VRInteractionManager : MonoBehaviour
{
    [SerializeField] private QCDCModelController qcdcController;
    [SerializeField] private Transform leftHandAnchor;
    [SerializeField] private Transform rightHandAnchor;

    private bool _isLeftGripPressed = false;
    private bool _isRightGripPressed = false;
    private Vector2 _leftThumbstickAxis;
    private Vector2 _rightThumbstickAxis;

    private void Start()
    {
        Logger.Instance.Log("VR Interaction Manager initialized", "VR");
    }

    private void Update()
    {
        HandleVRInput();
    }

    private void HandleVRInput()
    {
        // Meta Quest OVR Input
        _isLeftGripPressed = OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.LTouch);
        _isRightGripPressed = OVRInput.Get(OVRInput.Button.SecondaryHandTrigger, OVRInput.Controller.RTouch);

        _leftThumbstickAxis = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.LTouch);
        _rightThumbstickAxis = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick, OVRInput.Controller.RTouch);

        // Handle interactions
        if (_isRightGripPressed)
        {
            HandleGrip();
        }

        if (_rightThumbstickAxis.magnitude > 0.5f)
        {
            HandleThumbstickInput(_rightThumbstickAxis);
        }
    }

    private void HandleGrip()
    {
        // Play connection animation when right controller grip is pressed
        if (!qcdcController.IsAnimatingConnection())
        {
            qcdcController.PlayConnectionAnimation();
            Logger.Instance.Log("QCDC connection animation triggered via VR grip", "VR");
        }
    }

    private void HandleThumbstickInput(Vector2 thumbstickAxis)
    {
        // Rotate model with thumbstick
        float rotX = thumbstickAxis.y * 50f * Time.deltaTime;
        float rotY = thumbstickAxis.x * 50f * Time.deltaTime;

        qcdcController.transform.Rotate(-rotX, rotY, 0, Space.World);
    }

    public void HighlightPartVR(string partName)
    {
        qcdcController.HighlightPart(partName);
    }

    public void ResetModelVR()
    {
        qcdcController.ResetModel();
    }
}
