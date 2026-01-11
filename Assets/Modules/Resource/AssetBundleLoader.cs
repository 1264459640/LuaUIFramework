using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using API.Resource;

namespace Modules.Resource
{
    public class AssetBundleLoader : IResLoader
    {
        private readonly string _baseUrl;
        private readonly Dictionary<string, AssetBundle> _loadedBundles = new Dictionary<string, AssetBundle>();

        public AssetBundleLoader()
        {
            // Defaulting to StreamingAssets for this implementation. 
            // This can be injected or configured.
            _baseUrl = Path.Combine(Application.streamingAssetsPath, "AssetBundles");
        }

        public async UniTask<T> LoadAssetAsync<T>(string path) where T : Object
        {
            // Expected path format: "BundleName/AssetName"
            // If path contains only "BundleName", we might try to load the main asset or all? 
            // Let's assume strict "BundleName/AssetName" for specific assets.
            
            string bundleName = GetBundleName(path);
            string assetName = GetAssetName(path);

            if (string.IsNullOrEmpty(bundleName) || string.IsNullOrEmpty(assetName))
            {
                Debug.LogError($"[AssetBundleLoader] Invalid path format: '{path}'. Expected 'BundleName/AssetName'.");
                return null;
            }

            AssetBundle bundle = await LoadBundleAsync(bundleName);
            if (bundle == null)
            {
                return null;
            }

            AssetBundleRequest request = bundle.LoadAssetAsync<T>(assetName);
            await request;
            if(request.asset == null)
            {
                Debug.LogError($"[AssetBundleLoader] Failed to load asset: {assetName} from bundle: {bundleName}");
                return null;
            }
            return request.asset as T;
        }


        private async UniTask<AssetBundle> LoadBundleAsync(string bundleName)
        {
            if (_loadedBundles.TryGetValue(bundleName, out AssetBundle existingBundle))
            {
                if (existingBundle != null) return existingBundle;
                _loadedBundles.Remove(bundleName);
            }

            string bundlePath = Path.Combine(_baseUrl, bundleName);
            
            // Check if file exists to avoid Unity errors spam
            if (!File.Exists(bundlePath))
            {
                 Debug.LogError($"[AssetBundleLoader] Bundle file not found at: {bundlePath}");
                 return null;
            }

            AssetBundleCreateRequest createRequest = AssetBundle.LoadFromFileAsync(bundlePath);
            await createRequest;

            AssetBundle bundle = createRequest.assetBundle;
            if (bundle != null)
            {
                _loadedBundles[bundleName] = bundle;
            }
            else
            {
                Debug.LogError($"[AssetBundleLoader] Failed to load bundle: {bundleName}");
            }

            return bundle;
        }

        private string GetBundleName(string path)
        {
            int firstSlash = path.IndexOf('/');
            if (firstSlash == -1) return path;
            return path.Substring(0, firstSlash);
        }

        private string GetAssetName(string path)
        {
            int lastSlash = path.LastIndexOf('/');
            if (lastSlash == -1) return path;
            return path.Substring(lastSlash + 1);
        }
        
        // Note: Real AB systems need dependency management (Manifest) and Unload strategies.
        // This is a simplified "Direct Load" implementation.
    }
}
