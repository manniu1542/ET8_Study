using MemoryPack;

namespace ET
{
    /// <summary>生产系统：推进所有 Spawner 的生产队列。</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSSpawnerUnitSystemComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate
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
