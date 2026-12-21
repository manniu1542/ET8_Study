namespace ET
{
    [EntitySystemOf(typeof(LSTargetComponent))]
    public static partial class LSTargetComponentSystem
    {
        [LSUnitComponent("Target")]
        public class LSTargetComponentCreator : ALSUnitComponentCreator<LSTargetComponent>
        {
            public override LSTargetComponent CreateComponent(LSUnit unit, LSUnitCreateInfo info)
            {
                return unit.AddComponent<LSTargetComponent>();
            }
        }

        [EntitySystem]
        private static void Awake(this LSTargetComponent self)
        {
            self.TargetUnitId = 0;
        }

        [EntitySystem]
        private static void Destroy(this LSTargetComponent self)
        {
            self.TargetUnitId = 0;
        }
    }
}
