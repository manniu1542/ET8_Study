namespace ET
{
    [EntitySystemOf(typeof(LSLifeTimeComponent))]
    [LSEntitySystemOf(typeof(LSLifeTimeComponent))]
    public static partial class LSLifeTimeComponentSystem
    {
        [LSUnitComponent("LifeTime")]
        public class LSLifeTimeComponentCreator : ALSUnitComponentCreator<LSLifeTimeComponent>
        {
            public override LSLifeTimeComponent CreateComponent(LSUnit unit, LSUnitCreateInfo info)
            {
                return unit.AddComponent<LSLifeTimeComponent>();
            }

            public override void InitBullet(LSLifeTimeComponent cpt, LSUnitCreateInfo info, BulletConfig config, LSUnit parent)
            {
                cpt.LiveFrameCount = config.LiveFrameCount;
            }
        }

        [EntitySystem]
        private static void Awake(this LSLifeTimeComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSLifeTimeComponent self)
        {
            self.LiveFrameCount = 0;
        }

     
        public static void CheckLife(this LSLifeTimeComponent self)
        {
            if (self.LiveFrameCount <= 0)
            {
                return;
            }

            self.LiveFrameCount--;
            if (self.LiveFrameCount <= 0)
            {
                self.GetParent<LSUnit>().IsDead = true;
                EventSystem.Instance.Publish(self.LSWorld(), new UnitEvent_AddDestroy()
                {
                    unitId = self.Parent.Id
                });
            }
        }
    }
}
