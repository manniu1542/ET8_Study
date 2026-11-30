namespace ET
{
    [FriendOf(typeof(Skill))]
    [FriendOf(typeof(UnitSkillComponent))]
    [FriendOf(typeof(FrameTimerComponent))]
    [EntitySystemOf(typeof(Skill))]
    [LSEntitySystemOf(typeof(Skill))]
    public static partial class SkillSystem
    {
        ///<summary>技能CD计时器（由 FrameTimerComponent 反射注册）</summary>
        [FrameTimer(TimerType.SkillCD)]
        public class SkillCDTimer : AFrameTimer<Skill>
        {
            public override void Run(Skill t)
            {
                t.SetCD();
            }
        }

        [EntitySystem]
        private static void Awake(this Skill self, int skillId)
        {
            self.SkillId = skillId;
            self.SkillSwitch = true;
        }

        [EntitySystem]
        private static void Destroy(this Skill self)
        {
            self.ClearCD();
        }

        ///<summary>技能是否准备好</summary>
        public static bool IsPrepare(this Skill self)
        {
            UnitSkillComponent unitSkill = self.GetParent<LSEntity>()?.GetComponent<UnitSkillComponent>();
            return unitSkill != null && unitSkill.Energy >= self.Config.Consume && self.C_CD <= 0 && self.SkillSwitch;
        }

        ///<summary>开始CD</summary>
        public static void StartCD(this Skill self)
        {
            self.C_CD = (long)self.Config.CD * 1000;
            self.CDTimer = self.LSWorld().GetComponent<FrameTimerComponent>().NewFrameTimer(TimerType.SkillCD, self);
        }

        ///<summary>设置CD</summary>
        public static void SetCD(this Skill self)
        {
            self.C_CD -= LSConstValue.UpdateInterval;
            if (self.C_CD <= 0)
            {
                self.ClearCD();
            }
        }

        ///<summary>清零CD</summary>
        public static void ClearCD(this Skill self)
        {
            self.C_CD = 0;
            if (self.CDTimer != 0)
            {
                self.LSWorld()?.GetComponent<FrameTimerComponent>()?.Remove(ref self.CDTimer);
            }
        }
    }

    [FriendOf(typeof(UnitSkillComponent))]
    [FriendOf(typeof(Skill))]
    [EntitySystemOf(typeof(UnitSkillComponent))]
    [LSEntitySystemOf(typeof(UnitSkillComponent))]
    public static partial class UnitSkillComponentSystem
    {
        [EntitySystem]
        private static void Awake(this UnitSkillComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this UnitSkillComponent self)
        {
            self.Skills.Clear();
        }

        ///<summary>添加技能</summary>
        public static Skill AddSkill(this UnitSkillComponent self, int skillId)
        {
            Skill skill = self.AddChild<Skill, int>(skillId);
            self.Skills.Add(skill);
            return skill;
        }
    }
}
