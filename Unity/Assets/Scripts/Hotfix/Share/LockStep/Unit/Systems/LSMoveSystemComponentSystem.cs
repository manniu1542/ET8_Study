using System.Collections.Generic;
using Lockstep.Math;

namespace ET
{
    /// <summary>移动命令：为选中单位规划到目标点的寻路路径。</summary>
    [LSInputCommand(LSCommandType.Move)]
    public class MoveInputCommand : ALSInputCommand<LSMoveSystemComponent>
    {
        public override void Run(LSMoveSystemComponent self, OneInput input, long playerId)
        {
            self.MoveUnits(input.UnitIds, input.V3TargetPos, playerId);
        }
    }

    /// <summary>停止命令：清除选中单位的移动与攻击目标。</summary>
    [LSInputCommand(LSCommandType.Stop)]
    public class StopInputCommand : ALSInputCommand<LSMoveSystemComponent>
    {
        public override void Run(LSMoveSystemComponent self, OneInput input, long playerId)
        {
            self.StopUnits(input.UnitIds, playerId);
        }
    }

    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSMoveComponent))]
    [FriendOf(typeof(LSTargetComponent))]
    [FriendOf(typeof(LSMapComponent))]
    [EntitySystemOf(typeof(LSMoveSystemComponent))]
    [LSEntitySystemOf(typeof(LSMoveSystemComponent))]
    public static partial class LSMoveSystemComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSMoveSystemComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSMoveSystemComponent self)
        {
            LSUnitComponent unitComponent = self.scrLSUnitCpt;
            if (unitComponent == null)
            {
                return;
            }

            var soldierIds = unitComponent.GetAllTypeUnitFromType(LSUnitType.Soloder);
            if (soldierIds == null)
            {
                return;
            }
            foreach (long id in soldierIds)
            {
                LSUnit unit = unitComponent.GetChild<LSUnit>(id);
                if (unit == null || unit.IsDead)
                {
                    continue;
                }

                LSMoveComponent move = unit.GetComponent<LSMoveComponent>();
                LSTransformComponent transform = unit.GetComponent<LSTransformComponent>();
                if (move == null || transform == null || !move.HasTarget)
                {
                    continue;
                }

                LVector3 goal;
                bool usePath = move.Path != null && move.Path.Count > 0 && move.PathIndex < move.Path.Count;
                if (usePath)
                {
                    goal = move.Path[move.PathIndex];
                }
                else if (move.TargetPosition != LVector3.zero)
                {
                    goal = move.TargetPosition;
                }
                else
                {
                    move.IsMoving = false;
                    continue;
                }

                if (!move.IsMoving)
                {
                    FaceTo(transform, goal);
                }

                LVector3 delta = goal - transform.Position;
                delta.y = LFloat.zero;
                LFloat distance = delta.magnitude;
                LFloat step = move.MoveSpeed;
                if (step <= LFloat.zero)
                {
                    move.IsMoving = false;
                    continue;
                }

                if (distance <= step)
                {
                    transform.Position = new LVector3(goal.x, transform.Position.y, goal.z);
                    if (usePath)
                    {
                        ++move.PathIndex;
                        if (move.PathIndex >= move.Path.Count)
                        {
                            move.Path.Clear();
                            move.HasTarget = false;
                            move.IsMoving = false;
                        }
                        else
                        {
                            FaceTo(transform, move.Path[move.PathIndex]);
                        }
                    }
                    else
                    {
                        move.HasTarget = false;
                        move.IsMoving = false;
                    }
                }
                else
                {
                    transform.Position += delta.normalized * step;
                    move.IsMoving = true;
                }
            }
        }

        private static void FaceTo(LSTransformComponent transform, LVector3 target)
        {
            LVector3 dir = target - transform.Position;
            dir.y = LFloat.zero;
            if (dir != LVector3.zero)
            {
                transform.Rotation = LQuaternion.LookRotation(dir.normalized);
            }
        }

    

        /// <summary>接收 Move 命令：逐单位寻路，失败者保持原状。</summary>
        public static void MoveUnits(this LSMoveSystemComponent self, long[] unitIds, LVector3 targetPos, long playerId)
        {
            if (unitIds == null || unitIds.Length == 0)
            {
                return;
            }

            LSWorld world = self.LSWorld();
            LSUnitComponent unitComponent = world.GetComponent<LSUnitComponent>();
            LSMapComponent map = world.GetComponent<LSMapComponent>();
            if (unitComponent == null || map == null)
            {
                return;
            }

            foreach (long id in unitIds)
            {
                LSUnit unit = self.scrLSUnitCpt.GetUnitNotDeath(id);
              
                if (unit == null|| unit.TeamId != playerId)
                {
                    continue;
                }

                LSMoveComponent move = unit.GetComponent<LSMoveComponent>();
                LSTransformComponent transform = unit.GetComponent<LSTransformComponent>();
                if (move == null || transform == null)
                {
                    continue;
                }

                var waypoints = new List<LVector3>();
                if (!map.FindPath(transform.Position, targetPos, waypoints) || waypoints.Count == 0)
                {
                    continue;
                }

                move.Path = waypoints;
                move.PathIndex = 0;
                move.TargetPosition = targetPos;
                move.HasTarget = true;
                move.IsMoving = false;

                LSTargetComponent target = unit.GetComponent<LSTargetComponent>();
                if (target != null)
                {
                    target.TargetUnitId = 0;
                }
            }
        }

        /// <summary>接收 Stop 命令：清除移动状态与攻击目标。</summary>
        public static void StopUnits(this LSMoveSystemComponent self, long[] unitIds, long playerId)
        {
            if (unitIds == null || unitIds.Length == 0)
            {
                return;
            }

            LSUnitComponent unitComponent = self.LSWorld().GetComponent<LSUnitComponent>();
            if (unitComponent == null)
            {
                return;
            }

            foreach (long id in unitIds)
            {
                LSUnit unit = self.scrLSUnitCpt.GetUnitNotDeath(id);
                if (unit == null  || unit.TeamId != playerId)
                {
                    continue;
                }

                LSMoveComponent move = unit.GetComponent<LSMoveComponent>();
                if (move != null)
                {
                    move.HasTarget = false;
                    move.IsMoving = false;
                    move.Path?.Clear();
                    move.PathIndex = 0;
                    move.TargetPosition = LVector3.zero;
                }

                LSTargetComponent target = unit.GetComponent<LSTargetComponent>();
                if (target != null)
                {
                    target.TargetUnitId = 0;
                }
            }
        }
    }
}
