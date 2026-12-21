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
        
            LSPlayerComponent playerComponent = world.GetComponent<LSPlayerComponent>();
            if ( self.scrLSUnitCpt == null || playerComponent == null)
            {
                return;
            }
            var soldierIds = self.scrLSUnitCpt.GetAllTypeUnitFromType(LSUnitType.Build);
            if (soldierIds == null)
            {
                return;
            }
          
            foreach (long id in soldierIds)
            {
                LSUnit building =  self.scrLSUnitCpt.GetUnitNotDeath(id);
                if (building == null)//刷新建筑的id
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
                LSPlayer owner = playerComponent.GetChild<LSPlayer>(building.TeamId);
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
