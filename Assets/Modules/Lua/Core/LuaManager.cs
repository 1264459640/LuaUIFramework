using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XLua;
using System.IO;
using VContainer.Unity;
using System;
using API.Resource;
using VContainer;

namespace Lua.Core
{
    public class LuaManager : ITickable, IDisposable
    {
        private LuaEnv _luaEnv;
        public LuaEnv GlobalEnv => _luaEnv;

        private readonly IResLoader _resLoader;
        private readonly IResLoader _assetBundleLoader;


        public LuaManager([Key(LoaderType.ResLoader)]IResLoader resLoader,
        [Key(LoaderType.AssetBundleLoader)]IResLoader assetBundleLoader)
        {
            _resLoader = resLoader;
            _assetBundleLoader = assetBundleLoader;
        }
        public void Init()
        {
            if (_luaEnv == null)
            {
                _luaEnv = new LuaEnv();
                _luaEnv.AddLoader(CustomLoader);
                StartLua();
            }
            
        }

        public void StartLua()
        {
            // Entry point: Load Main.lua.txt
            // Main.lua.txt is located at Assets/Modules/Lua/Core/Main.lua.txt
            // So we require "Lua.Core.Main"
            LoadScript("Lua.Core.Main");
        }

        private byte[] CustomLoader(ref string filepath)
        {
            // Convert dotted path to slash path
            // e.g., "UI.Login.LoginView" -> "UI/Login/LoginView"
            string scriptPath = filepath.Replace('.', '/');
            
            // Construct absolute path to Assets/Modules/
            string modulesPath = Path.Combine(Application.dataPath, "Modules");
            // Path A: Assets/Modules/[Path].lua.txt
            string fullPathA = Path.Combine(modulesPath, scriptPath + ".lua.txt").Replace('/', Path.DirectorySeparatorChar);
            // print(fullPathA);
            Debug.Log(fullPathA);
            if (File.Exists(fullPathA))
            {
                return File.ReadAllBytes(fullPathA);
            }

            // Path B: Assets/Modules/Lua/Core/[Path].lua.txt
            string corePath = Path.Combine(Application.dataPath, "AssetBundlesLocal", "Modules");
            string fullPathB = Path.Combine(corePath, scriptPath + ".lua.txt").Replace('/', Path.DirectorySeparatorChar);
            // print(fullPathB);
            Debug.Log(fullPathB);
            if (File.Exists(fullPathB))
            {
                return File.ReadAllBytes(fullPathB);
            }

            return null;
        }

        public void LoadScript(string scriptName)
        {
            SafeDoString($"require('{scriptName}')");
        }

        public void SafeDoString(string scriptContent)
        {
            if (_luaEnv != null)
            {
                try
                {
                    _luaEnv.DoString(scriptContent);
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"Lua Exception: {ex.Message}");
                }
            }
        }


        public void Tick()
        {
            if (_luaEnv != null)
            {
                _luaEnv.Tick();
            }
        }

        public void Dispose()
        {
            _luaEnv = null;
        }
    }
}