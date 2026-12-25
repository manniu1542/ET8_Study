using System.Collections.Generic;
using DotRecast.Core;
using Lockstep.Collision;

namespace ET
{
    [FriendOf(typeof(LSWorldCollisionComponent))]
    [FriendOf(typeof(LSCollisionComponent))]
    [EntitySystemOf(typeof(LSWorldCollisionComponent))]
    [LSEntitySystemOf(typeof(LSWorldCollisionComponent))]
    public static partial class LSWorldCollisionComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSWorldCollisionComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSWorldCollisionComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSWorldCollisionComponent self)
        {
            self.UpdateCollision();
        }

        ///<summary>更新帧碰撞</summary>
        [EnableAccessEntiyChild]
        public static void UpdateCollision(this LSWorldCollisionComponent self)
        {
            if (self == null)
            {
                return;
            }

            var allSolodertUnit = self.scrLSUnitCpt.GetAllTypeUnitFromType(LSUnitType.Soloder);
            allSolodertUnit.ForEach(x =>
            {
                LSUnit lsUnit = self.scrLSUnitCpt.GetUnitNotDeath(x);
                if (lsUnit == null) return;
                LSCollisionComponent unitLsCollision = lsUnit.GetComponent<LSCollisionComponent>();
                if (unitLsCollision == null)
                {
                    return;
                }
                if (unitLsCollision.IsEnabled)
                {
                    unitLsCollision.SetTransform();
                }
            });
    
            var allBulletUnit = self.scrLSUnitCpt.GetAllTypeUnitFromType(LSUnitType.Bullet);
            allBulletUnit.ForEach(x =>
            {
                LSUnit lsUnit = self.scrLSUnitCpt.GetUnitNotDeath(x);
                if (lsUnit == null) return;
                LSCollisionComponent unitLsCollision = lsUnit.GetComponent<LSCollisionComponent>();
                if (unitLsCollision == null)
                {
                    return;
                }

                if (unitLsCollision.IsEnabled)
                {
                    unitLsCollision.SetTransform();

                    self.TriggerTesting(unitLsCollision);

                    unitLsCollision.SetTrigger();
                }
            });
        }

        private static void TriggerTestingUnit(this LSWorldCollisionComponent self, long unitID, LSCollisionComponent testCollision)
        {
            LSUnit lsUnit = self.scrLSUnitCpt.GetUnitNotDeath(unitID);
            if (lsUnit == null) return;
            LSCollisionComponent unitCollision = lsUnit.GetComponent<LSCollisionComponent>();
            if (unitCollision == null || unitCollision == testCollision || !unitCollision.IsEnabled)
            {
                return;
            }

            if (Utils.TestSphereSphere(testCollision.BoundSphere, unitCollision.BoundSphere))
            {
                if (BaseShape.TestShapeWithShape(testCollision.Collider, unitCollision.Collider))
                {
                    testCollision.AddTrigger(unitCollision);
                }
            }
        }

        ///<summary>触发检测（全量）</summary>
        public static void TriggerTesting(this LSWorldCollisionComponent self, LSCollisionComponent unitLsCollision)
        {
            var allUnit = self.scrLSUnitCpt.GetAllTypeUnitFromType(LSUnitType.Build);
            allUnit.ForEach(x => self.TriggerTestingUnit(x, unitLsCollision));
            var allUnit2 = self.scrLSUnitCpt.GetAllTypeUnitFromType(LSUnitType.Soloder);
            allUnit2.ForEach(x => self.TriggerTestingUnit(x, unitLsCollision));
        }
    }
}