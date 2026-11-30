using Lockstep.Collision;

namespace ET
{
    [FriendOf(typeof(WorldCollisionComponent))]
    [FriendOf(typeof(CollisionComponent))]
    [EntitySystemOf(typeof(WorldCollisionComponent))]
    [LSEntitySystemOf(typeof(WorldCollisionComponent))]
    public static partial class WorldCollisionComponentSystem
    {
        [EntitySystem]
        private static void Awake(this WorldCollisionComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this WorldCollisionComponent self)
        {
            self.Units.Clear();
            self.GoodsList.Clear();
        }
        [LSEntitySystem]
        private static void LSUpdate(this WorldCollisionComponent self)
        {
            self.UpdateCollision();
        }
        ///<summary>更新帧碰撞</summary>
        [EnableAccessEntiyChild]
        public static void UpdateCollision(this WorldCollisionComponent self)
        {
            if (self == null)
            {
                return;
            }
            for (int i = 0; i < self.Units.Count; i++)
            {
                CollisionComponent unitCollision = self.Units[i].GetComponent<CollisionComponent>();
                if (unitCollision == null)
                {
                    continue;
                }
                if (unitCollision.IsEnabled)
                {
                    unitCollision.SetTransform();
                    self.TriggerTesting(unitCollision);
                    unitCollision.SetTrigger();
                }
            }
        }

        ///<summary>触发检测（全量）</summary>
        public static void TriggerTesting(this WorldCollisionComponent self, CollisionComponent unitCollision)
        {
            for (int i = 0; i < self.GoodsList.Count; i++)
            {
                CollisionComponent goods = self.GoodsList[i];
                if (!goods.IsEnabled)
                {
                    continue;
                }
                if (Utils.TestSphereSphere(unitCollision.BoundSphere, goods.BoundSphere))
                {
                    if (BaseShape.TestShapeWithShape(unitCollision.Collider, goods.Collider))
                    {
                        unitCollision.AddTrigger(goods);
                    }
                }
            }
        }

        ///<summary>触发检测（带 z 轴距离范围过滤）</summary>
        public static void TriggerTesting(this WorldCollisionComponent self, CollisionComponent unitCollision, DistanceInfo info)
        {
            for (int i = 0; i < self.GoodsList.Count; i++)
            {
                CollisionComponent goods = self.GoodsList[i];
                if (!goods.IsEnabled)
                {
                    continue;
                }
                if (goods.Transform.Position.z <= info.Max && goods.Transform.Position.z >= info.Min)
                {
                    if (Utils.TestSphereSphere(unitCollision.BoundSphere, goods.BoundSphere))
                    {
                        if (BaseShape.TestShapeWithShape(unitCollision.Collider, goods.Collider))
                        {
                            unitCollision.AddTrigger(goods);
                        }
                    }
                }
            }
        }
    }
}
