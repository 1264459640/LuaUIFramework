using Cysharp.Threading.Tasks;
using UnityEngine;

namespace API.Resource
{
    public interface IResLoader
    {
        UniTask<T> LoadAssetAsync<T>(string path) where T : Object;
    }
}
