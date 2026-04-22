using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Manages visual effects and particle systems
/// </summary>
public class VFXManager : MonoBehaviour
{
    private static VFXManager _instance;

    [SerializeField] private ParticleSystem connectionParticles;
    [SerializeField] private ParticleSystem highlightParticles;
    [SerializeField] private ParticleSystem successParticles;

    [SerializeField] private Light highlightLight;

    public static VFXManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<VFXManager>();
                if (_instance == null)
                {
                    GameObject vfxGO = new GameObject("VFXManager");
                    _instance = vfxGO.AddComponent<VFXManager>();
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

    public void PlayConnectionEffect(Vector3 position)
    {
        if (connectionParticles != null)
        {
            Instantiate(connectionParticles, position, Quaternion.identity);
        }
    }

    public void PlayHighlightEffect(Vector3 position)
    {
        if (highlightParticles != null)
        {
            Instantiate(highlightParticles, position, Quaternion.identity);
        }
    }

    public void PlaySuccessEffect(Vector3 position)
    {
        if (successParticles != null)
        {
            Instantiate(successParticles, position, Quaternion.identity);
        }
    }

    public void ShowHighlightLight(Vector3 position, bool show)
    {
        if (highlightLight != null)
        {
            highlightLight.enabled = show;
            highlightLight.transform.position = position;
        }
    }
}
