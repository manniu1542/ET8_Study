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

                if (playerCpt.GetChild<LSPlayer>(info.PlayerId).IsAlive)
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
            // if(input.CommandType == LSCommandType.ProduceUnit)
            // LSUnitComponent lsUnitComponent = self.LSWorld().GetComponent<LSUnitComponent>();
            // var targetUid = lsUnitComponent.GetChild<LSUnit>(input.TargetUnitId);
            // var pos = targetUid.GetComponent<LSTransformComponent>().Position;
            self.AddQueueCreateUnit(new LSUnitCreateInfo()
            {
                PlayerId = playerId,
                ConfigId = input.ConfigID,

                ParentUnitId = input.ParentUnitId,
                V3Pos = input.V3Position,
            });
        }

        public static void CreateUnit(this LSUnitCreatorComponent self, LSUnitCreateInfo unitCreateInfo, bool isFree = false)
        {
            LSLog.Error(self.LSWorld(), "推送了创建UnitEvent_Create");
            //TODO: 1.判断该位置有建筑了，就不再创建建筑，  2.目标已经死亡，子弹不在发射。玩家是否存活

            LSUnitType type = (LSUnitType)UnitConfigCategory.Instance.Get(unitCreateInfo.ConfigId).Type;

            //判断创建的条件：

            LSWorld world = self.LSWorld();

            LSUnitComponent lsUnitComponent = world.GetComponent<LSUnitComponent>();
            LSMapComponent lsMapComponent = world.GetComponent<LSMapComponent>();
            LSPlayerComponent lsPlayerComponent = world.GetComponent<LSPlayerComponent>();

            var lsPlayer = lsPlayerComponent.GetChild<LSPlayer>(unitCreateInfo.PlayerId);
            if (lsPlayer.IsAlive)
            {
                Log.Debug("角色已阵亡，单位全部取消创建");
                return;
            }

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

                if (lsUnitComponent.GetChild<LSUnit>(unitCreateInfo.ParentUnitId) == null)
                {
                    Log.Debug("子弹不需要创建了，发射点没有了。");
                    return;
                }
                //需要扣费。
                if (!isFree)
                {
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

    

            //实际创建
            LSUnit unit = lsUnitComponent.AddChild<LSUnit, long, int>(unitCreateInfo.PlayerId, unitCreateInfo.ConfigId, true);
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
                playerId = unitCreateInfo.PlayerId,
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