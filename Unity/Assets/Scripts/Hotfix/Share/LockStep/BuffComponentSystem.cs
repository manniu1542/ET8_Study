using System;
using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(BuffComponent))]
    [FriendOf(typeof(Buff))]
    [FriendOf(typeof(UnitBuffComponent))]
    [EntitySystemOf(typeof(BuffComponent))]
    [LSEntitySystemOf(typeof(BuffComponent))]
    public static partial class BuffComponentSystem
    {
        [EntitySystem]
        private static void Awake(this BuffComponent self)
        {
            // 注册所有 BuffRun 执行器
            foreach (Type type in CodeTypes.Instance.GetTypes(typeof(BuffRunAttribute)))
            {
                IBuffRun iBuffRun = Activator.CreateInstance(type) as IBuffRun;
                if (iBuffRun == null)
                {
                    Log.Error($"BuffRun Action {type.Name} 需要继承 IBuffRun");
                    continue;
                }

                object[] attrs = type.GetCustomAttributes(typeof(BuffRunAttribute), false);
                if (attrs.Length == 0)
                {
                    continue;
                }

                foreach (object attr in attrs)
                {
                    BuffRunAttribute buffRunAttribute = attr as BuffRunAttribute;
                    self.AllBuffRun[buffRunAttribute.Type] = iBuffRun;
                }
            }
        }

        [EntitySystem]
        private static void Destroy(this BuffComponent self)
        {
            self.AllBuffRun.Clear();
            self.AllBuff.Clear();
        }

        ///<summary>执行Buff</summary>
        public static void Run(this BuffComponent self, Buff buff)
        {
            if (!self.AllBuffRun.TryGetValue(buff.Config.BuffType, out IBuffRun buffRun))
            {
                return;
            }

            LSEntity unit = buff.BuffForm;
            buff.IsRun = true;
            buffRun.Run(unit, buff);
        }

        ///<summary>停止Buff</summary>
        public static void Stop(this BuffComponent self, Buff buff)
        {
            LSEntity unit = buff.BuffForm;
            if (buff.IsRun && self.AllBuffRun.TryGetValue(buff.Config.BuffType, out IBuffRun buffRun))
            {
                buff.IsRun = false;
                buffRun.Stop(unit, buff);
            }
            UnitBuffComponent unitBuff = unit?.GetComponent<UnitBuffComponent>();
            if (unitBuff != null && unitBuff.Buffs.Remove(buff))
            {
                self.AllBuff.Remove(buff);
            }
        }

        ///<summary>Buff回滚</summary>
        public static void RollBack(this BuffComponent self, Buff buff)
        {
            if (buff.IsRun && self.AllBuffRun.TryGetValue(buff.Config.BuffType, out IBuffRun buffRun))
            {
                buffRun.RollBack(buff.BuffForm, buff);
            }
        }

        ///<summary>添加Buff</summary>
        [EnableAccessEntiyChild]
        public static Buff AddBuff(this BuffComponent self, LSEntity buffForm, LSEntity unit, int buffId)
        {
            UnitBuffComponent unitBuff = unit.GetComponent<UnitBuffComponent>();
            if (unitBuff == null)
            {
                return null;
            }
            Buff buff = unitBuff.AddChild<Buff, int, LSEntity>(buffId, buffForm);
            buff.Frame = self.LSWorld().Frame;
            unitBuff.Buffs.Add(buff);
            self.AllBuff.Add(buff);
            return buff;
        }

        ///<summary>添加Buff（已构造）</summary>
        public static Buff AddBuff(this BuffComponent self, Buff buff)
        {
            self.AllBuff.Add(buff);
            return buff;
        }

        ///<summary>移除Buff</summary>
        public static void RemoveBuff(this BuffComponent self, Buff buff)
        {
            self.AllBuff.Remove(buff);
        }
    }
}
