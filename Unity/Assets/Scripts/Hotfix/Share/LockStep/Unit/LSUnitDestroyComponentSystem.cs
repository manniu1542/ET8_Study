using System;
using System.Collections.Generic;

namespace ET
{
    [Event(SceneType.LockStep)]
    public class UnitDestroy_Event : AEvent<LSWorld, UnitEvent_AddDestroy>
    {
        protected override async ETTask Run(LSWorld root, UnitEvent_AddDestroy args)
        {
            var scr = root.GetComponent<LSUnitDestroyComponent>();
            scr?.AddDestroyUnitQue(args.unitId);

            await ETTask.CompletedTask;
        }
    }

    [FriendOf(typeof(LSUnitDestroyComponent))]
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSTargetComponent))]
    [FriendOf(typeof(LSProjectileComponent))]
    [FriendOf(typeof(LSTransformComponent))]
    [EntitySystemOf(typeof(LSUnitDestroyComponent))]
    [LSEntitySystemOf(typeof(LSUnitDestroyComponent))]
    public static partial class LSUnitDestroyComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSUnitDestroyComponent self)
        {
            self.QueueDestroyUnit = new Queue<long>();
        }

        [EntitySystem]
        private static void Destroy(this LSUnitDestroyComponent self)
        {
            self.QueueDestroyUnit.Clear();
        }

        /// <summary>把 UnitId 放进销毁队列，真正销毁在 LSUpdate 中完成。</summary>
        public static void AddDestroyUnitQue(this LSUnitDestroyComponent self, long unitId)
        {
            self.QueueDestroyUnit.Enqueue(unitId);
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSUnitDestroyComponent self)
        {
            if (self.QueueDestroyUnit == null || self.QueueDestroyUnit.Count == 0)
            {
                return;
            }

            LSWorld world = self.LSWorld();
            LSUnitComponent unitComponent = world.GetComponent<LSUnitComponent>();
            foreach (long unitId in self.QueueDestroyUnit)
            {
                LSUnit unit = unitComponent?.GetUnit(unitId);
                if (unit == null)
                {
                    continue;
                }

                LSMapComponent mapComponent = world?.GetComponent<LSMapComponent>();
                LSTransformComponent transform = unit.GetComponent<LSTransformComponent>();
                int configId = unit.ConfigId;
                if (mapComponent != null && transform != null &&
                    UnitConfigCategory.Instance.Contain(configId) &&
                    (LSUnitType)UnitConfigCategory.Instance.Get(configId).Type == LSUnitType.Build)
                {
                    mapComponent.RemoveBuildObstacle(transform.Position, configId);
                }

                unit.UnregisterCollision();
                unit.Dispose();
            }
        }
    }
}