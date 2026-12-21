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
            self.TeamId = playerId;
            self.ConfigId = configId;
            self.IsDead = false;

        }
        [EntitySystem]
        private static void Destroy(this LSUnit self)
        {
            self.TeamId = 0;
            self.ConfigId = 0;
            self.IsDead = true;
        }
        
     

     
    }
}
