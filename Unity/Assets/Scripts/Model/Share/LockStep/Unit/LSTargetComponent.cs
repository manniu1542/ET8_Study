using MemoryPack;

namespace ET
{
    /// <summary>目标组件：挂在 LSArmyUnit / 可攻击建筑上，存目标实体 Id。</summary>
    [ComponentOf()]
    [MemoryPackable]
    public partial class LSTargetComponent : LSEntity, IAwake, ISerializeToEntity
    {
        public long TargetUnitId { get; set; }

        public bool HasTarget => this.TargetUnitId > 0;
    }
}
