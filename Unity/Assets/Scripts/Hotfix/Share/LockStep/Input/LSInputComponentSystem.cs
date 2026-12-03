using System;
using ET.Client;
using Lockstep.Math;

namespace ET
{
    [EntitySystemOf(typeof(LSInputComponent))]
    [LSEntitySystemOf(typeof(LSInputComponent))]
    public static partial class LSInputComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSInputComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSInputComponent self)
        {
            LSPlayer player = self.GetParent<LSPlayer>();

            
            self.ProcessRTSCommands(player);
        }

        /// <summary>
        /// 处理 OneInput 中的 RTS 命令（Move / Attack / Produce / Stop）。
        /// </summary>
        private static void ProcessRTSCommands(this LSInputComponent self, LSPlayer player)
        {
            LSInput input = self.LSInput;
            if (input.listInput == null || input.listInput.Length == 0)
            {
                return;
            }

            LSWorld world = player.LSWorld();
            LSUnitComponent unitComponent = world.GetComponent<LSUnitComponent>();
            LSMapComponent map = world.GetComponent<LSMapComponent>();
            if (unitComponent == null)
            {
                return;
            }

            foreach (OneInput one in input.listInput)
            {
                switch (one.CommandType)
                {
                    case LSCommandType.Move:
                    {
                        LVector3 worldPos = map != null
                            ? map.CellToWorld(new LVector2Int(one.MoveGridXZ.x.ToInt(), one.MoveGridXZ.y.ToInt()))
                            : new LVector3(one.MoveGridXZ.x, LFloat.zero, one.MoveGridXZ.y);
                        for (int i = 0; i < (one.UnitIds?.Length ?? 0); ++i)
                        {
                            LSUnit unit = unitComponent.GetChild<LSUnit>(one.UnitIds[i]);
                            if (unit == null || unit.PlayerId != player.Id)
                            {
                                continue;
                            }
                            LSMoveComponent move = unit.GetComponent<LSMoveComponent>();
                            if (move == null)
                            {
                                continue;
                            }
                            move.TargetPosition = worldPos;
                            move.HasTarget = true;
                            LSTargetComponent target = unit.GetComponent<LSTargetComponent>();
                            if (target != null)
                            {
                                target.TargetUnitId = 0;
                            }
                        }
                        break;
                    }
                    case LSCommandType.Attack:
                    {
                        for (int i = 0; i < (one.UnitIds?.Length ?? 0); ++i)
                        {
                            LSUnit unit = unitComponent.GetChild<LSUnit>(one.UnitIds[i]);
                            if (unit == null || unit.PlayerId != player.Id)
                            {
                                continue;
                            }
                            LSTargetComponent target = unit.GetComponent<LSTargetComponent>();
                            if (target != null)
                            {
                                target.TargetUnitId = one.TargetEntityId;
                            }
                        }
                        break;
                    }
                    case LSCommandType.Stop:
                    {
                        for (int i = 0; i < (one.UnitIds?.Length ?? 0); ++i)
                        {
                            LSUnit unit = unitComponent.GetChild<LSUnit>(one.UnitIds[i]);
                            if (unit == null || unit.PlayerId != player.Id)
                            {
                                continue;
                            }
                            LSMoveComponent move = unit.GetComponent<LSMoveComponent>();
                            if (move != null)
                            {
                                move.HasTarget = false;
                                move.IsMoving = false;
                            }
                            LSTargetComponent target = unit.GetComponent<LSTargetComponent>();
                            if (target != null)
                            {
                                target.TargetUnitId = 0;
                            }
                        }
                        break;
                    }
                    case LSCommandType.ProduceUnit:
                    {
                        LSUnit spawner = unitComponent.GetChild<LSUnit>(one.TargetEntityId);
                        if (spawner == null || spawner.PlayerId != player.Id)
                        {
                            break;
                        }
                        LSProductionComponent production = spawner.GetComponent<LSProductionComponent>();
                        if (production != null && production.QueueCount < 5)
                        {
                            ++production.QueueCount;
                            production.ProduceConfigId = one.TaskID;
                        }
                        break;
                    }
                }
            }
        }

       

        /// <summary>
        /// 输入驱动 unit的状态（目前处于什么状态下）
        /// </summary>
        /// <param name="self"></param>
        /// <param name="player"></param>
        public static void InputDriveState(this LSInputComponent self, LSPlayer player)
        {
            // LSInputButton inputBtn = (LSInputButton)self.LSInput.Button;
            //
            // if (inputBtn.HasButton(LSInputButton.Jump))
            // {
            //     Log.Info("Jump");
            // }
        }
    }
}