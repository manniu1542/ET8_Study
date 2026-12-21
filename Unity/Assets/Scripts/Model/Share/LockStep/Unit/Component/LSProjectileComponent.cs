using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>子弹组件：挂在 ConfigId 为子弹的 LSUnit 上。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSProjectileComponent : LSEntity, IAwake, ISerializeToEntity,IDestroy
    {
        /// <summary>伤害，取父级 LSAttackComponent.Damage</summary>
        public int Damage { get; set; }
        public long OwnerUnitId { get; set; }
        public long TargetUnitId { get; set; }

        /// <summary>发射点</summary>
        public LVector3 StartPos { get; set; }
        /// <summary>目标点（发射时锁定的世界坐标）</summary>
        public LVector3 TargetPos { get; set; }
        /// <summary>水平移动速度</summary>
        public LFloat MoveSpeed { get; set; }
        /// <summary>起点到目标点水平距离</summary>
        public LFloat TotalDistance { get; set; }
        /// <summary>抛物线最高点高度，clamp 到 [1,4]</summary>
        public LFloat Height { get; set; }
        /// <summary>飞行进度 [0,1]</summary>
        public LFloat Progress { get; set; }
    }
}
