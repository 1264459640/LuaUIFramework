using VContainer;
using VContainer.Unity;

namespace LuaUIFramework.Assets.Modules.UIFrameWork
{
    public class LuaWindowScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<LuaWindow>();
        }
    }
}