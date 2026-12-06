using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSProjectileComponent))]
    [EntitySystemOf(typeof(LSProjectileSystemComponent))]
    [LSEntitySystemOf(typeof(LSProjectileSystemComponent))]
    public static partial class LSProjectileSystem
    {
        [EntitySystem]
        private static void Awake(this LSProjectileSystemComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSProjectileSystemComponent self)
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
                LSUnit projectile = unitComponent.GetChild<LSUnit>(id);
                if (projectile == null)
                {
                    continue;
                }
                LSProjectileComponent comp = projectile.GetComponent<LSProjectileComponent>();
                LSTransformComponent lsTransform = projectile.GetComponent<LSTransformComponent>();
                if (comp == null || lsTransform == null)
                {
                    continue;
                }

                lsTransform.Position += comp.Velocity;
                --comp.LifeFrame;

                bool hit = false;
                LSUnit target = unitComponent.GetUnit(comp.TargetUnitId);
                LSTransformComponent targetLsTransform = target?.GetComponent<LSTransformComponent>();
                if (targetLsTransform != null)
                {
                    LFloat distance = (targetLsTransform.Position - lsTransform.Position).magnitude;
                    if (distance <= new LFloat(1))
                    {
                        LSHealthComponent health = target.GetComponent<LSHealthComponent>();
                    
                        // health.Damage(health, comp.Damage);
                        hit = true;
                    }
                }

                if (hit || comp.LifeFrame <= 0)
                {
                    EventSystem.Instance.Publish(self.LSWorld(),new UnitEvent_AddDestroy()
                    {
                        unitId =  self.Parent.Id
                    });
                
                }
            }
        }
    }
}
