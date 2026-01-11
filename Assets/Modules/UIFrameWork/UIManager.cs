using System;
using System.Collections;
using System.Collections.Generic;
using API.Resource;
using Cysharp.Threading.Tasks;
using Modules.DI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public enum UILayer
{
    Normal = 0,
    Fixed = 1,
    PopUp = 2,
    Top = 3,
}

public class UIManager : MonoBehaviour
{
    [SerializeField] private Transform _uiRoot; // Parent for all windows

    private Dictionary<UILayer, Transform> _layers = new Dictionary<UILayer, Transform>();
    private Dictionary<string, LuaWindow> _windows = new Dictionary<string, LuaWindow>();

    private IObjectResolver _container;
    private IResLoader _assetBundleLoader;



    [Inject]
    public void DependInject(IObjectResolver container, 
    [Key(LoaderType.AssetBundleLoader)]IResLoader assetBundleLoader)
    {
        _container = container;
        _assetBundleLoader = assetBundleLoader;
    }

    public void Init()
    {
        OpenWindow("Login", "UI/Login/Login.prefab");
    }

    private void Awake()
    {
        if (_uiRoot == null)
        {
            _uiRoot = this.transform;
        }
        InitializeLayers();
    }

    private void InitializeLayers()
    {
        foreach (UILayer layer in Enum.GetValues(typeof(UILayer)))
        {
            string layerName = layer.ToString();
            Transform layerTrans = _uiRoot.Find(layerName);
            if (layerTrans == null)
            {
                GameObject go = new GameObject(layerName);
                go.transform.SetParent(_uiRoot, false);
                
                // Add RectTransform and stretch it
                RectTransform rt = go.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                
                layerTrans = go.transform;
            }
            _layers[layer] = layerTrans;
        }
    }

    public Transform GetUIRoot()
    {
        return _uiRoot;
    }

    /// <summary>
    /// Opens a window.
    /// </summary>
    /// <param name="windowName">Unique identifier for the window.</param>
    /// <param name="assetPath">Path to load the prefab (e.g., from Resources or Addressables).</param>
    /// <param name="layer">The UI layer to place the window on.</param>
    public void OpenWindow(string windowName, string assetPath, UILayer layer = UILayer.Normal)
    {
        if (_windows.ContainsKey(windowName))
        {
            Debug.LogWarning($"[UIManager] Window {windowName} is already open.");
            return;
        }

        LoadWindowRoutine(windowName, assetPath, layer).Forget();
    }

    private async UniTask LoadWindowRoutine(string windowName, string assetPath, UILayer layer)
    {
        // TODO: Replace with actual AssetBundle / Addressables loading
        // For now, we simulate loading or use Resources.Load if applicable
        var prefab = await _assetBundleLoader.LoadAssetAsync<GameObject>(assetPath);

        if (prefab == null)
        {
            Debug.LogError($"[UIManager] Failed to load window asset at: {assetPath}");
            return;
        }

        // Instantiate using VContainer to ensure dependencies in LuaWindow are injected
        Transform parent = _layers.ContainsKey(layer) ? _layers[layer] : _layers[UILayer.Normal];
        GameObject instance;
        
        if (_container != null)
        {
             instance = _container.Instantiate(prefab, parent);
        }
        else
        {
            Debug.LogWarning("[UIManager] VContainer container is null. Instantiating manually (Injection will fail if not handled manually).");
            instance = Instantiate(prefab, parent);
            
        }

        instance.name = windowName;

        LuaWindow luaWindow = instance.GetComponent<LuaWindow>();
        if (luaWindow == null)
        {
            Debug.LogWarning($"[UIManager] Window {windowName} does not have a LuaWindow component.");
        }
        else
        {
            // If LuaWindow has an Initialize method or similar that depends on UIManager/Context, it's already handled by VContainer's Instantiate
        }

        _windows.Add(windowName, luaWindow);
        Debug.Log($"[UIManager] Opened window: {windowName}");
    }

    public void CloseWindow(string windowName)
    {
        if (_windows.TryGetValue(windowName, out var window))
        {
            if (window != null)
            {
                Destroy(window.gameObject);
            }
            _windows.Remove(windowName);
            Debug.Log($"[UIManager] Closed window: {windowName}");
        }
        else
        {
            Debug.LogWarning($"[UIManager] Window {windowName} not found to close.");
        }
    }
    
    public LuaWindow GetWindow(string windowName)
    {
        if (_windows.TryGetValue(windowName, out var window))
        {
            return window;
        }
        return null;
    }
}
