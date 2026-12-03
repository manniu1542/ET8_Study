using MemoryPack;

namespace ET
{
    /// <summary>移动系统：推进所有士兵的移动。</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSMoveSystemComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate
    {
    }
}
