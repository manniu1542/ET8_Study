namespace ET
{
    [EntitySystemOf(typeof(MapComponent))]
    [LSEntitySystemOf(typeof(MapComponent))]
    public static partial class MapComponentSystem
    {
        [EntitySystem]
        private static void Awake(this MapComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this MapComponent self)
        {
            
        }

        // ===== 空壳组件：地图构建逻辑待后续填充（原逻辑见 SSR2: Hotfix/Project/Map/MapComponentSystem.cs）
        // TODO: CreateMap / CreateGoods / LoadEuipResources 等地图构建接口
    }
}
