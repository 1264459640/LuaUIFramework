using VContainer;
using VContainer.Unity;
using Modules.UserAuth;
using API.UserAuth;
using LuaUIFramework.Assets.Modules.DI;
using Lua.Core;
using API.Resource;
using Modules.Resource;

namespace Modules.DI
{
    public class GameLifetimeScope : LifetimeScope
    {
        public UIManager uIManager;
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<AuthService>(Lifetime.Singleton).As<IAuthService>();
            builder.RegisterEntryPoint<Context>(Lifetime.Singleton).AsSelf();
            builder.RegisterEntryPoint<AppBootstrapper>(Lifetime.Singleton).AsSelf();

            builder.RegisterEntryPoint<LuaManager>(Lifetime.Singleton).AsSelf();
            builder.RegisterComponent(uIManager);
            
            builder.Register<ResLoader>(Lifetime.Singleton).As<IResLoader>().Keyed(LoaderType.ResLoader);
            builder.Register<AssetBundleLoader>(Lifetime.Singleton).As<IResLoader>().Keyed(LoaderType.AssetBundleLoader);
        }
    }

}
