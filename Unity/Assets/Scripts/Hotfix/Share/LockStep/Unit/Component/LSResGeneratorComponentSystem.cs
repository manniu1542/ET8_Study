namespace ET
{
    [EntitySystemOf(typeof(LSResGeneratorComponent))]
    public static partial class LSResGeneratorComponentSystem
    {
        [LSUnitComponent("ResGenerator")]
        public class LSResGeneratorComponentCreator : ALSUnitComponentCreator<LSResGeneratorComponent>
        {
            public override LSResGeneratorComponent CreateComponent(LSUnit unit, LSUnitCreateInfo info)
            {
                return unit.AddComponent<LSResGeneratorComponent>();
            }

            public override void InitBuild(LSResGeneratorComponent cpt, LSUnitCreateInfo info, BuildConfig config)
            {
                cpt.AmountPerInterval = config.ResCreaterCount;
                cpt.IntervalFrame = config.ResInterval;
                cpt.TimerFrame = 0;
            }
        }

        [EntitySystem]
        private static void Awake(this LSResGeneratorComponent self)
        {
            
        }

        [EntitySystem]
        private static void Destroy(this LSResGeneratorComponent self)
        {
            self.AmountPerInterval = 0;
            self.IntervalFrame = 0;
            self.TimerFrame = 0;
        }

  
    }
}
