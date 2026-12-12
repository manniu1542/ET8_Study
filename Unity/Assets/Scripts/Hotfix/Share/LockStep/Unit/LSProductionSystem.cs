using System.Collections.Generic;
using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSSpawnerUnitComponent))]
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
                LSSpawnerUnitComponent spawner = building.GetComponent<LSSpawnerUnitComponent>();
                if (spawner == null || spawner.QueueCount <= 0 || spawner.SpawnIntervalFrame <= 0)
                {
                    continue;
                }

                ++spawner.TimerFrame;
                if (spawner.TimerFrame < spawner.SpawnIntervalFrame)
                {
                    continue;
                }

                spawner.TimerFrame = 0;
                --spawner.QueueCount;

                int configId = spawner.SpawnUnitConfigId;

                LVector3 spawnPos = building.GetComponent<LSTransformComponent>().Position
                                    + new LVector3(new LFloat(2), LFloat.zero, LFloat.zero);
                // LSUnitCreator.AddArmyUnit(world, building.PlayerId, building.Faction, configId,
                //     spawnPos, 100, new LFloat(5), new LFloat(1), 10, 100);
            }
        }
    }
}
