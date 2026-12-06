using Lockstep.Collision;
using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(LSUnit))]
    [FriendOf(typeof(LSTransformComponent))]
    [FriendOf(typeof(LSCollisionComponent))]
    [EntitySystemOf(typeof(LSUnit))]
    public static partial class LSUnitSystem
    {
        [EntitySystem]
        public static void Awake(this LSUnit self,long playerId,int configId)
        {
            self.PlayerId = playerId;
            self.ConfigId = configId;
            self.IsDead = false;

        }
        [EntitySystem]
        private static void Destroy(this LSUnit self)
        {
            self.PlayerId = 0;
            self.ConfigId = 0;
            self.IsDead = true;
        }
        
        /// <summary>
        /// 派生类 Awake 中显式调用：挂 TransformComponent + CollisionComponent 并注册到碰撞世界。
        /// 必须先挂 Transform，因为 CollisionComponent.Awake 会取 Parent 的 TransformComponent。
        /// </summary>
        [EnableAccessEntiyChild]
        public static void InitBase(this LSUnit self, long playerId, int faction, LVector3 position, LQuaternion rotation,
            bool isStatic, int collisionType, LFloat radius, LVector3 scale)
        {
            self.PlayerId = playerId;
        

            LSTransformComponent lsTransform = self.AddComponent<LSTransformComponent>();
            lsTransform.Position = position;
            lsTransform.Rotation = rotation;

            CollisionInfo info = new CollisionInfo()
            {
                Type = collisionType,
                IsChild = false,
                Local = LVector3.zero,
                Scale = scale,
                Radius = radius,
            };
            // self.AddComponent<LSCollisionComponent, CollisionInfo, bool, LVector3>(info, isStatic, position);

            LSWorldCollisionComponent lsWorldCollision = self.LSWorld().GetComponent<LSWorldCollisionComponent>();
            if (lsWorldCollision != null)
            {
                lsWorldCollision.Units.Add(self);
                LSCollisionComponent lsCollision = self.GetComponent<LSCollisionComponent>();
                if (!lsWorldCollision.GoodsList.Contains(lsCollision))
                {
                    lsWorldCollision.GoodsList.Add(lsCollision);
                }
            }
        }

        /// <summary>实体销毁时从碰撞世界注销，避免悬空引用。</summary>
        public static void UnregisterCollision(this LSUnit self)
        {
            LSWorldCollisionComponent lsWorldCollision = self.LSWorld()?.GetComponent<LSWorldCollisionComponent>();
            if (lsWorldCollision == null)
            {
                return;
            }
            lsWorldCollision.Units.Remove(self);
            LSCollisionComponent lsCollision = self.GetComponent<LSCollisionComponent>();
            if (lsCollision != null)
            {
                lsWorldCollision.GoodsList.Remove(lsCollision);
            }
        }
    }
}
