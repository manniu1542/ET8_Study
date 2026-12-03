using System;

namespace ET
{
    [FriendOf(typeof(SkillComponent))]
    [FriendOf(typeof(Skill))]
    [FriendOf(typeof(AttackInfo))]
    [FriendOf(typeof(SkillTrajectory))]
    [EntitySystemOf(typeof(SkillComponent))]
    [LSEntitySystemOf(typeof(SkillComponent))]
    public static partial class SkillComponentSystem
    {
        [EntitySystem]
        private static void Awake(this SkillComponent self)
        {
            // 注册目标选择器
            foreach (Type type in CodeTypes.Instance.GetTypes(typeof(AttackSelectorAttribute)))
            {
                IAttackSelector selector = Activator.CreateInstance(type) as IAttackSelector;
                if (selector == null)
                {
                    continue;
                }
                object[] attrs = type.GetCustomAttributes(typeof(AttackSelectorAttribute), false);
                foreach (object attr in attrs)
                {
                    AttackSelectorAttribute selectorAttribute = attr as AttackSelectorAttribute;
                    self.AllAttackSelector[selectorAttribute.Type] = selector;
                }
            }

            // 注册技能执行器
            foreach (Type type in CodeTypes.Instance.GetTypes(typeof(SkillRunAttribute)))
            {
                ISkillRun skillRun = Activator.CreateInstance(type) as ISkillRun;
                if (skillRun == null)
                {
                    continue;
                }
                object[] attrs = type.GetCustomAttributes(typeof(SkillRunAttribute), false);
                foreach (object attr in attrs)
                {
                    SkillRunAttribute skillRunAttribute = attr as SkillRunAttribute;
                    self.AllSkillRun[skillRunAttribute.Type] = skillRun;
                }
            }
        }

        [EntitySystem]
        private static void Destroy(this SkillComponent self)
        {
            self.AllSkillRun.Clear();
            self.AllAttackSelector.Clear();
            self.AllAttackInfo.Clear();
            self.AllSkillTrajectory.Clear();
        }

        ///<summary>释放技能</summary>
        public static void Release(this SkillComponent self, Skill skill)
        {
            if (!self.AllSkillRun.ContainsKey(skill.Config.SkillType))
            {
                return;
            }
            if (!self.AllAttackSelector.ContainsKey(skill.Config.ReleaseObjType))
            {
                return;
            }

            // 选择目标，构造攻击信息
            AttackInfo info = self.AllAttackSelector[skill.Config.ReleaseObjType].SelectTarget(skill);
            if (info == null)
            {
                return;
            }

            self.SkillRun(info);
            skill.StartCD();
        }

        ///<summary>技能执行</summary>
        public static void SkillRun(this SkillComponent self, AttackInfo info)
        {
            if (info.GetParent<Skill>() is not Skill skill)
            {
                return;
            }
            if (skill.Config.IsBallistic == 1)
            {
                self.ReleaseTrajectory(skill, info);
            }
            else
            {
                self.Hit(skill, info);
            }
        }

        ///<summary>弹道</summary>
        public static void ReleaseTrajectory(this SkillComponent self, Skill skill, AttackInfo info)
        {
            info.AttackCount = info.Objects.Count;
            for (int i = 0; i < info.Objects.Count; i++)
            {
                SkillTrajectory trajectory = self.AddSkillTrajectory(skill);
                trajectory.TargetUnit = info.Objects[i];
                trajectory.info = info;
            }
        }

        ///<summary>击中</summary>
        public static void Hit(this SkillComponent self, Skill skill, AttackInfo info, SkillTrajectory skillTrajectory = null)
        {
            if (self.AllSkillRun.TryGetValue(skill.Config.SkillType, out ISkillRun skillRun))
            {
                skillRun.Hit(info, skillTrajectory);
                if (skill.Config.IsBallistic == 1)
                {
                    info.AttackCount--;
                    if (skillTrajectory != null)
                    {
                        info.Objects.Remove(skillTrajectory.TargetUnit);
                        self.RemoveSkillTrajectory(skillTrajectory);
                        skillTrajectory.Dispose();
                    }
                    if (info.AttackCount > 0)
                    {
                        return;
                    }
                }
            }
            self.RemoveAttackInfo(info);
            info.Dispose();
        }

        public static AttackInfo AddAttackInfo(this SkillComponent self, Skill skill)
        {
            AttackInfo info = skill.AddChild<AttackInfo>();
            info.Frame = skill.LSWorld().Frame;
            self.AllAttackInfo.Add(info);
            return info;
        }

        public static void RemoveAttackInfo(this SkillComponent self, AttackInfo info)
        {
            self.AllAttackInfo.Remove(info);
        }

        public static SkillTrajectory AddSkillTrajectory(this SkillComponent self, Skill skill)
        {
            SkillTrajectory trajectory = skill.AddChild<SkillTrajectory>();
            trajectory.Frame = skill.LSWorld().Frame;
            self.AllSkillTrajectory.Add(trajectory);
            return trajectory;
        }

        public static void RemoveSkillTrajectory(this SkillComponent self, SkillTrajectory skillTrajectory)
        {
            self.AllSkillTrajectory.Remove(skillTrajectory);
        }
    }
}
