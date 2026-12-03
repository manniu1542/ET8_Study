using Lockstep.Math;

namespace ET
{
    /// <summary>
    /// RTS 战场实体工厂：统一创建建筑/士兵/子弹并挂组件。
    /// 配置参数由调用方传入，后续可替换为配置表。
    /// </summary>
    public static class LSRTSUnitFactory
    {
        private static LSUnitComponent UnitComponent(LSWorld world) => world.GetComponent<LSUnitComponent>();

        public static LSBuilding CreateBuilding(LSWorld world, long playerId, int faction, LSBuildingType type,
            LVector3 position, LQuaternion rotation, int maxHp)
        {
            LSUnitComponent container = UnitComponent(world);
            LSBuilding building = container.AddChildWithId<LSBuilding>(world.GetId());
            // building.InitBase(playerId, faction, position, rotation,
            //     isStatic: true, collisionType: 1, radius: LFloat.zero, scale: new LVector3(1, 1, 1));

            LSHealthComponent health = building.AddComponent<LSHealthComponent>();
            health.MaxHp = maxHp;
            health.CurHp = maxHp;

            LSBuildingComponent buildingComp = building.AddComponent<LSBuildingComponent>();
            buildingComp.BuildingType = type;

            switch (type)
            {
                case LSBuildingType.Base:
                    building.AddComponent<LSBaseComponent>();
                    break;
                case LSBuildingType.Spawner:
                {
                    LSProductionComponent production = building.AddComponent<LSProductionComponent>();
                    production.ProduceIntervalFrame = 300;
                    break;
                }
                case LSBuildingType.ResourceGenerator:
                {
                    LSResourceGenComponent gen = building.AddComponent<LSResourceGenComponent>();
                    gen.AmountPerInterval = 10;
                    gen.IntervalFrame = 120;
                    break;
                }
            }

            return building;
        }

        public static LSArmyUnit CreateArmyUnit(LSWorld world, long playerId, int faction, LSArmyUnitType armyType,
            LVector3 position, int maxHp, LFloat moveSpeed, LFloat attackRange, int damage, int price)
        {
            LSUnitComponent container = UnitComponent(world);
            LSArmyUnit unit = container.AddChildWithId<LSArmyUnit>(world.GetId());
            // unit.InitBase(playerId, faction, position, LQuaternion.identity,
            //     isStatic: false, collisionType: 2, radius: new LFloat(1), scale: LVector3.zero);

            LSHealthComponent health = unit.AddComponent<LSHealthComponent>();
            health.MaxHp = maxHp;
            health.CurHp = maxHp;

            LSArmyUnitComponent armyComp = unit.AddComponent<LSArmyUnitComponent>();
            armyComp.ArmyUnitType = armyType;
            armyComp.Price = price;

            LSMoveComponent move = unit.AddComponent<LSMoveComponent>();
            move.MoveSpeed = moveSpeed;

            unit.AddComponent<LSTargetComponent>();

            LSAttackComponent attack = unit.AddComponent<LSAttackComponent>();
            attack.AttackRange = attackRange;
            attack.AttackIntervalFrame = 60;
            attack.Damage = damage;
            attack.ProjectileConfigId = armyType == LSArmyUnitType.Ranged ? 1 : 0;

            return unit;
        }

        public static LSProjectile CreateProjectile(LSWorld world, long playerId, int faction, LVector3 position,
            LVector3 velocity, int damage, long targetUnitId, int lifeFrame)
        {
            LSUnitComponent container = UnitComponent(world);
            LSProjectile projectile = container.AddChildWithId<LSProjectile>(world.GetId());
            // projectile.InitBase(playerId, faction, position, LQuaternion.identity,
            //     isStatic: false, collisionType: 2, radius: new LFloat(1), scale: LVector3.zero);

            LSProjectileComponent comp = projectile.AddComponent<LSProjectileComponent>();
            comp.Velocity = velocity;
            comp.Damage = damage;
            comp.OwnerUnitId = playerId;
            comp.TargetUnitId = targetUnitId;
            comp.LifeFrame = lifeFrame;

            return projectile;
        }
    }
}
