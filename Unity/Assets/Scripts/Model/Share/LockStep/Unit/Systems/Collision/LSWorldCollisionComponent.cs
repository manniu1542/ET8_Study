using System.Collections.Generic;
using MemoryPack;

namespace ET
{
    ///<summary>碰撞世界管理</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSWorldCollisionComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy, ILSUpdate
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