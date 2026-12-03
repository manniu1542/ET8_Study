using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>
    /// RTS 战场实体基类。
    /// 玩家逻辑在 LSPlayer；建筑/士兵/子弹统一从 LSUnit 派生。
    /// 基类自带 TransformComponent + CollisionComponent，类型由具体派生类区分。
    /// </summary>
    [ChildOf(typeof(LSUnitComponent))]
    [MemoryPackable]
    public partial class LSUnit : LSEntity, IAwake, ISerializeToEntity,IDestroy
    {
        /// <summary>所属玩家（LSPlayer 的 Entity.Id）</summary>
        public long PlayerId { get; set; }

        /// <summary>阵营：0=Player，1=Enemy</summary>
        public int Faction { get; set; }
    }
}
