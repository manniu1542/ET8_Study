using System.Collections.Generic;
using MemoryPack;

namespace ET
{
    ///<summary>Buff执行管理</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class BuffComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        ///<summary>所有Buff执行</summary>
        [MemoryPackIgnore]
        public Dictionary<int, IBuffRun> AllBuffRun = new Dictionary<int, IBuffRun>();

        ///<summary>所有Buff</summary>
        [MemoryPackIgnore]
        public List<Buff> AllBuff { get; set; } = new List<Buff>();
    }
}
