using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Controls the QCDC model in AR/VR
/// Manages parts highlighting and animations
/// </summary>
public class QCDCModelController : MonoBehaviour
{
    [System.Serializable]
    public class ModelPart
    {
        public string partName;
        public GameObject partObject;
        public Renderer partRenderer;
        public string description;
        public Color highlightColor = Color.yellow;
        private Material _originalMaterial;
        private Material _highlightMaterial;

        public void Initialize()
        {
            if (partRenderer != null)
            {
                _originalMaterial = partRenderer.material;
            }
        }

        public void Highlight()
        {
            if (partRenderer == null) return;

            if (_highlightMaterial == null)
            {
                _highlightMaterial = new Material(partRenderer.material);
                _highlightMaterial.SetColor("_Color", highlightColor);
            }

            partRenderer.material = _highlightMaterial;
        }

        public void Dehighlight()
        {
            if (partRenderer != null && _originalMaterial != null)
            {
                partRenderer.material = _originalMaterial;
            }
        }
    }

    [SerializeField] private List<ModelPart> modelParts = new List<ModelPart>();
    [SerializeField] private Transform maleHalf;
    [SerializeField] private Transform femaleHalf;
    [SerializeField] private Animator connectionAnimator;
    
    [SerializeField] private float rotationSpeed = 2f;
    [SerializeField] private float connectionAnimationDuration = 3f;

    private Rigidbody _rigidbody;
    private bool _isAnimatingConnection = false;
    private ModelPart _currentHighlightedPart;

    private void Start()
    {
        InitializeModel();
    }

    private void InitializeModel()
    {
        foreach (var part in modelParts)
        {
            part.Initialize();
        }

        _rigidbody = GetComponent<Rigidbody>();
        if (_rigidbody != null)
        {
            _rigidbody.constraints = RigidbodyConstraints.FreezePosition | RigidbodyConstraints.FreezeRotation;
        }

        Logger.Instance.Log($"QCDC Model initialized with {modelParts.Count} parts", "AR");
    }

    private void Update()
    {
        // Rotate model with touch input
        HandleModelRotation();
    }

    private void HandleModelRotation()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                float rotX = touch.deltaPosition.y * rotationSpeed * Time.deltaTime;
                float rotY = touch.deltaPosition.x * rotationSpeed * Time.deltaTime;

                transform.Rotate(-rotX, rotY, 0, Space.World);
            }
        }
    }

    /// <summary>
    /// Highlight a specific model part
    /// </summary>
    public void HighlightPart(string partName)
    {
        foreach (var part in modelParts)
        {
            if (part.partName == partName)
            {
                if (_currentHighlightedPart != null)
                {
                    _currentHighlightedPart.Dehighlight();
                }

                part.Highlight();
                _currentHighlightedPart = part;
                Logger.Instance.Log($"Part highlighted: {partName}", "AR");
                break;
            }
        }
    }

    /// <summary>
    /// Dehighlight all parts
    /// </summary>
    public void DehighlightAll()
    {
        foreach (var part in modelParts)
        {
            part.Dehighlight();
        }
        _currentHighlightedPart = null;
    }

    /// <summary>
    /// Get the description of a part
    /// </summary>
    public string GetPartDescription(string partName)
    {
        foreach (var part in modelParts)
        {
            if (part.partName == partName)
            {
                return part.description;
            }
        }
        return "";
    }

    /// <summary>
    /// Play QCDC connection animation
    /// </summary>
    public void PlayConnectionAnimation()
    {
        if (_isAnimatingConnection) return;

        StartCoroutine(AnimateConnection());
        Logger.Instance.Log("QCDC connection animation started", "AR");
    }

    private System.Collections.IEnumerator AnimateConnection()
    {
        _isAnimatingConnection = true;

        // Play animation if available
        if (connectionAnimator != null)
        {
            connectionAnimator.SetTrigger("Connect");
            yield return new WaitForSeconds(connectionAnimationDuration);
        }
        else
        {
            // Manual animation if no animator
            yield return AnimateManualConnection();
        }

        _isAnimatingConnection = false;
    }

    private System.Collections.IEnumerator AnimateManualConnection()
    {
        Vector3 femaleStartPos = femaleHalf.localPosition;
        Vector3 malePos = maleHalf.localPosition;
        float elapsedTime = 0f;

        while (elapsedTime < connectionAnimationDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / connectionAnimationDuration;

            // Move female half towards male half
            femaleHalf.localPosition = Vector3.Lerp(femaleStartPos, malePos, progress);

            // Rotation effect during connection
            femaleHalf.localRotation = Quaternion.Euler(0, 0, progress * 45f);

            yield return null;
        }

        femaleHalf.localPosition = malePos;
        femaleHalf.localRotation = Quaternion.identity;
    }

    /// <summary>
    /// Reset model to initial state
    /// </summary>
    public void ResetModel()
    {
        DehighlightAll();
        if (connectionAnimator != null)
        {
            connectionAnimator.ResetTrigger("Connect");
        }
        Logger.Instance.Log("QCDC model reset", "AR");
    }

    public List<ModelPart> GetModelParts()
    {
        return modelParts;
    }

    public bool IsAnimatingConnection()
    {
        return _isAnimatingConnection;
    }
}
