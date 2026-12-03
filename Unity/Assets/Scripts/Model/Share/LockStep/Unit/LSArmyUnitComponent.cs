using MemoryPack;

namespace ET
{
    /// <summary>兵种类型：近战 / 远程。</summary>
    public enum LSArmyUnitType
    {
        None = 0,
        Melee = 1,
        Ranged = 2,
    }

    /// <summary>士兵数据组件：挂在 LSArmyUnit 上。</summary>
    [MemoryPackable]
    public partial class LSArmyUnitComponent : LSEntity, IAwake, ISerializeToEntity
    {
        public LSArmyUnitType ArmyUnitType { get; set; }
        public int Price { get; set; }
    }
}
