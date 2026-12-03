using MemoryPack;

namespace ET
{
    /// <summary>建筑：继承 LSUnit，按 BuildingType 挂不同功能组件。</summary>
    [ChildOf(typeof(LSUnitComponent))]
    [MemoryPackable]
    public partial class LSBuilding : LSEntity, IAwake, ISerializeToEntity
    {
    }
}
