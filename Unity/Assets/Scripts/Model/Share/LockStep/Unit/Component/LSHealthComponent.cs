using MemoryPack;

namespace ET
{
    /// <summary>血量组件：建筑与士兵共用。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSHealthComponent : LSEntity, IAwake, ISerializeToEntity,IDestroy
    {
        public int MaxHp { get; set; }
        public int CurHp { get; set; }

        public bool IsDead
        {
            get
            { 
                return this.CurHp <= 0;
            }
        }
    }
}
