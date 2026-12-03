using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// 三个派生 View 的 Awake 系统。
    /// ET 按精确类型查找系统，基类 LSUnitView 的 Awake 不会自动触发，需各自实现。
    /// </summary>
    [EntitySystemOf(typeof(LSBuildingView))]
    [LSEntitySystemOf(typeof(LSBuildingView))]
    public static partial class LSBuildingViewSystem
    {
        [EntitySystem]
        private static void Awake(this LSBuildingView self, GameObject go)
        {
            self.GameObject = go;
            self.Transform = go.transform;
        }
    }

    [EntitySystemOf(typeof(LSArmyUnitView))]
    [LSEntitySystemOf(typeof(LSArmyUnitView))]
    public static partial class LSArmyUnitViewSystem
    {
        [EntitySystem]
        private static void Awake(this LSArmyUnitView self, GameObject go)
        {
            self.GameObject = go;
            self.Transform = go.transform;
        }
    }

    [EntitySystemOf(typeof(LSProjectileView))]
    [LSEntitySystemOf(typeof(LSProjectileView))]
    public static partial class LSProjectileViewSystem
    {
        [EntitySystem]
        private static void Awake(this LSProjectileView self, GameObject go)
        {
            self.GameObject = go;
            self.Transform = go.transform;
        }
        
        
        
    }
}
