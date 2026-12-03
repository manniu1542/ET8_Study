using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>子弹组件：挂在 LSProjectile 上。</summary>
    [ComponentOf()]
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
