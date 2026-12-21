using Lockstep.Math;

namespace ET
{
    [EntitySystemOf(typeof(LSAttackComponent))]
    public static partial class LSAttackComponentSystem
    {
        [LSUnitComponent("Attack")]
        public class LSAttackComponentCreator : ALSUnitComponentCreator<LSAttackComponent>
        {
            public override LSAttackComponent CreateComponent(LSUnit unit, LSUnitCreateInfo info)
            {
                return unit.AddComponent<LSAttackComponent>();
            }

            public override void InitSoldier(LSAttackComponent cpt, LSUnitCreateInfo info, SoldierConfig config)
            {
                cpt.AttackRange = new LFloat(config.AttackRange);
                cpt.AttackIntervalFrame = config.AttackInterval;
                cpt.LastAttackFrame = 0;
                cpt.Damage = config.AttackValue;
                cpt.ProjectileConfigId = config.AttackUnit;
            }
        }

        [EntitySystem]
        private static void Awake(this LSAttackComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSAttackComponent self)
        {
            self.AttackRange = LFloat.zero;
            self.AttackIntervalFrame = 0;
            self.LastAttackFrame = 0;
            self.Damage = 0;
            self.ProjectileConfigId = 0;
        }
    }
}
