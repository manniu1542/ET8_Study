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
                cpt.SpawnUnitConfigId = config.SpawnerUnit;
                cpt.SpawnIntervalFrame = config.SpawnerInterval;
                cpt.TimerFrame = 0;
                cpt.QueueCount = 0;
            }
        }

        [EntitySystem]
        private static void Awake(this LSSpawnerUnitComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSSpawnerUnitComponent self)
        {
            self.SpawnUnitConfigId = 0;
            self.SpawnIntervalFrame = 0;
            self.TimerFrame = 0;
            self.QueueCount = 0;
            self.GatherPoint = default;
        }

        public static void Enqueue(this LSSpawnerUnitComponent self, int count = 1)
        {
            if (self == null || count <= 0)
            {
                return;
            }

            self.QueueCount += count;
        }

        public static bool TryTick(this LSSpawnerUnitComponent self)
        {
            if (self == null || self.QueueCount <= 0 || self.SpawnIntervalFrame <= 0)
            {
                return false;
            }

            ++self.TimerFrame;
            if (self.TimerFrame < self.SpawnIntervalFrame)
            {
                return false;
            }

            self.TimerFrame = 0;
            --self.QueueCount;
            return true;
        }
    }
}
