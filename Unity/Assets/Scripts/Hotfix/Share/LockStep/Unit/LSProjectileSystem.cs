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
                TransformComponent transform = projectile.GetComponent<TransformComponent>();
                if (comp == null || transform == null)
                {
                    continue;
                }

                transform.Position += comp.Velocity;
                --comp.LifeFrame;

                bool hit = false;
                LSUnit target = unitComponent.GetUnit(comp.TargetUnitId);
                TransformComponent targetTransform = target?.GetComponent<TransformComponent>();
                if (targetTransform != null)
                {
                    LFloat distance = (targetTransform.Position - transform.Position).magnitude;
                    if (distance <= new LFloat(1))
                    {
                        LSHealthComponent health = target.GetComponent<LSHealthComponent>();
                        LSHealthSystem.Damage(health, comp.Damage);
                        hit = true;
                    }
                }

                if (hit || comp.LifeFrame <= 0)
                {
                    projectile.UnregisterCollision();
                    projectile.Dispose();
                }
            }
        }
    }
}
