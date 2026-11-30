using System.Collections.Generic;
using MemoryPack;

namespace ET
{
    ///<summary>实体身上的 Buff 容器（替代 SSR2 的 Fish.Buffs）</summary>
    [ComponentOf(typeof(LSEntity))]
    [MemoryPackable]
    public partial class UnitBuffComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        [MemoryPackIgnore]
        public List<Buff> Buffs { get; set; } = new List<Buff>();
    }

    ///<summary>无敌标记</summary>
    [ComponentOf(typeof(LSEntity))]
    [MemoryPackable]
    public partial class InvincibleComponent : LSEntity, IAwake, ISerializeToEntity
    {
    }

    ///<summary>免疫护盾标记</summary>
    [ComponentOf(typeof(LSEntity))]
    [MemoryPackable]
    public partial class ImmuneShieldComponent : LSEntity, IAwake, ISerializeToEntity
    {
    }

    ///<summary>伤害护盾标记</summary>
    [ComponentOf(typeof(LSEntity))]
    [MemoryPackable]
    public partial class DamageShieldComponent : LSEntity, IAwake, ISerializeToEntity
    {
    }
}
