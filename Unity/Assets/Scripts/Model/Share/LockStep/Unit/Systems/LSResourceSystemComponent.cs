using MemoryPack;

namespace ET
{
    /// <summary>资源系统：推进所有资源建筑的周期结算。</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSResourceSystemComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate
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
