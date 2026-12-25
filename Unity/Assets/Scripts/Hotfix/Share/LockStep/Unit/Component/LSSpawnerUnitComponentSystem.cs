using Lockstep.Math;

namespace ET
{
    [EntitySystemOf(typeof(LSSpawnerUnitComponent))]
    public static partial class LSSpawnerUnitComponentSystem
    {
        [LSUnitComponent("SpawnerUnit")]
        public class LSSpawnerUnitComponentCreator : ALSUnitComponentCreator<LSSpawnerUnitComponent>
        {
            public override LSSpawnerUnitComponent CreateComponent(LSUnit unit, LSUnitCreateInfo info)
            {
                return unit.AddComponent<LSSpawnerUnitComponent>();
            }

            public override void InitBuild(LSSpawnerUnitComponent cpt, LSUnitCreateInfo info, BuildConfig config)
            {
                cpt.ProduceConfigId = config.SpawnerUnit;
                cpt.ProduceIntervalFrame = config.SpawnerInterval;
                cpt.TimerFrame = 0;
                cpt.QueueCount = 0;
                int targetPos = (int)((config.scaleX / 2f + 1) * 1000);
                cpt.GatherPoint = info.V3Pos + new LVector3(new LFloat(string.Empty,targetPos), LFloat.zero, LFloat.zero);
            }
        }

        [EntitySystem]
        private static void Awake(this LSSpawnerUnitComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSSpawnerUnitComponent self)
        {
            self.ProduceConfigId = 0;
            self.ProduceIntervalFrame = 0;
            self.TimerFrame = 0;
            self.QueueCount = 0;
            self.GatherPoint = LVector3.zero;
        }

        /// <summary>向生产队列追加 count 个待生产单位。</summary>
        public static void Enqueue(this LSSpawnerUnitComponent self, int count = 1)
        {
            if (self == null || count <= 0)
            {
                return;
            }

            self.QueueCount += count;
        }

        /// <summary>推进一帧计时；返回 true 表示本帧完成一个单位的生产。</summary>
        public static bool TryTick(this LSSpawnerUnitComponent self)
        {
            if (self == null || self.QueueCount <= 0 || self.ProduceIntervalFrame <= 0)
            {
                return false;
            }

            ++self.TimerFrame;
            if (self.TimerFrame < self.ProduceIntervalFrame)
            {
                return false;
            }

            self.TimerFrame = 0;
            --self.QueueCount;
            return true;
        }


        public static void Reset(this LSSpawnerUnitComponent self)
        {
            self.TimerFrame = 0;
        }
    }
}
