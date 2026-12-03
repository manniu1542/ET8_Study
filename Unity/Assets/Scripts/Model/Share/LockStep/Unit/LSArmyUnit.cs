using MemoryPack;

namespace ET
{
    /// <summary>士兵：继承 LSUnit，挂血量/移动/目标/攻击组件。</summary>
    [ChildOf(typeof(LSUnitComponent))]
    [MemoryPackable]
    public partial class LSArmyUnit : LSEntity, IAwake, ISerializeToEntity
    {
    }
}
