using System.Collections.Generic;

namespace ET
{
    [FriendOf(typeof(UnitBuffComponent))]
    [FriendOf(typeof(Buff))]
    [FriendOf(typeof(BuffComponent))]
    [EntitySystemOf(typeof(UnitBuffComponent))]
    [LSEntitySystemOf(typeof(UnitBuffComponent))]
    public static partial class UnitBuffComponentSystem
    {
        [EntitySystem]
        private static void Awake(this UnitBuffComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this UnitBuffComponent self)
        {
            self.Buffs.Clear();
        }

        ///<summary>添加Buff</summary>
        public static Buff AddBuff(this UnitBuffComponent self, LSEntity buffForm, int buffId)
        {
            LSWorld world = self.LSWorld();
            Buff buff = self.AddChild<Buff, int, LSEntity>(buffId, buffForm);
            buff.Frame = world.Frame;
            self.Buffs.Add(buff);
            world.GetComponent<BuffComponent>()?.AddBuff(buff);
            return buff;
        }

        ///<summary>获取Buff</summary>
        public static Buff GetBuffType(this UnitBuffComponent self, int buffType)
        {
            return self.Buffs.Find(b => b.Config.BuffType == buffType);
        }

        ///<summary>获取运行中的速度Buff</summary>
        public static Buff GetBuffSpeed(this UnitBuffComponent self, bool accelerate)
        {
            if (accelerate)
                return self.Buffs.Find(b => b.Config.BuffType == BuffType.SpeedChange && b.AffectValue > 0 && b.IsRun);
            return self.Buffs.Find(b => b.Config.BuffType == BuffType.SpeedChange && b.AffectValue < 0 && b.IsRun);
        }

        ///<summary>获取速度Buff列表</summary>
        public static List<Buff> GetBuffSpeeds(this UnitBuffComponent self, bool accelerate)
        {
            if (accelerate)
                return self.Buffs.FindAll(b => b.Config.BuffType == BuffType.SpeedChange && b.AffectValue > 0 && !b.IsRun);
            return self.Buffs.FindAll(b => b.Config.BuffType == BuffType.SpeedChange && b.AffectValue < 0 && !b.IsRun);
        }

        ///<summary>移除Buff</summary>
        public static void RemoveBuff(this UnitBuffComponent self, Buff buff)
        {
            if (self.Buffs.Contains(buff))
            {
                self.Buffs.Remove(buff);
                self.LSWorld().GetComponent<BuffComponent>()?.RemoveBuff(buff);
            }
        }

        ///<summary>移除所有减益Buff</summary>
        public static void RemoveFishDerogationBuff(this UnitBuffComponent self)
        {
            for (int i = self.Buffs.Count - 1; i >= 0; i--)
            {
                if (self.Buffs[i].IsDerogation)
                {
                    self.LSWorld().GetComponent<BuffComponent>()?.Stop(self.Buffs[i]);
                }
            }
        }

        ///<summary>移除所有Buff</summary>
        public static void RemoveFishBuff(this UnitBuffComponent self)
        {
            for (int i = self.Buffs.Count - 1; i >= 0; i--)
            {
                Buff buff = self.Buffs[i];
                self.LSWorld().GetComponent<BuffComponent>()?.Stop(buff);
                buff.Dispose();
            }
        }
    }

    ///<summary>实体 Buff 状态扩展（替代 SSR2 Fish 的护盾/无敌判定）</summary>
    public static class UnitBuffHelper
    {
        [EnableAccessEntiyChild]
        public static bool IsInvincible(this LSEntity self) => self.GetComponent<InvincibleComponent>() != null;
        [EnableAccessEntiyChild]
        public static bool IsImmuneShield(this LSEntity self) => self.GetComponent<ImmuneShieldComponent>() != null;
        [EnableAccessEntiyChild]
        public static bool IsDamageShield(this LSEntity self) => self.GetComponent<DamageShieldComponent>() != null;
    }
}
