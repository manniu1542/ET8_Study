using System.Collections.Generic;
using Lockstep.Math;
using MemoryPack;

namespace ET
{
    ///<summary>技能</summary>
    [ChildOf(typeof(UnitSkillComponent))]
    [MemoryPackable]
    public partial class Skill : LSEntity, IAwake<int>, ISerializeToEntity, IDestroy
    {
        ///<summary>配置表Id</summary>
        public int SkillId;
        ///<summary>当前CD</summary>
        public long C_CD;
        ///<summary>计时器</summary>
        public long CDTimer;
        ///<summary>技能开关</summary>
        public bool SkillSwitch;

        ///<summary>配置表数据</summary>
        [MemoryPackIgnore]
        public SkillConfig Config => SkillConfigCategory.Instance.Get(this.SkillId);
    }

    ///<summary>攻击信息</summary>
    [ChildOf(typeof(Skill))]
    [MemoryPackable]
    public partial class AttackInfo : LSEntity, IAwake, ISerializeToEntity
    {
        ///<summary>创建的帧号</summary>
        public int Frame;
        ///<summary>是否可以攻击</summary>
        public bool IsAttack;
        ///<summary>攻击对象类型(1/鱼,2/障碍物)</summary>
        public int AttackObjType;
        ///<summary>攻击数量</summary>
        public int AttackCount;
        ///<summary>攻击对象列表</summary>
        [MemoryPackIgnore]
        public List<LSEntity> Objects { get; set; } = new List<LSEntity>();
    }

    ///<summary>技能弹道</summary>
    [ChildOf(typeof(Skill))]
    [MemoryPackable]
    public partial class SkillTrajectory : LSEntity, IAwake, ISerializeToEntity
    {
        ///<summary>创建的帧号</summary>
        public int Frame;
        ///<summary>目标实体</summary>
        [MemoryPackIgnore]
        public LSEntity TargetUnit { get; set; }
        ///<summary>位置组件</summary>
        [MemoryPackIgnore]
        public LSTransformComponent LsTransform { get; set; }
        ///<summary>初始位置距离</summary>
        public LFloat sourceDistance;
        ///<summary>已用时间</summary>
        public LFloat usedTime = LFloat.zero;
        ///<summary>移动行为（占位，后续接入 MoveComponent）</summary>
        [MemoryPackIgnore]
        public object Move;
        ///<summary>攻击信息</summary>
        [MemoryPackIgnore]
        public AttackInfo info { get; set; }
    }
}
