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
                    // 超出射程：追击目标，交给 LSMoveSystemComponentSystem 下一帧直移。
                    LSMoveComponent move = attacker.GetComponent<LSMoveComponent>();
                    if (move != null)
                    {
                        move.Path?.Clear();
                        move.PathIndex = 0;
                        move.TargetPosition = targetTransform.Position;
                        move.HasTarget = true;
                    }
                    continue;
                }

                // 进入射程：停止移动。
                LSMoveComponent attackerMove = attacker.GetComponent<LSMoveComponent>();
                if (attackerMove != null)
                {
                    attackerMove.HasTarget = false;
                    attackerMove.IsMoving = false;
                    attackerMove.Path?.Clear();
                }

                if (frame - attack.LastAttackFrame < attack.AttackIntervalFrame)
                {
                    continue;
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
        }

        /// <summary>把一发子弹加入创建队列，下一帧由 LSUnitCreatorComponent 确定性创建。</summary>
        private static void FireProjectile(this LSCombatSystemComponent self, LSUnit attacker, LSAttackComponent attack, LSUnit target, LSTransformComponent targetTransform)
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

            LSUnitComponent unitComponent = self.LSWorld().GetComponent<LSUnitComponent>();
            if (unitComponent == null || unitComponent.GetUnit(targetUnitId) == null)
            {
                return;
            }

            foreach (long id in unitIds)
            {
                LSUnit unit = unitComponent.GetUnit(id);
                if (unit == null || unit.IsDead || unit.TeamId != playerId)
                {
                    continue;
                }

                LSTargetComponent target = unit.GetComponent<LSTargetComponent>();
                if (target != null)
                {
                    target.TargetUnitId = targetUnitId;
                }
            }
        }
    }
}
