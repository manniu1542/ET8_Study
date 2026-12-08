using System;
using System.Collections.Generic;

namespace ET
{
    public static class LSUnitComponentCreatorRegistry
    {
        [StaticField]
        private static Dictionary<string, ILSUnitComponentCreator> CreatorsLazy;

        static LSUnitComponentCreatorRegistry()
        {
            CreatorsLazy = BuildCreators();
        }
        public static bool TryGet(string name, out ILSUnitComponentCreator creator)
        {
        
            return CreatorsLazy.TryGetValue(name, out creator);
        }

        private static Dictionary<string, ILSUnitComponentCreator> BuildCreators()
        {
            Dictionary<string, ILSUnitComponentCreator> creators = new();

            foreach (Type type in CodeTypes.Instance.GetTypes(typeof (LSUnitComponentAttribute)))
            {
                if (type.ContainsGenericParameters)
                {
                    Log.Error($"LSUnitComponentCreator {type.Name} 不能是未封闭的泛型类型");
                    continue;
                }

                if (Activator.CreateInstance(type) is not ILSUnitComponentCreator creator)
                {
                    Log.Error($"LSUnitComponentCreator {type.Name} 需要继承 ILSUnitComponentCreator");
                    continue;
                }

                foreach (object attribute in type.GetCustomAttributes(typeof (LSUnitComponentAttribute), false))
                {
                    if (attribute is not LSUnitComponentAttribute attr)
                    {
                        continue;
                    }

                    if (creators.ContainsKey(attr.Name))
                    {
                        Log.Error($"LSUnit 组件创建器重复注册: {attr.Name}");
                        continue;
                    }

                    creators.Add(attr.Name, creator);
                }
            }

            return creators;
        }
    }
}