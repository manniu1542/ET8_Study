using System;

namespace ET
{
    [FriendOf(typeof(FrameTimerComponent))]
    [FriendOf(typeof(FrameTimeAction))]
    [EntitySystemOf(typeof(FrameTimerComponent))]
    [LSEntitySystemOf(typeof(FrameTimerComponent))]
    public static partial class FrameTimerComponentSystem
    {
        [EntitySystem]
        private static void Awake(this FrameTimerComponent self)
        {
            // 对所有的执行时间帧接口进行注册登记
            foreach (Type type in CodeTypes.Instance.GetTypes(typeof(FrameTimerAttribute)))
            {
                IFrameTimer iFrameTimer = Activator.CreateInstance(type) as IFrameTimer;
                if (iFrameTimer == null)
                {
                    Log.Error($"FrameTimer Action {type.Name} 需要继承 IFrameTimer");
                    continue;
                }

                object[] attrs = type.GetCustomAttributes(typeof(FrameTimerAttribute), false);
                if (attrs.Length == 0)
                {
                    continue;
                }

                foreach (object attr in attrs)
                {
                    FrameTimerAttribute timerAttribute = attr as FrameTimerAttribute;
                    self.TimerActions[timerAttribute.Type] = iFrameTimer;
                }
            }
        }

        [EntitySystem]
        private static void Destroy(this FrameTimerComponent self)
        {
            self.EveryFrameTimer.Clear();
            self.FrameTimeIds.Clear();
            self.TimerActions.Clear();
            self.AllFrameTimeAction.Clear();
        }

        [LSEntitySystem]
        private static void LSUpdate(this FrameTimerComponent self)
        {
            self.UpdateTime();
        }

        ///<summary>更新帧时间</summary>
        public static void UpdateTime(this FrameTimerComponent self)
        {
            int count = self.EveryFrameTimer.Count;
            if (count > 0)
            {
                for (int i = 0; i < count; ++i)
                {
                    long timerId = self.EveryFrameTimer.Dequeue();
                    FrameTimeAction timerAction = self.GetChild<FrameTimeAction>(timerId);
                    if (timerAction == null)
                    {
                        continue;
                    }

                    self.Run(timerAction);
                }
            }

            if (self.FrameTimeIds.Count == 0)
            {
                return;
            }

            // 对帧时间进行处理
            for (int i = self.FrameTimeIds.Count - 1; i >= 0; i--)
            {
                long id = self.FrameTimeIds[i];
                FrameTimeAction timeAction = self.GetChild<FrameTimeAction>(id);
                if (timeAction != null)
                {
                    timeAction.CurrentTime += LSConstValue.UpdateInterval;
                    if (timeAction.CurrentTime >= timeAction.Time)
                    {
                        self.Run(timeAction);
                    }
                }
            }
        }

        ///<summary>运行</summary>
        private static void Run(this FrameTimerComponent self, FrameTimeAction timerAction)
        {
            switch (timerAction.FrameTimer)
            {
                case FrameTimerType.OnceTimer:
                {
                    int type = timerAction.Type;
                    if (!self.TimerActions.TryGetValue(type, out IFrameTimer timer))
                    {
                        Log.Error($"not found timer action: {type}");
                        return;
                    }

                    timer.Handle(timerAction.Object);
                    self.Remove(timerAction.Id);
                    break;
                }
                case FrameTimerType.RepeatedTimer:
                case FrameTimerType.BuffRepeatedTimer:
                {
                    int type = timerAction.Type;
                    self.AddTimer(timerAction);
                    if (!self.TimerActions.TryGetValue(type, out IFrameTimer timer))
                    {
                        Log.Error($"not found timer action: {type}");
                        return;
                    }

                    timer.Handle(timerAction.Object);
                    break;
                }
            }
        }

        ///<summary>添加</summary>
        private static void AddTimer(this FrameTimerComponent self, FrameTimeAction timer)
        {
            if (timer.FrameTimer != FrameTimerType.OnceTimer && timer.Time == 0)
            {
                self.EveryFrameTimer.Enqueue(timer.Id);
                return;
            }

            self.FrameTimeIds.Add(timer.Id);
        }

