using UnityEngine;

/// <summary>
/// Manages audio effects for the application
/// </summary>
public class AudioManager : MonoBehaviour
{
    private static AudioManager _instance;
    
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip connectionSound;
    [SerializeField] private AudioClip partHighlightSound;
    [SerializeField] private AudioClip successSound;
    [SerializeField] private AudioClip errorSound;

    private AudioSource _audioSource;

    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AudioManager>();
                if (_instance == null)
                {
                    GameObject audioGO = new GameObject("AudioManager");
                    _instance = audioGO.AddComponent<AudioManager>();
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
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void PlayButtonClick()
    {
        PlaySound(buttonClickSound);
    }

    public void PlayConnectionSound()
    {
        PlaySound(connectionSound);
    }

    public void PlayPartHighlight()
    {
        PlaySound(partHighlightSound);
    }

    public void PlaySuccessSound()
    {
        PlaySound(successSound);
    }

    public void PlayErrorSound()
    {
        PlaySound(errorSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && _audioSource != null)
        {
            _audioSource.PlayOneShot(clip, DataManager.Instance.GetPreferences().sfxVolume);
        }
    }

    public void SetVolume(float volume)
    {
        if (_audioSource != null)
        {
            _audioSource.volume = volume;
        }
    }
}
