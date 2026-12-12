namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSResGeneratorComponent))]
    [EntitySystemOf(typeof(LSResourceSystemComponent))]
    [LSEntitySystemOf(typeof(LSResourceSystemComponent))]
    public static partial class LSResourceSystemComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSResourceSystemComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSResourceSystemComponent self)
        {
            LSWorld world = self.LSWorld();
            LSUnitComponent unitComponent = world.GetComponent<LSUnitComponent>();
            LSPlayerComponent playerComponent = world.GetComponent<LSPlayerComponent>();
            if (unitComponent == null || playerComponent == null)
            {
                return;
            }

            foreach (long id in unitComponent.Children.Keys)
            {
                LSUnit building = unitComponent.GetChild<LSUnit>(id);
                if (building == null&&building.IsDead)
                {
                    continue;
                }
                LSResGeneratorComponent gen = building.GetComponent<LSResGeneratorComponent>();
                if (gen == null || gen.IntervalFrame <= 0)
                {
                    continue;
                }

                ++gen.TimerFrame;
                if (gen.TimerFrame < gen.IntervalFrame)
                {
                    continue;
                }

                gen.TimerFrame = 0;
                LSPlayer owner = playerComponent.GetChild<LSPlayer>(building.PlayerId);
                if (owner != null)
                {
                    owner.AddRes(gen.AmountPerInterval);
                    
                    Room room = self.LSWorld().Parent.IScene as Room;
                    EventSystem.Instance.Publish(room, new LSBuildResAdd()
                    {
                        unitId = building.Id,
                        addResCount = gen.AmountPerInterval,
                    });
                }
            }
        }
    }
}
