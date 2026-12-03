using System.Collections.Generic;
using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSProductionComponent))]
    [EntitySystemOf(typeof(LSProductionSystemComponent))]
    [LSEntitySystemOf(typeof(LSProductionSystemComponent))]
    public static partial class LSProductionSystem
    {
        [EntitySystem]
        private static void Awake(this LSProductionSystemComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSProductionSystemComponent self)
        {
            LSWorld world = self.LSWorld();
            LSUnitComponent unitComponent = world.GetComponent<LSUnitComponent>();
            if (unitComponent == null)
            {
                return;
            }

            using var idList = ListComponent<long>.Create();
            idList.AddRange(unitComponent.Children.Keys);
            foreach (long id in idList)
            {
                LSUnit building = unitComponent.GetChild<LSUnit>(id);
                if (building == null)
                {
                    continue;
                }
                LSProductionComponent production = building.GetComponent<LSProductionComponent>();
                if (production == null || production.QueueCount <= 0 || production.ProduceIntervalFrame <= 0)
                {
                    continue;
                }

                ++production.TimerFrame;
                if (production.TimerFrame < production.ProduceIntervalFrame)
                {
                    continue;
                }

                production.TimerFrame = 0;
                --production.QueueCount;

                LSArmyUnitType armyType = production.ProduceConfigId == 2
                    ? LSArmyUnitType.Ranged
                    : LSArmyUnitType.Melee;

                LVector3 spawnPos = building.GetComponent<TransformComponent>().Position
                                    + new LVector3(new LFloat(2), LFloat.zero, LFloat.zero);
                LSRTSUnitFactory.CreateArmyUnit(world, building.PlayerId, building.Faction, armyType,
                    spawnPos, 100, new LFloat(5), new LFloat(1), 10, 100);
            }
        }
    }
}
