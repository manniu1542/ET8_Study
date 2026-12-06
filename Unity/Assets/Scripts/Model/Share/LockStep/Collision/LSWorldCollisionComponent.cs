using System.Collections.Generic;
using MemoryPack;

namespace ET
{
    ///<summary>碰撞世界管理</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSWorldCollisionComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy,ILSUpdate
    {
        ///<summary>参与碰撞的实体列表（抽象为 LSEntity，需持有 CollisionComponent）</summary>
        [MemoryPackIgnore]
        public List<LSEntity> Units { get; set; } = new List<LSEntity>();

        ///<summary>物体</summary>
        [MemoryPackIgnore]
        public List<LSCollisionComponent> GoodsList { get; set; } = new List<LSCollisionComponent>();
    }
}
