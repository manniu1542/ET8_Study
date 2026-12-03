using System.Collections.Generic;
using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(LSMapComponent))]
    [FriendOf(typeof(AStarPathComponent))]
    [EntitySystemOf(typeof(LSMapComponent))]
    [LSEntitySystemOf(typeof(LSMapComponent))]
    public static partial class LSMapComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSMapComponent self, string mapName)
        {
            foreach (var mapinfo in MapConfigCategory.Instance.GetAll())
            {
                if (mapinfo.Value.Name == mapName)
                {
                    self.mapConfig = mapinfo.Value;
                    break;
                }
            }

            self.hsDynamicBlocked = new HashSet<LVector2Int>();
            self.pathFinding = self.AddComponent<AStarPathComponent>();

            self.InitMap();
        }

        [EntitySystem]
        private static void Destroy(this LSMapComponent self)
        {
            self.hsDynamicBlocked.Clear();
            self.pathFinding = null;
            self.hsStaticBlocked.Clear();
        }

        [LSEntitySystem]
        private static void LSUpdate(this ET.LSMapComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSRollback(this ET.LSMapComponent self)
        {
            using var list = ListComponent<LVector2Int>.Create();
            list.AddRange(self.hsStaticBlocked);
            list.AddRange(self.hsDynamicBlocked);
        
            self.pathFinding.UpdateAllObstacle(list);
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
            self.pathFinding.InitMap(self.mapConfig.Width,
                self.mapConfig.Height,
                self.hsStaticBlocked);
        }

        //初始化地图上的玩家 信息。建立基地，并建立初始小兵
        public static void InitPlayerInfo(this LSMapComponent self)
        {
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

        public static LVector2Int WorldToCell(this LSMapComponent self, LVector3 worldPosition)
        {
            MapConfig config = self.mapConfig;
            int cellSize = config != null && config.CellSize > 0 ? config.CellSize : 1;
            int originX = config != null ? config.OriginX : 0;
            int originZ = config != null ? config.OriginZ : 0;

            return new LVector2Int(
                LMath.FloorToInt((worldPosition.x - new LFloat(originX)) / new LFloat(cellSize)),
                LMath.FloorToInt((worldPosition.z - new LFloat(originZ)) / new LFloat(cellSize)));
        }

        public static LVector3 CellToWorld(this LSMapComponent self, LVector2Int cell, LFloat y = default)
        {
            MapConfig config = self.mapConfig;
            int cellSize = config != null && config.CellSize > 0 ? config.CellSize : 1;
            int originX = config != null ? config.OriginX : 0;
            int originZ = config != null ? config.OriginZ : 0;
            LFloat halfCell = LFloat.half * new LFloat(cellSize);

            return new LVector3(
                new LFloat(originX) + new LFloat(cell.x) * new LFloat(cellSize) + halfCell,
                y,
                new LFloat(originZ) + new LFloat(cell.y) * new LFloat(cellSize) + halfCell);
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