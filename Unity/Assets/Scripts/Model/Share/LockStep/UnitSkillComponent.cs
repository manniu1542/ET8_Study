using System.Collections.Generic;
using Lockstep.Math;
using MemoryPack;

namespace ET
{
    ///<summary>实体身上的技能容器（替代 SSR2 的 Fish.Skills / Energy）</summary>
    [ComponentOf(typeof(LSEntity))]
    [MemoryPackable]
    public partial class UnitSkillComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        [MemoryPackIgnore]
        public List<Skill> Skills { get; set; } = new List<Skill>();

        ///<summary>能量</summary>
        public LFloat Energy;
    }
}
