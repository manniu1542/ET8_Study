using System;
using System.Collections.Generic;
using MemoryPack;

namespace ET
{
    /// <summary>
    /// 帧同步世界的 Unit 销毁组件：收集待销毁的 UnitId，在 LSUpdate 中统一销毁。
    /// </summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSUnitDestroyComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate,IDestroy
    {
        [MemoryPackOrder(0)]
        public Queue<long> QueueDestroyUnit;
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
