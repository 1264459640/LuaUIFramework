using Cysharp.Threading.Tasks;
using UnityEngine;
using API.Resource;

namespace Modules.Resource
{
    public class ResLoader : IResLoader
    {
        public async UniTask<T> LoadAssetAsync<T>(string path) where T : Object
        {
            // Implementation using Resources.LoadAsync adapted to UniTask
            // In a real production environment, this might be replaced by Addressables
            ResourceRequest request = Resources.LoadAsync<T>(path);
            await request;
            return request.asset as T;
        }


    }
}
