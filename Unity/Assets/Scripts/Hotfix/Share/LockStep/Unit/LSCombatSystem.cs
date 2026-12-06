using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSAttackComponent))]
    [EntitySystemOf(typeof(LSCombatSystemComponent))]
    [LSEntitySystemOf(typeof(LSCombatSystemComponent))]
    public static partial class LSCombatSystem
    {
        [EntitySystem]
        private static void Awake(this LSCombatSystemComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSCombatSystemComponent self)
        {
            LSWorld world = self.LSWorld();
            LSUnitComponent unitComponent = world.GetComponent<LSUnitComponent>();
            if (unitComponent == null)
            {
                return;
            }

            int frame = world.Frame;
            using var idList = ListComponent<long>.Create();
            idList.AddRange(unitComponent.Children.Keys);
            foreach (long id in idList)
            {
                LSUnit attacker = unitComponent.GetChild<LSUnit>(id);
                if (attacker == null)
                {
                    continue;
                }
                LSTargetComponent targetComp = attacker.GetComponent<LSTargetComponent>();
                LSAttackComponent attack = attacker.GetComponent<LSAttackComponent>();
                LSTransformComponent attackerLsTransform = attacker.GetComponent<LSTransformComponent>();
                if (targetComp == null || !targetComp.HasTarget || attack == null || attackerLsTransform == null)
                {
                    continue;
                }

                LSUnit target = unitComponent.GetUnit(targetComp.TargetUnitId);
                LSHealthComponent targetHealth = target?.GetComponent<LSHealthComponent>();
                LSTransformComponent targetLsTransform = target?.GetComponent<LSTransformComponent>();
                if (targetHealth == null || targetHealth.IsDead || targetLsTransform == null)
                {
                    targetComp.TargetUnitId = 0;
                    continue;
                }

                LFloat distance = (targetLsTransform.Position - attackerLsTransform.Position).magnitude;
                if (distance > attack.AttackRange)
                {
                    continue;
                }
                if (frame - attack.LastAttackFrame < attack.AttackIntervalFrame)
                {
                    continue;
                }

                attack.LastAttackFrame = frame;
                if (attack.ProjectileConfigId > 0)
                {
                    LVector3 dir = (targetLsTransform.Position - attackerLsTransform.Position).normalized;
                    // LSUnitCreator.AddProjectile(world, attacker.PlayerId, attacker.Faction, attack.ProjectileConfigId,
                    //     attackerTransform.Position, dir * new LFloat(20), attack.Damage, target.Id, 300);
                }
                else
                {
                    // LSHealthSystem.Damage(targetHealth, attack.Damage);
                }
            }
        }
    }
}
