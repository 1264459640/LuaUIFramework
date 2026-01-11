using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.UserAuth;
using XLua;

namespace LuaUIFramework.Assets.Editor
{
    public static class XLuaInterfaceConfigs
    {
        [LuaCallCSharp]
        public static List<Type> MyLuaCallCSharp = new List<Type>()
        {
            // 只要在这里列出接口，xLua 就会为该接口生成适配代码
            typeof(IAuthService),
            
        };

        [BlackList]
        public static List<List<string>> BlackList = new List<List<string>>()  {
            // ... 其他配置 ...

            // 确保类名是 "UnityEngine.MonoBehaviour"
            // 确保方法名是 "EnableScriptReloadInCheckConsistency"
            new List<string>(){"UnityEngine.MonoBehaviour", "EnableScriptReloadInCheckConsistency"},
        };
    }
}