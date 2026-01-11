using System;
using System.Collections;
using System.Collections.Generic;
using Lua.Core;
using Modules.DI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;
using XLua;

public class LuaWindow : MonoBehaviour
{
    [Serializable]
    public struct Injection
    {
        public string name;
        public UnityEngine.Object value;
    }


    [Tooltip("Lua 脚本路径，例如：'UI.Login.LoginView'")]
    public string luaScriptPath;
    public List<Injection> injections;

    private LuaTable _scriptEnv;
    private Action<LuaTable> _luaAwake;
    private Action<LuaTable> _luaStart;
    private Action<LuaTable> _luaUpdate;
    private Action<LuaTable> _luaOnDestroy;

    private LuaManager _luaManager;
    private Context _context;

    [Inject]
    public void Init(LuaManager luaManager, Context context)
    {
        _luaManager = luaManager;
        _context = context;
    }



    public void Awake()
    {
        if (string.IsNullOrEmpty(luaScriptPath)) return;

        var luaEnv = _luaManager.GlobalEnv;
        if (luaEnv == null)
        {
            Debug.LogError("LuaManager.GlobalEnv is null!");
            return;
        }

        // 为此窗口创建独立的环境
        _scriptEnv = luaEnv.NewTable();

        // 设置元表，使脚本可以访问全局变量
        LuaTable meta = luaEnv.NewTable();
        meta.Set("__index", luaEnv.Global);
        _scriptEnv.SetMetaTable(meta);
        meta.Dispose();

        // 将 'self'（此 MonoBehaviour）注入到 Lua 环境中
        _scriptEnv.Set("self", this);
        _scriptEnv.Set("GetService", new Func<string, object>(GetService));
        
        // 注入组件
        if (injections != null)
        {
            foreach (var injection in injections)
            {
                if (!string.IsNullOrEmpty(injection.name))
                {
                    _scriptEnv.Set(injection.name, injection.value);
                }
            }
        }

        // 加载脚本模块
        object[] results = luaEnv.DoString($"return require('{luaScriptPath}')");
        if (results != null && results.Length > 0 && results[0] is LuaTable module)
        {
            // 脚本返回了一个表。将其字段复制到我们的环境中。
            // 这允许脚本在返回的表中定义函数（Awake、Start 等）。
            
            // 创建一个辅助函数来复制
            string copyScript = @"
                local env, module = ...
                for k,v in pairs(module) do
                    env[k] = v
                end
            ";
            
            var copyFunc = luaEnv.LoadString(copyScript, "LuaWindowMixin");
            if (copyFunc != null)
            {
                copyFunc.Call(_scriptEnv, module);
                copyFunc.Dispose(); // 释放临时函数
            }
        }

        // 将 C# 生命周期绑定到 _scriptEnv 中找到的 Lua 函数
        _scriptEnv.Get("Awake", out _luaAwake);
        _scriptEnv.Get("Start", out _luaStart);
        _scriptEnv.Get("Update", out _luaUpdate);
        _scriptEnv.Get("OnDestroy", out _luaOnDestroy);

        if (_luaAwake != null)
        {
            _luaAwake(_scriptEnv);
        }
    }

    public void Start()
    {
        if (_luaStart != null) _luaStart(_scriptEnv);
    }

    public void Update()
    {
        if (_luaUpdate != null) _luaUpdate(_scriptEnv);
    }

    public void OnDestroy()
    {
        if (_luaOnDestroy != null) _luaOnDestroy(_scriptEnv);
        _luaAwake = null;
        _luaStart = null;
        _luaUpdate = null;
        _luaOnDestroy = null;
        
        _scriptEnv = null;
        
    }

    [LuaCallCSharp]
    public object GetService(string serviceName)
    {
        // ServiceLocator 的占位符
        // 暂时返回 null 或 Mock
        // Debug.LogWarning($"[LuaWindow] GetService '{serviceName}' requested but not implemented.");
        Debug.Log($"[LuaWindow] GetService '{serviceName}' requested.");

        return _context.Resolve(Type.GetType(serviceName));
    }

#if UNITY_EDITOR
    // 仅在 Editor 运行
    [ContextMenu("Auto Bind")]
    public void AutoBind()
    {
        if (injections == null) injections = new List<Injection>();
        injections.Clear();
        var transforms = GetComponentsInChildren<Transform>(true);
        
        foreach(var tf in transforms)
        {
            if (tf.name.EndsWith("_Btn")) 
            {
                injections.Add(new Injection { 
                    name = tf.name, // 去掉后缀作为变量名
                    value = tf.GetComponent<Button>()   // 自动获取组件
                });
            }
            else if (tf.name.EndsWith("_Txt"))
            {
                injections.Add(new Injection { 
                    name = tf.name, 
                    value = tf.GetComponent<TMP_Text>() 
                });
            }
            else if (tf.name.EndsWith("_Img"))
            {
                injections.Add(new Injection { 
                    name = tf.name, 
                    value = tf.GetComponent<Image>() 
                });
            }
            else if (tf.name.EndsWith("_Input"))
            {
                injections.Add(new Injection { 
                    name = tf.name, 
                    value = tf.GetComponent<TMP_InputField>() 
                });
            }
        }
    }
#endif

}
