using MemoryPack;

namespace ET
{
    /// <summary>战斗系统：目标筛选 + 攻击 + 生成子弹。</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSCombatSystemComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate
    {
        
        [MemoryPackIgnore]
        private EntityRef<LSUnitComponent> _scrLSUnitCpt;
        [MemoryPackIgnore]
        public LSUnitComponent scrLSUnitCpt
        {
            get
            {
                if ((LSUnitComponent)_scrLSUnitCpt == null)
                {
                    this._scrLSUnitCpt = this.LSWorld().GetComponent<LSUnitComponent>();
                }
                return this._scrLSUnitCpt;
            }
        }
        
    }
}
