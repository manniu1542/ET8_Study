using MemoryPack;

namespace ET
{
    /// <summary>
    /// 战场实体容器：管理所有建筑/士兵/子弹，按类型区分（通过派生类类型）。
    /// </summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSUnitComponent : LSEntity, IAwake, ISerializeToEntity,IDestroy
    {
    }
}
