using Lockstep.Math;

namespace ET
{
    /// <summary>生产命令：校验建筑归属后扣费，并向生产队列追加一个单位。</summary>
    [LSInputCommand(LSCommandType.ProduceUnit)]
    public class SpawnerUnitInputCommand : ALSInputCommand<LSSpawnerUnitSystemComponent>
    {
        public override void Run(LSSpawnerUnitSystemComponent self, OneInput input, long playerId)
        {
            self.AddProduction(input, playerId);
        }
    }

    /// <summary>取消生产命令：从生产队列移除一个单位并返还费用。</summary>
    [LSInputCommand(LSCommandType.CancelProduction)]
    public class CancelSpawnerUnitInputCommand : ALSInputCommand<LSSpawnerUnitSystemComponent>
    {
        public override void Run(LSSpawnerUnitSystemComponent self, OneInput input, long playerId)
        {
            self.CancelProduction(input, playerId);
        }
    }

    [FriendOf(typeof(LSSpawnerUnitSystemComponent))]
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSSpawnerUnitComponent))]
    [FriendOf(typeof(LSTransformComponent))]
    [EntitySystemOf(typeof(LSSpawnerUnitSystemComponent))]
    [LSEntitySystemOf(typeof(LSSpawnerUnitSystemComponent))]
    public static partial class LSSpawnerUnitSystemComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSSpawnerUnitSystemComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSSpawnerUnitSystemComponent self)
        {
            if (self.scrLSUnitCpt == null)
            {
                return;
            }

            // 快照 id 集合，避免生产回调修改 Children 时破坏遍历。
            var buildIds = self.scrLSUnitCpt.GetAllTypeUnitFromType(LSUnitType.Build);
            if (buildIds == null)
            {
                return;
            }

            foreach (long id in buildIds)
            {
                LSUnit building = self.scrLSUnitCpt.GetUnitNotDeath(id);
                if (building == null)
                {
                    continue;
                }

                LSSpawnerUnitComponent spawnerUnit = building.GetComponent<LSSpawnerUnitComponent>();
                if (spawnerUnit == null || !spawnerUnit.TryTick())
                {
                    continue;
                }

                self.SpawnProducedUnit(building, spawnerUnit);
            }
        }

        /// <summary>下单生产：从 ParentUnitId 定位己方生产建筑，按建筑 CreateValue 扣费后入队。</summary>
        public static void AddProduction(this LSSpawnerUnitSystemComponent self, OneInput input, long playerId)
        {
            LSUnit building = self.GetProducibleBuilding(input.ParentUnitId, playerId, out BuildConfig config, out LSSpawnerUnitComponent production);
            if (building == null)
            {
                return;
            }

            LSPlayer player = self.LSWorld().GetComponent<LSPlayerComponent>()?.GetChild<LSPlayer>(playerId);
            if (player == null)
            {
                return;
            }

            if (!player.CostRes(config.CreateValue))
            {
                EventSystem.Instance.Publish(self.LSWorld(), new LSWarnTip()
                {
                    Text = "资源不足！"
                });
                LSLog.Debug(self.LSWorld(), $"生产资源不足: PlayerId={playerId}, Cost={config.CreateValue}");
                return;
            }

            production.Enqueue(1);
        }

        /// <summary>取消生产：队列非空时出队一个，并原额返还建筑 CreateValue。</summary>
        public static void CancelProduction(this LSSpawnerUnitSystemComponent self, OneInput input, long playerId)
        {
            LSUnit building = self.GetProducibleBuilding(input.ParentUnitId, playerId, out BuildConfig config, out LSSpawnerUnitComponent production);
            if (building == null || production.QueueCount <= 0)
            {
                return;
            }

            LSPlayer player = self.LSWorld().GetComponent<LSPlayerComponent>()?.GetChild<LSPlayer>(playerId);
            if (player == null)
            {
                return;
            }

            --production.QueueCount;
            player.AddRes(config.CreateValue);
            if (production.QueueCount <= 0)
            {
                LSSpawnerUnitComponent spawnerUnit = building.GetComponent<LSSpawnerUnitComponent>();
                spawnerUnit?.Reset();
            }
        }

        /// <summary>统一校验 ParentUnitId 是否为当前玩家存活的、带生产组件的建筑。</summary>
        private static LSUnit GetProducibleBuilding(
        this LSSpawnerUnitSystemComponent self, long parentUnitId, long playerId,
        out BuildConfig config, out LSSpawnerUnitComponent spawnerUnit)
        {
            config = null;
            spawnerUnit = null;

            LSWorld world = self.LSWorld();
            LSUnitComponent unitComponent = world.GetComponent<LSUnitComponent>();
            if (unitComponent == null)
            {
                return null;
            }

            LSUnit building = unitComponent.GetChild<LSUnit>(parentUnitId);
            if (building == null || building.IsDead || building.Type != LSUnitType.Build || building.TeamId != playerId)
            {
                return null;
            }

            if (!BuildConfigCategory.Instance.Contain(building.ConfigId))
            {
                return null;
            }

            config = BuildConfigCategory.Instance.Get(building.ConfigId);
            spawnerUnit = building.GetComponent<LSSpawnerUnitComponent>();
            return spawnerUnit == null ? null : building;
        }

        /// <summary>生产计时到点：构造创建信息并调用单位创建器；下单已扣费，故 isFree 为 true。</summary>
        public static void SpawnProducedUnit(this LSSpawnerUnitSystemComponent self, LSUnit building, LSSpawnerUnitComponent spawnerUnit)
        {
            LSWorld world = self.LSWorld();
            LSUnitCreatorComponent creator = world.GetComponent<LSUnitCreatorComponent>();
            LSTransformComponent transform = building.GetComponent<LSTransformComponent>();
            if (creator == null || transform == null || spawnerUnit.ProduceConfigId <= 0)
            {
                return;
            }

            LVector3 spawnPos = transform.Position;
            if (BuildConfigCategory.Instance.Contain(building.ConfigId))
            {
                BuildConfig config = BuildConfigCategory.Instance.Get(building.ConfigId);
                // Random 是结构体，需取出后写回，否则帧同步随机种子不会推进
                Lockstep.Math.Random random = self.GetRandom();
                LFloat halfX = new LFloat(config.scaleX) * LFloat.half;
                LFloat halfZ = new LFloat(config.scaleZ) * LFloat.half;
                LFloat minX = -(halfX + random.Range(LFloat.half, LFloat.one));
                LFloat maxX = halfX + random.Range(LFloat.half, LFloat.one);
                LFloat minZ = -(halfZ + random.Range(LFloat.half, LFloat.one));
                LFloat maxZ = halfZ + random.Range(LFloat.half, LFloat.one);
                spawnPos += new LVector3(random.Range(minX, maxX), LFloat.zero, random.Range(minZ, maxZ));
                self.SetRandom(random);
            }

            creator.AddQueueCreateUnit(new LSUnitCreateInfo()
            {
                ConfigId = spawnerUnit.ProduceConfigId,
                TemId = building.TeamId,
                ParentUnitId = building.Id,
                V3Pos = spawnPos,
                V3TargetPos = spawnerUnit.GatherPoint,
                IsFree =  true,
            });
        }
    }
}