namespace ET
{
    /// <summary>
    /// 处理攻击的碰撞事件，表示这个物体已经
    /// </summary>
    [Event(SceneType.LockStepClient | SceneType.LockStepServer)]
    [FriendOfAttribute(typeof(ET.LSMapComponent))]
    public class AttackUnitEvent_Collision : AEvent<LSWorld, UnitEvent_Collision>
    {
        public bool CheckLSUnitAttackTarget(LSUnit unitA, LSUnit unitB, out LSUnit unitAttack, out LSUnit unitTarget)
        {
            unitAttack = null;
            unitTarget = null;
            if (unitA.Type == LSUnitType.Bullet)
            {
                if (unitB.Type == LSUnitType.Build || unitB.Type == LSUnitType.Soloder)
                {
                    unitAttack = unitA;
                    unitTarget = unitB;
                    return true;
                }
            }

            if (unitB.Type == LSUnitType.Bullet)
            {
                if (unitA.Type == LSUnitType.Build || unitA.Type == LSUnitType.Soloder)
                {
                    unitTarget = unitA;
                    unitAttack = unitB;
                    return true;
                }
            }

            return false;
        }

        protected override async ETTask Run(LSWorld root, UnitEvent_Collision args)
        {
            if (args.type != LSCollisionType.Enter) return;
            LSUnitComponent lsUnitComponent = root.GetComponent<LSUnitComponent>();

            LSUnit lsunitA = lsUnitComponent.GetUnitNotDeath(args.unitAId);
            LSUnit lsunitB = lsUnitComponent.GetUnitNotDeath(args.unitBId);
            if (lsunitA == null || lsunitB == null) return;

            if (!this.CheckLSUnitAttackTarget(lsunitA, lsunitB, out LSUnit unitAttack, out LSUnit unitTarget)) return;

            
      
            //射击攻击造成的伤害处理
            LSProjectileComponent project = unitAttack.GetComponent<LSProjectileComponent>();
            if (project != null)
            {
                LSHealthComponent health = unitTarget.GetComponent<LSHealthComponent>();
                if (health != null && !health.IsDead && project.Damage > 0)
                {
               
                    health.Damage(project.Damage);
                }
                //攻击使命结束需要被销毁
                unitAttack.GetComponent<LSCollisionComponent>()?.SetEnable(false);
                unitAttack.IsDead = true;
                EventSystem.Instance.Publish(root, new UnitEvent_AddDestroy()
                {
                    unitId = unitAttack.Id
                });

            }
      
     
        
            await ETTask.CompletedTask;
        }
    }
}