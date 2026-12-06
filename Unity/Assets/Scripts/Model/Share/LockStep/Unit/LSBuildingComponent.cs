using MemoryPack;

namespace ET
{
    /// <summary>建筑类型标识：决定挂哪个功能组件。</summary>
    public enum LSBuildingType
    {
        None = 0,
        Base = 1,
        Spawner = 2,
        ResourceGenerator = 3,
    }

    /// <summary>建筑数据组件：挂在 ConfigId 为建筑的 LSUnit 上。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSBuildingComponent : LSEntity, IAwake, ISerializeToEntity
    {
        public LSBuildingType BuildingType { get; set; }
    }
}
