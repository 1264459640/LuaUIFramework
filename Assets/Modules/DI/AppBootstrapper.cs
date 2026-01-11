using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Lua.Core;
using VContainer.Unity;

namespace LuaUIFramework.Assets.Modules.DI
{
    public class AppBootstrapper : IAsyncStartable
    {
        private readonly LuaManager _luaManager;
        private readonly UIManager _uiManager;


        public AppBootstrapper(LuaManager luaManager, UIManager uiManager)
        {
            _luaManager = luaManager;
            _uiManager = uiManager;
        }
        public Task StartAsync(CancellationToken cancellation = default)
        {
            _luaManager.Init();
            _uiManager.Init();

            return Task.CompletedTask;
        }
    }
}