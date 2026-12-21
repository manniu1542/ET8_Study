using MemoryPack;

namespace ET
{
    /// <summary>移动系统：推进所有士兵的移动。</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSMoveSystemComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate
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
