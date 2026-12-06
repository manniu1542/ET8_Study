using MemoryPack;

namespace ET
{
    /// <summary>基地组件：挂在 Base 建筑上，血量归零触发判负。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSBaseComponent : LSEntity, IAwake, ISerializeToEntity
    {
    }
}
