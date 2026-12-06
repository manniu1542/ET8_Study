using Lockstep.Collision;

namespace ET
{
    [FriendOf(typeof(LSWorldCollisionComponent))]
    [FriendOf(typeof(LSCollisionComponent))]
    [EntitySystemOf(typeof(LSWorldCollisionComponent))]
    [LSEntitySystemOf(typeof(LSWorldCollisionComponent))]
    public static partial class WorldCollisionComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSWorldCollisionComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSWorldCollisionComponent self)
        {
            self.Units.Clear();
            self.GoodsList.Clear();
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
            for (int i = 0; i < self.Units.Count; i++)
            {
                LSCollisionComponent unitLsCollision = self.Units[i].GetComponent<LSCollisionComponent>();
                if (unitLsCollision == null)
                {
                    continue;
                }
                if (unitLsCollision.IsEnabled)
                {
                    unitLsCollision.SetTransform();
                    self.TriggerTesting(unitLsCollision);
                    unitLsCollision.SetTrigger();
                }
            }
        }

        ///<summary>触发检测（全量）</summary>
        public static void TriggerTesting(this LSWorldCollisionComponent self, LSCollisionComponent unitLsCollision)
        {
            for (int i = 0; i < self.GoodsList.Count; i++)
            {
                LSCollisionComponent goods = self.GoodsList[i];
                if (!goods.IsEnabled)
                {
                    continue;
                }
                if (Utils.TestSphereSphere(unitLsCollision.BoundSphere, goods.BoundSphere))
                {
                    if (BaseShape.TestShapeWithShape(unitLsCollision.Collider, goods.Collider))
                    {
                        unitLsCollision.AddTrigger(goods);
                    }
                }
            }
        }

     
    }
}
