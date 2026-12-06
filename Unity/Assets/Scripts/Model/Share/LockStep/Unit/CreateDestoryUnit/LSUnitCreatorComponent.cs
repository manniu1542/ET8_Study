using System;
using System.Collections.Generic;
using MemoryPack;
using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
    /// <summary>
    /// 帧同步世界的 Unit 创建组件：维护被快照的 id 生成器和创建队列，
    /// 在 LSUpdate 中统一从队列生成 LSUnit。
    /// </summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSUnitCreatorComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate,IDestroy
    {
  
        [MemoryPackOrder(1)]
        public Queue<LSUnitCreateInfo> QueueCreateInfos { get; set; } 
        
        [MemoryPackIgnore]
        public   Dictionary<string, ILSUnitComponentCreator> dicCreators = new();

        
    }
}
