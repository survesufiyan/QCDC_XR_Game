using UnityEngine;

/// <summary>
/// Manages encrypted asset bundles for secure asset delivery
/// </summary>
public class AssetBundleManager : MonoBehaviour
{
    private static AssetBundleManager _instance;
    private System.Collections.Generic.Dictionary<string, AssetBundle> _loadedBundles;

    public static AssetBundleManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AssetBundleManager>();
                if (_instance == null)
                {
                    GameObject bundleGO = new GameObject("AssetBundleManager");
                    _instance = bundleGO.AddComponent<AssetBundleManager>();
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
            _loadedBundles = new System.Collections.Generic.Dictionary<string, AssetBundle>();
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Load encrypted asset bundle
    /// </summary>
    public void LoadAssetBundle(string bundlePath, System.Action<AssetBundle> onSuccess, System.Action<string> onError)
    {
        try
        {
            // For production, implement proper encryption
            // This example loads from local path
            AssetBundle bundle = AssetBundle.LoadFromFile(bundlePath);
            
            if (bundle != null)
            {
                _loadedBundles[bundlePath] = bundle;
                Logger.Instance.Log($"Asset bundle loaded: {bundlePath}", "AssetBundle");
                onSuccess?.Invoke(bundle);
            }
            else
            {
                onError?.Invoke($"Failed to load asset bundle: {bundlePath}");
            }
        }
        catch (System.Exception ex)
        {
            Logger.Instance.LogError($"Error loading asset bundle: {ex.Message}", "AssetBundle");
            onError?.Invoke(ex.Message);
        }
    }

    /// <summary>
    /// Get loaded asset from bundle
    /// </summary>
    public T GetAsset<T>(AssetBundle bundle, string assetName) where T : Object
    {
        if (bundle == null)
        {
            Logger.Instance.LogError("Asset bundle is null", "AssetBundle");
            return null;
        }

        T asset = bundle.LoadAsset<T>(assetName);
        if (asset == null)
        {
            Logger.Instance.LogError($"Asset not found: {assetName}", "AssetBundle");
        }

        return asset;
    }

    /// <summary>
    /// Unload asset bundle
    /// </summary>
    public void UnloadAssetBundle(string bundlePath)
    {
        if (_loadedBundles.ContainsKey(bundlePath))
        {
            _loadedBundles[bundlePath].Unload(false);
            _loadedBundles.Remove(bundlePath);
            Logger.Instance.Log($"Asset bundle unloaded: {bundlePath}", "AssetBundle");
        }
    }

    /// <summary>
    /// Unload all asset bundles
    /// </summary>
    public void UnloadAllAssetBundles()
    {
        AssetBundle.UnloadAllAssetBundles(false);
        _loadedBundles.Clear();
        Logger.Instance.Log("All asset bundles unloaded", "AssetBundle");
    }
}
