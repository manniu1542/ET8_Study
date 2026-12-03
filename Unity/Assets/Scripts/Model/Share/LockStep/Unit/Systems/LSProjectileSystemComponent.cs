using MemoryPack;

namespace ET
{
    /// <summary>子弹系统：推进子弹并结算命中。</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSProjectileSystemComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate
    {
    }
}
