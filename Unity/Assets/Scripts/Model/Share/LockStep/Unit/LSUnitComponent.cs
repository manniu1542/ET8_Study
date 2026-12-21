using System.Collections.Generic;
using MemoryPack;

namespace ET
{
    /// <summary>
    /// 战场实体容器：管理所有建筑/士兵/子弹，它们都是 LSUnit，通过 ConfigId 区分。
    /// </summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSUnitComponent : LSEntity, IAwake, ISerializeToEntity,IDestroy
    {
        public HashSet<long> listBuildIds;
        public HashSet<long> listSoldierIds;
        public HashSet<long> listBulletIds;
        
    }
}
