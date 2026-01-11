using System;
using VContainer;
using UnityEngine;
using VContainer.Unity;
using XLua;

namespace Modules.DI
{
    public class Context 
    {
        
        public IObjectResolver ObjectResolver { get; set; }

        public Context(IObjectResolver objectResolver)
        {
            ObjectResolver = objectResolver;
        }


        [LuaCallCSharp]
        public object Resolve(Type type)
        {
            Debug.Log($"Resolving type: {type.FullName}");
            return ObjectResolver.Resolve(type);
        }
    }
}