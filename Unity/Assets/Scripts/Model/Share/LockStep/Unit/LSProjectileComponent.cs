using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>子弹组件：挂在 ConfigId 为子弹的 LSUnit 上。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSProjectileComponent : LSEntity, IAwake, ISerializeToEntity
    {
        public LVector3 Velocity { get; set; }
        public int Damage { get; set; }
        public long OwnerUnitId { get; set; }
        public long TargetUnitId { get; set; }
        /// <summary>剩余存活帧数</summary>
        public int LifeFrame { get; set; }
    }
}