        ///<summary>设置帧</summary>
        public static void SetTimeActionFrame(this FrameTimerComponent self, long id, int frame)
        {
            FrameTimeAction timerAction = self.AllFrameTimeAction.Find(f => f.Id == id);
            if (timerAction != null)
            {
                timerAction.Frame = frame;
            }
        }

        ///<summary>移除</summary>
        public static bool Remove(this FrameTimerComponent self, ref long id)
        {
            long i = id;
            id = 0;
            return self.Remove(i);
        }

        ///<summary>内部移除</summary>
        public static bool Remove(this FrameTimerComponent self, long id)
        {
            if (id == 0)
            {
                return false;
            }

            FrameTimeAction timerAction = self.GetChild<FrameTimeAction>(id);
            if (timerAction == null)
            {
                return false;
            }

            self.FrameTimeIds.Remove(timerAction.Id);
            self.AllFrameTimeAction.Remove(timerAction);
            timerAction.Dispose();
            return true;
        }

        ///<summary>间隔多少毫秒执行</summary>
        public static long NewOnceTimer(this FrameTimerComponent self, long time, int type, object args)
        {
            if (time < 50)
            {
                Log.Error($"time too small: {time}");
                return 0;
            }

            FrameTimeAction timer = self.AddChild<FrameTimeAction>();
            timer.Frame = self.GetParent<LSWorld>().Frame;
            timer.FrameTimer = FrameTimerType.OnceTimer;
            timer.Object = args;
            timer.Time = time;
            timer.Type = type;
            self.AddTimer(timer);
            self.AllFrameTimeAction.Add(timer);
            return timer.Id;
        }

        ///<summary>每帧执行</summary>
        public static long NewFrameTimer(this FrameTimerComponent self, int type, object args)
        {
            return self.NewRepeatedTimerInner(0, type, args);
        }

        ///<summary>每帧执行(Buff专用)</summary>
        public static long NewBuffFrameTimer(this FrameTimerComponent self, int type, object args)
        {
            FrameTimeAction timer = self.AddChild<FrameTimeAction>();
            timer.Frame = self.GetParent<LSWorld>().Frame;
            timer.FrameTimer = FrameTimerType.BuffRepeatedTimer;
            timer.Object = args;
            timer.Time = 0;
            timer.Type = type;
            self.AddTimer(timer);
            self.AllFrameTimeAction.Add(timer);
            return timer.Id;
        }

        ///<summary>创建一个RepeatedTimer</summary>
        private static long NewRepeatedTimerInner(this FrameTimerComponent self, long time, int type, object args)
        {
            FrameTimeAction timer = self.AddChild<FrameTimeAction>();
            timer.Frame = self.GetParent<LSWorld>().Frame;
            timer.FrameTimer = FrameTimerType.RepeatedTimer;
            timer.Object = args;
            timer.Time = time;
            timer.Type = type;
            self.AddTimer(timer);
            self.AllFrameTimeAction.Add(timer);
            return timer.Id;
        }

        ///<summary>间隔多少毫秒重复执行</summary>
        public static long NewRepeatedTimer(this FrameTimerComponent self, long time, int type, object args)
        {
            if (time < 50)
            {
                Log.Error($"time too small: {time}");
                return 0;
            }

            return self.NewRepeatedTimerInner(time, type, args);
        }
    }

    [FriendOf(typeof(FrameTimeAction))]
    [EntitySystemOf(typeof(FrameTimeAction))]
    [LSEntitySystemOf(typeof(FrameTimeAction))]
    public static partial class FrameTimeActionSystem
    {
        [EntitySystem]
        private static void Awake(this FrameTimeAction self)
        {
        }

        [EntitySystem]
        private static void Destroy(this FrameTimeAction self)
        {
            self.Object = null;
            self.Time = 0;
            self.CurrentTime = 0;
            self.FrameTimer = FrameTimerType.None;
            self.Type = 0;
            self.Frame = 0;
        }
    }
}