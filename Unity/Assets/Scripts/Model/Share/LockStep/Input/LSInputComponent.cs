using System.Collections.Generic;
using MemoryPack;

namespace ET
{
    [ComponentOf(typeof(LSPlayer))]
    [MemoryPackable]
    
    public partial class LSInputComponent: LSEntity, ILSUpdate, IAwake, ISerializeToEntity,IDestroy
    {
        public LSInput LSInput { get; set; }
        
        ///<summary>所有的执行接口</summary>
        [MemoryPackIgnore]
        public  Dictionary<LSCommandType, ILSInputCommand> dicTypeCommand;
    }
}