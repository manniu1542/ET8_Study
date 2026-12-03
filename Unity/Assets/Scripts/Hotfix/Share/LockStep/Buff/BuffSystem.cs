using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(Buff))]
    [FriendOf(typeof(FrameTimerComponent))]
    [EntitySystemOf(typeof(Buff))]
    [LSEntitySystemOf(typeof(Buff))]
    public static partial class BuffSystem
    {
        [EntitySystem]
        private static void Awake(this Buff self, int buffId, LSEntity buffForm)
        {
            self.BuffId = buffId;
            self.BuffForm = buffForm;
            self.Duration = new LFloat(true, (int)(self.Config.Duration * 1000));
            self.AffectValue = new LFloat(true, (int)(self.Config.AffectValue * 1000));
        }

        [EntitySystem]
        private static void Destroy(this Buff self)
        {
            if (self.Timer != 0)
            {
                LSWorld world = self.LSWorld();
                FrameTimerComponent frameTimer = world?.GetComponent<FrameTimerComponent>();
                frameTimer?.Remove(ref self.Timer);
            }
            self.Added = LFloat.zero;
            self.AddTime = LFloat.zero;
            self.IsDerogation = false;
            self.SurplusTime = 0;
            self.Duration = LFloat.zero;
            self.AffectValue = LFloat.zero;
            self.BuffForm = null;
            self.IsRun = false;
            self.Frame = 0;
        }

        ///<summary>获取减控(控制时间)值</summary>
        public static long GetReductionRatioValue(this Buff self, LFloat v)
        {
            LFloat to = self.Duration * v;
            to += self.AddTime;
            return to._val;
        }

        ///<summary>开始计时</summary>
        public static void StartTime(this Buff self, long time)
        {
            self.SurplusTime = time;
            self.Timer = self.LSWorld().GetComponent<FrameTimerComponent>().NewBuffFrameTimer(TimerType.FrameTimerBuff, self);
        }

        ///<summary>设置添加值</summary>
        public static void SetAdded(this Buff self, LFloat added, bool istime)
        {
            if (!istime)
                self.Added += added;
            else
                self.AddTime += added;
        }
    }
}
