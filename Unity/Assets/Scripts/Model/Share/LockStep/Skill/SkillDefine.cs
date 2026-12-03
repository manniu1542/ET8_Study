namespace ET
{
    ///<summary>技能执行器</summary>
    public interface ISkillRun
    {
        void Hit(AttackInfo info, SkillTrajectory trajectory = null);
    }

    ///<summary>技能执行器接口实现</summary>
    [EnableClass]
    public abstract class ASkillRun : ISkillRun
    {
        public abstract void Hit(AttackInfo info, SkillTrajectory trajectory = null);
    }

    ///<summary>技能执行器属性</summary>
    public class SkillRunAttribute : BaseAttribute
    {
        public int Type { get; }

        public SkillRunAttribute(int type)
        {
            this.Type = type;
        }
    }

    ///<summary>选择攻击目标</summary>
    public interface IAttackSelector
    {
        AttackInfo SelectTarget(Skill skill);
    }

    ///<summary>选择攻击目标接口实现</summary>
    [EnableClass]
    public abstract class AAttackSelector : IAttackSelector
    {
        public abstract AttackInfo SelectTarget(Skill skill);
    }

    ///<summary>选择攻击目标属性</summary>
    public class AttackSelectorAttribute : BaseAttribute
    {
        public int Type { get; }

        public AttackSelectorAttribute(int type)
        {
            this.Type = type;
        }
    }

    ///<summary>技能/选择攻击目标类型</summary>
    public static class SkillAndAttackType
    {
        public const int OwnAttack = 0;
        public const int TeammateAttack = 1;
        public const int FirstEnemyAttack = 2;
        public const int EnemyAttack = 3;
        public const int TheFirstAttack = 4;
        public const int StraightLineAttack = 5;
        public const int CallAttack = 6;
        public const int RangeAttack = 7;
        public const int BuffSkill = 0;
        public const int CallSkill = 1;
    }
}
