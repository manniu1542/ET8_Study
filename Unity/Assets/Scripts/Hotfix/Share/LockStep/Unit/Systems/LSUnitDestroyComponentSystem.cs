using System;
using System.Collections.Generic;
using DotRecast.Core;
using Lockstep.Math;

namespace ET
{
    [Event(SceneType.LockStepClient | SceneType.LockStepServer)]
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
    [FriendOfAttribute(typeof(ET.LSPlayer))]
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
            if (self.QueueDestroyUnit == null)
            {
                return;
            }

            while (self.QueueDestroyUnit.Count > 0)
            {
                var unitId = self.QueueDestroyUnit.Dequeue();

                LSUnit unit = self.scrLSUnitCpt?.GetUnit(unitId);
                if (unit == null)
                {
                    continue;
                }

                LSTransformComponent transform = unit.GetComponent<LSTransformComponent>();
                LVector3 v3pos = transform.Position;
                int configId = unit.ConfigId;
                long TeamId = unit.TeamId;
                LSUnitType unitType = unit.Type;

                EventSystem.Instance.Publish(self.LSWorld(), new UnitEvent_Destroy()
                {
                    TeamId = TeamId,
                    unitId = unitId,
                    type = unitType,
                    V3Pos = v3pos,
                    ConfigId = configId,
                });
                self.scrLSUnitCpt.RemoveUnit(unitId);
            }
        }

        public static void AddRemovePlayerAllUnit(this LSUnitDestroyComponent self, LSPlayer player)
        {
            player.listBuildIds.ForEach(x => { self.AddDestroyUnitQue(x); });
            player.listSoldierIds.ForEach(x => { self.AddDestroyUnitQue(x); });
            player.listBulletIds.ForEach(x => { self.AddDestroyUnitQue(x); });
        }
    }
}