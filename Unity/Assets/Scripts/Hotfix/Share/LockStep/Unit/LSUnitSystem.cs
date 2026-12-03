using Lockstep.Collision;
using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(LSUnit))]
    [FriendOf(typeof(TransformComponent))]
    [FriendOf(typeof(CollisionComponent))]
    public static partial class LSUnitSystem
    {
        /// <summary>
        /// 派生类 Awake 中显式调用：挂 TransformComponent + CollisionComponent 并注册到碰撞世界。
        /// 必须先挂 Transform，因为 CollisionComponent.Awake 会取 Parent 的 TransformComponent。
        /// </summary>
        [EnableAccessEntiyChild]
        public static void InitBase(this LSUnit self, long playerId, int faction, LVector3 position, LQuaternion rotation,
            bool isStatic, int collisionType, LFloat radius, LVector3 scale)
        {
            self.PlayerId = playerId;
            self.Faction = faction;

            TransformComponent transform = self.AddComponent<TransformComponent>();
            transform.Position = position;
            transform.Rotation = rotation;

            CollisionInfo info = new CollisionInfo()
            {
                Type = collisionType,
                IsChild = false,
                Local = LVector3.zero,
                Scale = scale,
                Radius = radius,
            };
            self.AddComponent<CollisionComponent, CollisionInfo, bool, LVector3>(info, isStatic, position);

            WorldCollisionComponent worldCollision = self.LSWorld().GetComponent<WorldCollisionComponent>();
            if (worldCollision != null)
            {
                worldCollision.Units.Add(self);
                CollisionComponent collision = self.GetComponent<CollisionComponent>();
                if (!worldCollision.GoodsList.Contains(collision))
                {
                    worldCollision.GoodsList.Add(collision);
                }
            }
        }

        /// <summary>实体销毁时从碰撞世界注销，避免悬空引用。</summary>
        public static void UnregisterCollision(this LSUnit self)
        {
            WorldCollisionComponent worldCollision = self.LSWorld()?.GetComponent<WorldCollisionComponent>();
            if (worldCollision == null)
            {
                return;
            }
            worldCollision.Units.Remove(self);
            CollisionComponent collision = self.GetComponent<CollisionComponent>();
            if (collision != null)
            {
                worldCollision.GoodsList.Remove(collision);
            }
        }
    }
}
