using Lockstep.Math;
using MemoryPack;

namespace ET
{
    public enum LSUnitType
    {
        Build,
        Soloder,
        Bullet
    }

    /// <summary>
    /// RTS 战场实体基类。
    /// 建筑/士兵/子弹统一使用 LSUnit，通过 ConfigId 与挂载组件区分。
    /// 创建时会挂 TransformComponent + CollisionComponent。
    /// </summary>
    [ChildOf(typeof(LSUnitComponent))]
    [MemoryPackable]
    public partial class LSUnit : LSEntity, IAwake<long, int>, ISerializeToEntity, IDestroy
    {
        /// <summary>所属玩家（LSPlayer 的 Entity.Id）</summary>
        public long PlayerId { get; set; }

        /// <summary>配置 Id：决定这是一个建筑、士兵还是子弹</summary>
        public int ConfigId { get; set; }

        /// <summary>
        /// 是否死亡，等待销毁
        /// </summary>
        public bool IsDead { get; set; }

        [MemoryPackIgnore]
        public UnitConfig Config => UnitConfigCategory.Instance.Get(this.ConfigId);

        public LSUnitType Type => (LSUnitType)this.Config.Type;
    }
}