using System.Collections.Generic;
using MemoryPack;

namespace ET
{
    ///<summary>技能执行管理</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class SkillComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        ///<summary>所有技能执行器</summary>
        [MemoryPackIgnore]
        public Dictionary<int, ISkillRun> AllSkillRun = new Dictionary<int, ISkillRun>();

        ///<summary>所有目标选择接口</summary>
        [MemoryPackIgnore]
        public Dictionary<int, IAttackSelector> AllAttackSelector = new Dictionary<int, IAttackSelector>();

        ///<summary>所有攻击信息</summary>
        [MemoryPackIgnore]
        public List<AttackInfo> AllAttackInfo { get; set; } = new List<AttackInfo>();

        ///<summary>所有弹道</summary>
        [MemoryPackIgnore]
        public List<SkillTrajectory> AllSkillTrajectory { get; set; } = new List<SkillTrajectory>();
    }
}
