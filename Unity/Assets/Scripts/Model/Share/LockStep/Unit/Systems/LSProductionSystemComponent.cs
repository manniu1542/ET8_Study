using MemoryPack;

namespace ET
{
    /// <summary>生产系统：推进所有 Spawner 的生产队列。</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSProductionSystemComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate
    {
        
        
    }
}
