using MemoryPack;

namespace ET
{
    /// <summary>资源系统：推进所有资源建筑的周期结算。</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSResourceSystemComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate
    {
    }
}
