using MemoryPack;

namespace ET
{
    [ComponentOf(typeof(LSPlayer))]
    [MemoryPackable]
    
    public partial class LSInputComponent: LSEntity, ILSUpdate, IAwake, ISerializeToEntity,IDestroy
    {
        public LSInput LSInput { get; set; }
    }
}