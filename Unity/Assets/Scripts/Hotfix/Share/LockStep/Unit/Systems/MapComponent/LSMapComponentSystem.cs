using System.Collections.Generic;
using System.Text;
using Lockstep.Math;

namespace ET
{
    [Event(SceneType.LockStepClient | SceneType.LockStepServer)]
    [FriendOfAttribute(typeof(ET.LSMapComponent))]
    public class LSMapComponentUnitEvent_Create : AEvent<LSWorld, UnitEvent_Create>
    {
        protected override async ETTask Run(LSWorld root, UnitEvent_Create args)
        {
            var scr = root.GetComponent<LSMapComponent>();
            if (args.type == LSUnitType.Build)
            {
                scr.AddBuildObstacle(args.V3Pos, args.ConfigId);
            }

            await ETTask.CompletedTask;
        }
    }
    [Event(SceneType.LockStepClient | SceneType.LockStepServer)]
    [FriendOfAttribute(typeof(ET.LSMapComponent))]
    public class LSMapComponentUnitEvent_Destroy : AEvent<LSWorld, UnitEvent_Destroy>
    {
        protected override async ETTask Run(LSWorld root, UnitEvent_Destroy args)
        {
            var scr = root.GetComponent<LSMapComponent>();
            if (args.type == LSUnitType.Build)
            {
                scr.RemoveBuildObstacle(args.V3Pos, args.ConfigId);
            }

            await ETTask.CompletedTask;
        }
    }
    [FriendOf(typeof(LSMapComponent))]
    [FriendOf(typeof(AStarPathComponent))]
    [EntitySystemOf(typeof(LSMapComponent))]
    [LSEntitySystemOf(typeof(LSMapComponent))]
    public static partial class LSMapComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSMapComponent self, int mapID)
        {
            self.MapConfigID = mapID;
            self.hsDynamicBlocked = new HashSet<LVector2Int>();

            self.pathFinding = self.AddComponent<AStarPathComponent>();
            self.ScrPathFindingID = self.pathFinding.Id;
            self.InitMapData();
        }

        public static void InitMapData(this LSMapComponent self)
        {
            self.mapConfig = MapConfigCategory.Instance.Get(self.MapConfigID);

            self.InitMap();
        }

        [EntitySystem]
        private static void Destroy(this LSMapComponent self)
        {
            self.hsDynamicBlocked.Clear();
            self.pathFinding = null;
            self.hsStaticBlocked.Clear();
        }

        [LSEntitySystem] //只重置数据；寻路组件是纯缓存，不参与快照，可在此重建
        private static void LSRollback(this ET.LSMapComponent self)
        {
            LSLog.Error(self.LSWorld(), "进行map的快照还原了！");

            self.RemoveComponent<AStarPathComponent>();
            self.pathFinding = self.AddComponentWithId<AStarPathComponent>(self.ScrPathFindingID);

            self.InitMapData();
        }

        //初始化地图组件。
        private static void InitMap(this LSMapComponent self)
        {
            if (self.mapConfig == null)
            {
                Log.Warning($"MapComponent: 未找到地图配置，跳过 A* 地图初始化");
                return;
            }

            self.GetStaticObstacles(self.mapConfig);

            using var list = ListComponent<LVector2Int>.Create();
            list.AddRange(self.hsStaticBlocked);
            list.AddRange(self.hsDynamicBlocked);

            self.pathFinding.InitMap(self.mapConfig.Width, self.mapConfig.Height, list);
        }

        //初始化地图上的玩家 信息。建立基地，并建立初始小兵
        public static void InitPlayerInfo(this LSMapComponent self)
        {
        }

        /// <summary>
        /// 计算建筑占地格子。
        /// BuildConfig.scaleX 为横向(x轴)格子数，scaleZ 为纵向(z轴)格子数。
        /// clickGroundPos 是建筑中心点，占地以该点所在格子为中心向两侧扩展。
        /// 偶数格时中心落在两个格子交界，取左侧/下侧格子作为中心格。
        /// LVector2Int 中 x 为列、y 为行，与 WorldToCell 保持一致。
        /// </summary>
        public static void GetBuildCells(this LSMapComponent self, LVector3 clickGroundPos, int buildID, List<LVector2Int> cells,
        bool isCheckCreate = false)
        {
            cells?.Clear();
            if (cells == null || self.mapConfig == null)
                return;

            if (!UnitConfigCategory.Instance.Contain(buildID))
                return;

            UnitConfig unitConfig = UnitConfigCategory.Instance.Get(buildID);
            if (unitConfig.Type != (int)LSUnitType.Build)
                return;

            if (!BuildConfigCategory.Instance.Contain(buildID))
                return;

            BuildConfig buildConfig = BuildConfigCategory.Instance.Get(buildID);
            int colCount = buildConfig.scaleX > 0 ? buildConfig.scaleX : 1;
            int rowCount = buildConfig.scaleZ > 0 ? buildConfig.scaleZ : 1;

            LVector2Int centerCell = self.WorldToCell(clickGroundPos);
            int minAdd = isCheckCreate ? -1 : 0;
            int maxAdd = isCheckCreate ? 1 : 0;

            int minCol = centerCell.x - colCount / 2;
            int minRow = centerCell.y - rowCount / 2;
            int maxCol = minCol + colCount - 1;
            int maxRow = minRow + rowCount - 1;

            for (int col = minCol + minAdd; col <= maxCol + maxAdd; col++)
            {
                for (int row = minRow + minAdd; row <= maxRow + maxAdd; row++)
                {
                    cells.Add(new LVector2Int(col, row));
                }
            }
        }

        /// <summary>
        /// 检测建筑占地的所有格子是否可用。非建筑单位不做占位校验。
        /// </summary>
        public static bool IsCreateBuild(this LSMapComponent self, LVector3 clickGroundPos, int buildID)
        {
            if (!UnitConfigCategory.Instance.Contain(buildID))
                return true;

            if (UnitConfigCategory.Instance.Get(buildID).Type != (int)LSUnitType.Build)
                return true;

            using var cells = ListComponent<LVector2Int>.Create();
            self.GetBuildCells(clickGroundPos, buildID, cells, true);
            if (cells.Count == 0)
                return false;

          
            foreach (LVector2Int cell in cells)
            {
                if (!self.IsWalkable(cell))
                    return false;
            }

            return true;
        }

        //添加动态障碍
        public static void AddDynamicOb(this LSMapComponent self, LVector2Int v2Int)
        {
            self.hsDynamicBlocked.Add(v2Int);
            self.pathFinding.UpdateDynamicObstacle(v2Int, true);
        }

        //移除动态障碍
        public static void RemoveDynamicOb(this LSMapComponent self, LVector2Int v2Int)
        {
            self.hsDynamicBlocked.Remove(v2Int);
            self.pathFinding.UpdateDynamicObstacle(v2Int, false);
        }

        /// <summary>创建建筑时，把建筑占地的所有格子加入动态障碍。</summary>
        public static void AddBuildObstacle(this LSMapComponent self, LVector3 clickGroundPos, int buildID)
        {
            if (self.pathFinding == null)
                return;

            using var cells = ListComponent<LVector2Int>.Create();
            self.GetBuildCells(clickGroundPos, buildID, cells);

            foreach (LVector2Int cell in cells)
            {
                self.AddDynamicOb(cell);
            }

        }

        /// <summary>移除建筑时，清除建筑占地的所有动态障碍格子。</summary>
        public static void RemoveBuildObstacle(this LSMapComponent self, LVector3 worldPos, int buildID)
        {
            if (self.pathFinding == null)
                return;

            using var cells = ListComponent<LVector2Int>.Create();
            self.GetBuildCells(worldPos, buildID, cells);
            foreach (LVector2Int cell in cells)
            {
                self.RemoveDynamicOb(cell);
            }
        }

        /// <summary>通过寻路组件查询格子坐标路径。</summary>
        public static bool TryGetPath(this LSMapComponent self, LVector2Int start, LVector2Int end, out ListComponent<LVector2Int> path)
        {
            path = ListComponent<LVector2Int>.Create();
            return self.pathFinding.TryGetPath(start, end, path);
        }

        /// <summary>
        /// 通过世界坐标寻路。
        /// 起点或终点落在障碍物上时，会向周围搜索最近的可通行格子。
        /// </summary>
        public static bool FindPath(this LSMapComponent self, LVector3 startWorld, LVector3 endWorld, List<LVector3> waypoints)
        {
            if (waypoints == null) return false;
            waypoints.Clear();

            if (self.mapConfig == null) return false;

            AStarPathComponent pathFinding = self.pathFinding;
            if (!pathFinding.IsInitialized)
            {
                self.InitMap();
                if (!pathFinding.IsInitialized) return false;
            }

            LVector2Int startCell = self.FindNearestWalkable(self.WorldToCell(startWorld), 8);
            LVector2Int endCell = self.FindNearestWalkable(self.WorldToCell(endWorld), 16);
            if (!self.IsInside(startCell) || !self.IsInside(endCell)) return false;

            List<AStarNode> path = pathFinding.FindPath(startCell, endCell);
            if (path == null || path.Count == 0) return false;

            for (int i = 0; i < path.Count; i++)
            {
                waypoints.Add(self.CellToWorld(new LVector2Int(path[i].x, path[i].y)));
            }

            return true;
        }

        /// <summary>
        /// 世界坐标属于那个格子， 世界坐标转为 格子坐标系，再转为具体格子
        /// </summary>
        /// <param name="self"></param>
        /// <param name="worldPosition"></param>
        /// <returns></returns>
        public static LVector2Int WorldToCell(this LSMapComponent self, LVector3 worldPosition)
        {
            MapConfig config = self.mapConfig;
            int cellSize = config != null && config.CellSize > 0 ? config.CellSize : 1;
            int originX = config != null ? config.OriginX : 0;
            int originZ = config != null ? config.OriginZ : 0;
            //格子坐标系坐标
            LFloat GridX = (worldPosition.x - new LFloat(originX)) / new LFloat(cellSize);
            LFloat GridY = (worldPosition.z - new LFloat(originZ)) / new LFloat(cellSize);
            //刚好格子大小为1.舍弃掉小数就是 所在的格子。
            return new LVector2Int(LMath.FloorToInt(GridX), LMath.FloorToInt(GridY));
        }

        /// <summary>
        /// 把改格子的中心点位置的世界坐标返回
        /// </summary>
        /// <param name="self"></param>
        /// <param name="cell"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public static LVector3 CellToWorld(this LSMapComponent self, LVector2Int cell, LFloat y = default)
        {
            MapConfig config = self.mapConfig;
            int cellSize = config != null && config.CellSize > 0 ? config.CellSize : 1;
            int originX = config != null ? config.OriginX : 0;
            int originZ = config != null ? config.OriginZ : 0;
            LFloat halfCell = LFloat.half * new LFloat(cellSize);

            //格子坐标系的格子
            LFloat GridX = new LFloat(cell.x) * new LFloat(cellSize) + halfCell;
            LFloat GridY = new LFloat(cell.y) * new LFloat(cellSize) + halfCell;
            //格子坐标系=>世界坐标系
            return new LVector3(GridX + new LFloat(originX), y, GridY + new LFloat(originZ));
        }

        public static bool IsWalkable(this LSMapComponent self, LVector2Int cell)
        {
            AStarPathComponent pathFinding = self.pathFinding;
            return pathFinding != null && pathFinding.IsInside(cell) &&
                    pathFinding.TryGetNode(cell, out AStarNode node) && node.type == E_Node_Type.Walk;
        }

        public static bool IsInside(this LSMapComponent self, LVector2Int cell)
        {
            AStarPathComponent pathFinding = self.pathFinding;
            return pathFinding != null && pathFinding.IsInside(cell);
        }

        /// <summary>从 origin 开始按环形逐层查找最近的可通行格子。</summary>
        public static LVector2Int FindNearestWalkable(this LSMapComponent self, LVector2Int origin, int maxRadius)
        {
            if (self.IsWalkable(origin)) return origin;

            for (int radius = 1; radius <= maxRadius; radius++)
            {
                LVector2Int best = new LVector2Int(-1, -1);
                int bestDistance = int.MaxValue;

                for (int dx = -radius; dx <= radius; dx++)
                {
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        if (System.Math.Abs(dx) != radius && System.Math.Abs(dy) != radius) continue;

                        LVector2Int candidate = new LVector2Int(origin.x + dx, origin.y + dy);
                        if (!self.IsWalkable(candidate)) continue;

                        int distance = dx * dx + dy * dy;
                        if (distance >= bestDistance) continue;

                        bestDistance = distance;
                        best = candidate;
                    }
                }

                if (bestDistance != int.MaxValue) return best;
            }

            return new LVector2Int(-1, -1);
        }

        private static void GetStaticObstacles(this LSMapComponent self, MapConfig config)
        {
            self.hsStaticBlocked = new HashSet<LVector2Int>();
            if (config.Obstacles == null) return;

            int count = System.Math.Min(config.ObstacleCount, config.Obstacles.Length / 2);
            for (int i = 0; i < count; i++)
            {
                self.hsStaticBlocked.Add(new LVector2Int(config.Obstacles[i * 2], config.Obstacles[i * 2 + 1]));
            }
        }
    }
}