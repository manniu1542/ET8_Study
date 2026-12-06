using System;
using System.Collections.Generic;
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
            self.dicTypeCommand = new Dictionary<LSCommandType, ILSInputCommand>();

            // 反射收集所有带 LSInputCommand 特性的执行器
            foreach (Type type in CodeTypes.Instance.GetTypes(typeof(LSInputCommandAttribute)))
            {
                if (type.ContainsGenericParameters)
                {
                    Log.Error($"LSInputCommand {type.Name} 不能是未封闭的泛型类型");
                    continue;
                }

                ILSInputCommand command = Activator.CreateInstance(type) as ILSInputCommand;
                if (command == null)
                {
                    Log.Error($"LSInputCommand {type.Name} 需要继承 ILSInputCommand");
                    continue;
                }

                object[] attrs = type.GetCustomAttributes(typeof(LSInputCommandAttribute), false);
                if (attrs.Length == 0)
                {
                    continue;
                }

                foreach (object attr in attrs)
                {
                    LSInputCommandAttribute commandAttribute = attr as LSInputCommandAttribute;
                    self.dicTypeCommand[commandAttribute.Type] = command;
                }
            }
        }
        [EntitySystem]
        private static void Destroy(this LSInputComponent self)
        {


            self.dicTypeCommand.Clear();
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSInputComponent self)
        {
            LSPlayer player = self.GetParent<LSPlayer>();
            
            self.ProcessRTSCommands(player);
        }

        /// <summary>
        /// 处理 OneInput 中的 RTS 命令（CreateUnit / Move / Attack / Produce / Stop）。
        /// </summary>
        private static void ProcessRTSCommands(this LSInputComponent self, LSPlayer player)
        {
            LSInput input = self.LSInput;
            if (input.listInput == null || input.listInput.Length == 0)
            {
                return;
            }

            var lsworld = self.LSWorld();
            foreach (OneInput one in input.listInput)
            {
                var command =  self.dicTypeCommand[one.CommandType];
                command.Handle(lsworld,one,player.Id);
                // switch (one.CommandType)
                // {
                //     case LSCommandType.Move:
                //     {
                //         LVector3 worldPos = map != null
                //             ? map.CellToWorld(new LVector2Int(one.V2Position.x.ToInt(), one.V2Position.y.ToInt()))
                //             : new LVector3(one.V2Position.x, LFloat.zero, one.V2Position.y);
                //         for (int i = 0; i < (one.UnitIds?.Length ?? 0); ++i)
                //         {
                //             LSUnit unit = unitComponent.GetChild<LSUnit>(one.UnitIds[i]);
                //             if (unit == null || unit.PlayerId != player.Id)
                //             {
                //                 continue;
                //             }
                //             LSMoveComponent move = unit.GetComponent<LSMoveComponent>();
                //             if (move == null)
                //             {
                //                 continue;
                //             }
                //             move.TargetPosition = worldPos;
                //             move.HasTarget = true;
                //             LSTargetComponent target = unit.GetComponent<LSTargetComponent>();
                //             if (target != null)
                //             {
                //                 target.TargetUnitId = 0;
                //             }
                //         }
                //         break;
                //     }
                //     case LSCommandType.Attack:
                //     {
                //         for (int i = 0; i < (one.UnitIds?.Length ?? 0); ++i)
                //         {
                //             LSUnit unit = unitComponent.GetChild<LSUnit>(one.UnitIds[i]);
                //             if (unit == null || unit.PlayerId != player.Id)
                //             {
                //                 continue;
                //             }
                //             LSTargetComponent target = unit.GetComponent<LSTargetComponent>();
                //             if (target != null)
                //             {
                //                 target.TargetUnitId = one.TargetEntityId;
                //             }
                //         }
                //         break;
                //     }
                //     case LSCommandType.Stop:
                //     {
                //         for (int i = 0; i < (one.UnitIds?.Length ?? 0); ++i)
                //         {
                //             LSUnit unit = unitComponent.GetChild<LSUnit>(one.UnitIds[i]);
                //             if (unit == null || unit.PlayerId != player.Id)
                //             {
                //                 continue;
                //             }
                //             LSMoveComponent move = unit.GetComponent<LSMoveComponent>();
                //             if (move != null)
                //             {
                //                 move.HasTarget = false;
                //                 move.IsMoving = false;
                //             }
                //             LSTargetComponent target = unit.GetComponent<LSTargetComponent>();
                //             if (target != null)
                //             {
                //                 target.TargetUnitId = 0;
                //             }
                //         }
                //         break;
                //     }
                //     case LSCommandType.CreateUnit:
                //     {
                //         LVector3 worldPos = map != null
                //             ? map.CellToWorld(new LVector2Int(one.V2Position.x.ToInt(), one.V2Position.y.ToInt()))
                //             : new LVector3(one.V2Position.x, LFloat.zero, one.V2Position.y);
                //         int configId = one.TaskID;
                //        
                //         break;
                //     }
                //     case LSCommandType.ProduceUnit:
                //     {
                //         LSUnit spawner = unitComponent.GetChild<LSUnit>(one.TargetEntityId);
                //         if (spawner == null || spawner.PlayerId != player.Id)
                //         {
                //             break;
                //         }
                //         LSProductionComponent production = spawner.GetComponent<LSProductionComponent>();
                //         if (production != null && production.QueueCount < 5)
                //         {
                //             ++production.QueueCount;
                //             production.ProduceConfigId = one.TaskID;
                //         }
                //         break;
                //     }
                // }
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