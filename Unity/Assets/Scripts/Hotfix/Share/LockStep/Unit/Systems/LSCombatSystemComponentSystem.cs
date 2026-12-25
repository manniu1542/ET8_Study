using System.Collections.Generic;
using Lockstep.Math;

namespace ET
{
    /// <summary>攻击命令：为选中单位指定攻击目标。</summary>
    [LSInputCommand(LSCommandType.Attack)]
    public class AttackInputCommand : ALSInputCommand<LSCombatSystemComponent>
    {
        public override void Run(LSCombatSystemComponent self, OneInput input, long playerId)
        {
            self.SetAttackTarget(input.UnitIds, input.TargetUnitId, playerId);
        }
    }

    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSAttackComponent))]
    [FriendOf(typeof(LSTargetComponent))]
    [FriendOf(typeof(LSMoveComponent))]
    [FriendOf(typeof(LSTransformComponent))]
    [EntitySystemOf(typeof(LSCombatSystemComponent))]
    [LSEntitySystemOf(typeof(LSCombatSystemComponent))]
    public static partial class LSCombatSystemComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSCombatSystemComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSCombatSystemComponent self)
        {
     
            LSUnitComponent unitComponent = self.scrLSUnitCpt;
            if (unitComponent == null)
            {
                return;
            }

            int frame = self.LSWorld().Frame;

            var idList = unitComponent.GetAllTypeUnitFromType(LSUnitType.Soloder);
            foreach (long id in idList)
            {
                LSUnit attacker = unitComponent.GetChild<LSUnit>(id);
                if (attacker == null || attacker.IsDead)
                {
                    continue;
                }

                LSTargetComponent targetComp = attacker.GetComponent<LSTargetComponent>();
                LSAttackComponent attack = attacker.GetComponent<LSAttackComponent>();
                LSTransformComponent attackerTransform = attacker.GetComponent<LSTransformComponent>();
                if (targetComp == null || !targetComp.HasTarget || attack == null || attackerTransform == null)
                {
                    continue;
                }

                LSUnit target = unitComponent.GetUnit(targetComp.TargetUnitId);
                LSHealthComponent targetHealth = target?.GetComponent<LSHealthComponent>();
                LSTransformComponent targetTransform = target?.GetComponent<LSTransformComponent>();
                if (target == null || target.IsDead || targetHealth == null || targetHealth.IsDead || targetTransform == null)
                {
                    targetComp.TargetUnitId = 0;
                    continue;
                }

                LFloat distance = (targetTransform.Position - attackerTransform.Position).magnitude;
                if (distance > attack.AttackRange)
                {
                    // 追击已在 Attack 命令时设置，这里只等待进入射程
                    continue;
                }

                // 移动中进入射程：停止移动，切换到攻击状态
                LSMoveComponent move = attacker.GetComponent<LSMoveComponent>();
                if (move != null && move.HasTarget)
                {
                    StopMove(move, attackerTransform, targetTransform);
                }

                self.TryAttack(attacker, attack, target, targetHealth, targetTransform, frame);
            }
        }

        private static void StopMove(LSMoveComponent move, LSTransformComponent attackerTransform,
        LSTransformComponent targetTransform)
        {
            move.HasTarget = false;
            move.IsMoving = false;
            move.Path?.Clear();

            LVector3 dir = targetTransform.Position - attackerTransform.Position;
            dir.y = LFloat.zero;
            if (dir != LVector3.zero)
            {
                attackerTransform.Rotation = LQuaternion.LookRotation(dir.normalized);
            }
        }

        private static void TryAttack(this LSCombatSystemComponent self, LSUnit attacker, LSAttackComponent attack,
        LSUnit target, LSHealthComponent targetHealth, LSTransformComponent targetTransform, int frame)
        {
            if (frame - attack.LastAttackFrame < attack.AttackIntervalFrame)
            {
                return;
            }

            attack.LastAttackFrame = frame;

            if (attack.ProjectileConfigId > 0)
            {
                self.FireProjectile(attacker, attack, target, targetTransform);
            }
            else
            {
                targetHealth.Damage(attack.Damage);
            }
        }

        /// <summary>把一发子弹加入创建队列，下一帧由 LSUnitCreatorComponent 确定性创建。</summary>
        private static void FireProjectile(this LSCombatSystemComponent self, LSUnit attacker, LSAttackComponent attack, LSUnit target,
        LSTransformComponent targetTransform)
        {
            LSUnitCreatorComponent creator = self.LSWorld().GetComponent<LSUnitCreatorComponent>();
            if (creator == null || !BulletConfigCategory.Instance.Contain(attack.ProjectileConfigId))
            {
                return;
            }

            LSTransformComponent attackerTransform = attacker.GetComponent<LSTransformComponent>();
            creator.AddQueueCreateUnit(new LSUnitCreateInfo()
            {
                ConfigId = attack.ProjectileConfigId,
                TemId = attacker.TeamId,
                ParentUnitId = attacker.Id,
                TargetUnitId = target.Id,
                V3Pos = attackerTransform != null ? attackerTransform.GetCenter() : LVector3.zero,
                V3TargetPos = targetTransform.Position,
            });
        }

        /// <summary>接收 Attack 命令：校验归属后为选中单位设置攻击目标。</summary>
        public static void SetAttackTarget(this LSCombatSystemComponent self, long[] unitIds, long targetUnitId, long playerId)
        {
            if (unitIds == null || unitIds.Length == 0 || targetUnitId <= 0)
            {
                return;
            }

            LSWorld world = self.LSWorld();
            LSUnitComponent unitComponent = world.GetComponent<LSUnitComponent>();
            LSUnit targetUnit = unitComponent?.GetUnit(targetUnitId);
            LSTransformComponent targetTransform = targetUnit?.GetComponent<LSTransformComponent>();
            LSHealthComponent targetHealth = targetUnit?.GetComponent<LSHealthComponent>();
            if (unitComponent == null || targetUnit == null || targetUnit.IsDead || targetHealth == null || targetHealth.IsDead ||
                targetTransform == null)
            {
                return;
            }

            int frame = world.Frame;
            foreach (long id in unitIds)
            {
                LSUnit unit = unitComponent.GetUnit(id);
                if (unit == null || unit.IsDead || unit.TeamId != playerId)
                {
                    continue;
                }

                LSTargetComponent targetComp = unit.GetComponent<LSTargetComponent>();
                LSAttackComponent attack = unit.GetComponent<LSAttackComponent>();
                LSTransformComponent unitTransform = unit.GetComponent<LSTransformComponent>();
                if (targetComp == null || attack == null || unitTransform == null)
                {
                    continue;
                }

                targetComp.TargetUnitId = targetUnitId;

                LFloat distance = (targetTransform.Position - unitTransform.Position).magnitude;
                if (distance > attack.AttackRange)
                {
                    // 超出射程：设置追击，进入射程后由 LSUpdate 停步并攻击
                    LSMoveComponent move = unit.GetComponent<LSMoveComponent>();
                    if (move != null)
                    {
                        move.Path?.Clear();
                        move.PathIndex = 0;
                        move.TargetPosition = targetTransform.Position;
                        move.HasTarget = true;
                    }

                    continue;
                }

                // 无需移动：停止移动并转向目标后直接攻击
                LSMoveComponent attackerMove = unit.GetComponent<LSMoveComponent>();
                if (attackerMove != null)
                {
                    StopMove(attackerMove, unitTransform, targetTransform);
                }

            }
        }
    }
}