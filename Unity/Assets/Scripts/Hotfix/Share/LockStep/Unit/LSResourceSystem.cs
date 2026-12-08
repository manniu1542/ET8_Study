namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSResourceGenComponent))]
    [EntitySystemOf(typeof(LSResourceSystemComponent))]
    [LSEntitySystemOf(typeof(LSResourceSystemComponent))]
    public static partial class LSResourceSystem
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
                if (building == null)
                {
                    continue;
                }
                LSResourceGenComponent gen = building.GetComponent<LSResourceGenComponent>();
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
                    owner.ResourcesCount += gen.AmountPerInterval;
                    owner.PublishResChanged();
                }
            }
        }
    }
}
