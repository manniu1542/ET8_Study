using MemoryPack;

namespace ET
{
    ///<summary>赛道/地图（空壳，待填充地图构建逻辑）</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class MapComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        //需要回滚的数据是 地图在
        
        
        
    }
}
