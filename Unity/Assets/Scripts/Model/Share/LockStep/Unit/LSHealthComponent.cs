using MemoryPack;

namespace ET
{
    /// <summary>血量组件：建筑与士兵共用。</summary>
    [MemoryPackable]
    public partial class LSHealthComponent : LSEntity, IAwake, ISerializeToEntity
    {
        public int MaxHp { get; set; }
        public int CurHp { get; set; }
        public bool IsDead { get; set; }
    }
}
