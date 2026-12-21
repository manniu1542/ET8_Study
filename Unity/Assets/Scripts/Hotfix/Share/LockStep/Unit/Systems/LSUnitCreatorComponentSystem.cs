using System.Collections.Generic;

namespace ET
{
    [LSInputCommand(LSCommandType.CreateUnit)]
    public class CreateUnitInputCommand : ALSInputCommand<LSUnitCreatorComponent>
    {
        public override void Run(LSUnitCreatorComponent self, OneInput input, long playerID)
        {
            self.AddQueueCreateUnit(ref input, playerID);
        }
    }

    [FriendOf(typeof(LSUnitCreatorComponent))]
    [FriendOf(typeof(LSUnitComponent))]
    [EntitySystemOf(typeof(LSUnitCreatorComponent))]
    [LSEntitySystemOf(typeof(LSUnitCreatorComponent))]
    public static partial class LSUnitCreatorComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSUnitCreatorComponent self)
        {
            self.QueueCreateInfos = new Queue<LSUnitCreateInfo>();
        }

        [EntitySystem]
        private static void Destroy(this LSUnitCreatorComponent self)
        {
            self.QueueCreateInfos.Clear();
            self.QueueCreateInfos = null;
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSUnitCreatorComponent self)
        {
            if (self.QueueCreateInfos == null || self.QueueCreateInfos.Count == 0)
            {
                return;
            }

            LSWorld world = self.LSWorld();
            LSPlayerComponent playerCpt = world.GetComponent<LSPlayerComponent>();
            while (self.QueueCreateInfos.Count > 0)
            {
                var info = self.QueueCreateInfos.Dequeue();

                if (info.TemId != (int)LSPlayerType.None && !playerCpt.GetChild<LSPlayer>(info.TemId).IsAlive)
                    continue;

                self.CreateUnit(info);
            }
        }

        public static void AddQueueCreateUnit(this LSUnitCreatorComponent self, LSUnitCreateInfo unitCreateInfo)
        {
            self.QueueCreateInfos.Enqueue(unitCreateInfo);
        }

        public static void AddQueueCreateUnit(this LSUnitCreatorComponent self, ref OneInput input, long playerId)
        {
           self.AddQueueCreateUnit(new LSUnitCreateInfo()
            {
                TemId = playerId,
                ConfigId = input.ConfigID,

                ParentUnitId = input.ParentUnitId,
                V3Pos = input.V3Position,
                V3TargetPos = input.V3TargetPos,
            });
        }

        public static void CreateUnit(this LSUnitCreatorComponent self, LSUnitCreateInfo unitCreateInfo)
        {
            LSLog.Error(self.LSWorld(), "推送了创建UnitEvent_Create");
         
            LSUnitType type = (LSUnitType)UnitConfigCategory.Instance.Get(unitCreateInfo.ConfigId).Type;

            //判断创建的条件：

            LSWorld world = self.LSWorld();

            LSUnitComponent lsUnitComponent = world.GetComponent<LSUnitComponent>();
            LSMapComponent lsMapComponent = world.GetComponent<LSMapComponent>();
            LSPlayerComponent lsPlayerComponent = world.GetComponent<LSPlayerComponent>();

            if (type == LSUnitType.Build)
            {
                if (!lsMapComponent.IsCreateBuild(unitCreateInfo.V3Pos, unitCreateInfo.ConfigId))
                {
                    LSLog.Debug(world, $"格子有物体，不能创建物体！{unitCreateInfo}");
                    EventSystem.Instance.Publish(world.Parent.Room(), new LSWarnTip()
                    {
                        Text = "该位置不能建造！"
                    });
                    return;
                }

                //需要扣费。
                if (!unitCreateInfo.IsFree)
                {
                    var lsPlayer = lsPlayerComponent.GetChild<LSPlayer>(unitCreateInfo.TemId);

                    int cost = GetCreateCost(unitCreateInfo.ConfigId, type);
                    if (!lsPlayer.CostRes(cost))
                    {
                        Log.Debug($"资源不足，不能创建单位: ConfigId={unitCreateInfo.ConfigId}, Cost={cost}");
                        EventSystem.Instance.Publish(world.Parent.Room(), new LSWarnTip()
                        {
                            Text = "资源不足！"
                        });
                        return;
                    }
                }
            }
            else if (type == LSUnitType.Soloder )
            {
               
                if ( lsUnitComponent.GetUnitNotDeath(unitCreateInfo.ParentUnitId) == null)
                {
                    Log.Debug("士兵不需要创建了，父级单位没有！");
                    return;
                }
            }
            else if (type == LSUnitType.Bullet)
            {
                if ( lsUnitComponent.GetUnitNotDeath(unitCreateInfo.ParentUnitId) == null)
                {
                    Log.Debug("子弹不需要创建了，发射点没有了。");
                    return;
                }
            }

            //实际创建
            LSUnit unit = lsUnitComponent.AddUnit(unitCreateInfo.TemId, unitCreateInfo.ConfigId, type);
            UnitConfig unitConfig = UnitConfigCategory.Instance.Get(unitCreateInfo.ConfigId);
            foreach (var scr in unitConfig.arrScr)
            {
                if (LSUnitComponentCreatorRegistry.TryGet(scr, out ILSUnitComponentCreator creator))
                {
                    creator.Create(unit, unitCreateInfo);
                }
                else
                {
                    Log.Error("缺少组件：" + scr);
                }
            }


            EventSystem.Instance.Publish(self.LSWorld(), new UnitEvent_Create()
            {
                TeamId = unitCreateInfo.TemId,
                unitId = unit.Id,
                type = type,
                ConfigId = unitCreateInfo.ConfigId,
                V3Pos = unitCreateInfo.V3Pos
            });
        }

        private static int GetCreateCost(int configId, LSUnitType type)
        {
            switch (type)
            {
                case LSUnitType.Build:
                    return BuildConfigCategory.Instance.Contain(configId)
                            ? BuildConfigCategory.Instance.Get(configId).CreateValue
                            : 0;
                case LSUnitType.Soloder:
                    return SoldierConfigCategory.Instance.Contain(configId)
                            ? SoldierConfigCategory.Instance.Get(configId).CreateValue
                            : 0;
                default:
                    return 0;
            }
        }
    }
}