using System;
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

            foreach (Type type in CodeTypes.Instance.GetTypes(typeof(LSUnitComponentAttribute)))
            {
                ILSUnitComponentCreator creator = Activator.CreateInstance(type) as ILSUnitComponentCreator;
                if (creator == null)
                {
                    continue;
                }

                foreach (object attribute in type.GetCustomAttributes(typeof(LSUnitComponentAttribute), false))
                {
                    LSUnitComponentAttribute attr = (LSUnitComponentAttribute)attribute;
                    if (self.dicCreators.ContainsKey(attr.Name))
                    {
                        Log.Error($"LSUnit 组件创建器重复注册: {attr.Name}");
                        continue;
                    }

                    self.dicCreators.Add(attr.Name, creator);
                }
            }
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
                V3Pos = input.V2Position,
            });
        }

        public static void CreateUnit(this LSUnitCreatorComponent self, LSUnitCreateInfo unitCreateInfo, bool isFree = false)
        {
            //TODO: 1.判断该位置有建筑了，就不再创建建筑，  2.目标已经死亡，子弹不在发射。玩家是否存活
            LSUnitType type = (LSUnitType)UnitConfigCategory.Instance.Get(unitCreateInfo.ConfigId).Type;

            //判断1
            LSWorld world = self.LSWorld();
            LSMapComponent lsMapComponent = world.GetComponent<LSMapComponent>();
            if (type == LSUnitType.Build && !lsMapComponent.IsCreateBuild(unitCreateInfo.V3Pos, unitCreateInfo.ConfigId))
            {
                Log.Debug("格子有物体，不能创建物体！");
                return;
            }

            LSPlayerComponent lsPlayerComponent = world.GetComponent<LSPlayerComponent>();
            var lsPlayer = lsPlayerComponent.GetChild<LSPlayer>(unitCreateInfo.PlayerId);
            if (lsPlayer.IsAlive)
            {
                Log.Debug("角色已阵亡，单位全部取消创建");
                return;
            }

            LSUnitComponent lsUnitComponent = world.GetComponent<LSUnitComponent>();
            if (type == LSUnitType.Bullet && lsUnitComponent.GetChild<LSUnit>(unitCreateInfo.ParentUnitId) == null)
            {
                Log.Debug("子弹不需要创建了，发射点没有了。");
                return;
            }

            //需要扣费。
            if (!isFree)
            {
                int cost = GetCreateCost(unitCreateInfo.ConfigId, type);
                if (cost > 0)
                {
                    if (lsPlayer.ResourcesCount < cost)
                    {
                        Log.Debug($"资源不足，不能创建单位: ConfigId={unitCreateInfo.ConfigId}, Cost={cost}");
                        return;
                    }

                    lsPlayer.ResourcesCount -= cost;
                }
                
                
            }
            
            
            

            LSUnit unit = lsUnitComponent.AddChild<LSUnit, long, int>(unitCreateInfo.PlayerId, unitCreateInfo.ConfigId, true);
            UnitConfig unitConfig = UnitConfigCategory.Instance.Get(unitCreateInfo.ConfigId);
            foreach (var scr in unitConfig.arrScr)
            {
                self.dicCreators[scr].Create(unit, unitCreateInfo);
            }

            if (type == LSUnitType.Build)
            {
                lsMapComponent.AddBuildObstacle(unitCreateInfo.V3Pos, unitCreateInfo.ConfigId);
            }

            //格子需要添加碰撞体，对应玩家需要添加对应单位，
            EventSystem.Instance.Publish(self.LSWorld(), new UnitEvent_Create()
            {
                playerId = unitCreateInfo.PlayerId,
                unitId = unit.Id,
                type = type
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