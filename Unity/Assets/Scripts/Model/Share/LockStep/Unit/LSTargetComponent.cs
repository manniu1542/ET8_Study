using MemoryPack;

namespace ET
{
    /// <summary>目标组件：挂在可攻击的 LSUnit 上，存目标实体 Id。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSTargetComponent : LSEntity, IAwake, ISerializeToEntity,IDestroy
    {
        public long TargetUnitId { get; set; }

        public bool HasTarget => this.TargetUnitId > 0;
    }
}
