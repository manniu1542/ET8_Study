using System.Collections.Generic;
using Lockstep.Math;

namespace ET
{
    [FriendOf(typeof(AStarPathComponent))]
    [EntitySystemOf(typeof(AStarPathComponent))]
    [LSEntitySystemOf(typeof(AStarPathComponent))]
    public static partial class AStarPathComponentSystem
    {
        private const int StraightCost = AStarPathComponent.StraightCost;
        private const int DiagonalCost = AStarPathComponent.DiagonalCost;

        [EntitySystem]
        private static void Awake(this AStarPathComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this AStarPathComponent self)
        {
            self.Clear();
        }

        public static bool InitMap(this AStarPathComponent self, int width, int height,
        IEnumerable<LVector2Int> obstacles)
        {
            if (self == null)
            {
                Log.Warning("AStarPathComponent: 寻路组件为空，地图初始化失败");
                return false;
            }

            if (width <= 0 || height <= 0)
            {
                Log.Warning($"AStarPathComponent: 地图尺寸非法 {width}x{height}");
                return false;
            }

            self.mapW = width;
            self.mapH = height;
            self.nodes = new AStarNode[height, width];
            self.hsBlocked.Clear();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    self.nodes[y, x] = new AStarNode(x, y, E_Node_Type.Walk);
                }
            }

            if (obstacles != null)
            {
                foreach (LVector2Int cell in obstacles)
                {
                    if (!self.IsInside(cell)) continue;
                    self.nodes[cell.y, cell.x].type = E_Node_Type.Stop;
                    self.hsBlocked.Add(cell);
                }
            }

            self.openList.Clear();
            self.closeList.Clear();
            return true;
        }

        public static bool UpdateDynamicObstacle(this AStarPathComponent self, LVector2Int cell, bool isObstacle)
        {
            if (self == null || !self.TryGetNode(cell, out AStarNode target))
            {
                return false;
            }
            //如果是阻碍,也包含着则 
            if (isObstacle && self.hsBlocked.Contains(cell))
                return false;
            
            if (isObstacle)
            {
                target.type = E_Node_Type.Stop;
                self.hsBlocked.Add(cell);
            }
            else
            {
                target.type = E_Node_Type.Stop;
                self.hsBlocked.Remove(cell);
            }
            
            return true;
        }
       /// <summary>
       /// 更新所有障碍物
       /// </summary>
       /// <param name="self"></param>
       /// <param name="listCell"></param>
        public static void UpdateAllObstacle(this AStarPathComponent self, List<LVector2Int> listCell)
        {
            foreach (var cell in self.hsBlocked)
            {
                self.UpdateDynamicObstacle(cell, false);
            }

            foreach (var cell in listCell)
            {
                self.UpdateDynamicObstacle(cell, true);
            }
        }

        
        
        public static List<AStarNode> FindPath(this AStarPathComponent self, LVector2Int start, LVector2Int end)
        {
            if (self == null || !self.TryGetNode(start, out AStarNode startNode) ||
                !self.TryGetNode(end, out AStarNode endNode))
            {
                return null;
            }

            if (startNode.type == E_Node_Type.Stop || endNode.type == E_Node_Type.Stop)
            {
                return null;
            }

            if (ReferenceEquals(startNode, endNode))
            {
                return new List<AStarNode> { startNode };
            }

            self.ResetSearchState();
            self.openList.Clear();
            self.closeList.Clear();

            startNode.g = 0;
            startNode.h = Heuristic(startNode, endNode);
            startNode.f = startNode.h;
            startNode.fater = null;
            self.closeList.Add(startNode);

            AStarNode current = startNode;
            int guard = 0;
            int maxIterations = self.mapW * self.mapH * 4;

            while (guard++ < maxIterations)
            {
                for (int i = 0; i < self.NeighborOffsets.Length; i++)
                {
                    LVector2Int offset = self.NeighborOffsets[i];
                    LVector2Int neighborPos = new LVector2Int(current.x + offset.x, current.y + offset.y);
                    self.TryOpenNode(neighborPos, current, endNode);
                }

                if (self.openList.Count == 0)
                {
                    return null;
                }

                self.openList.Sort((a, b) => a.f.CompareTo(b.f));
                AStarNode next = self.openList[0];
                self.openList.RemoveAt(0);
                self.closeList.Add(next);
                current = next;

                if (ReferenceEquals(current, endNode))
                {
                    return BuildPath(current);
                }
            }

            Log.Warning("AStarPathComponent: 寻路迭代次数超限");
            return null;
        }

        public static bool TryGetPath(this AStarPathComponent self, LVector2Int start, LVector2Int end,
        List<LVector2Int> path)
        {
            if (path == null) return false;
            path.Clear();

            List<AStarNode> nodesPath = self.FindPath(start, end);
            if (nodesPath == null || nodesPath.Count == 0)
            {
                return false;
            }

            for (int i = 0; i < nodesPath.Count; i++)
            {
                path.Add(new LVector2Int(nodesPath[i].x, nodesPath[i].y));
            }

            return true;
        }

        public static bool IsInside(this AStarPathComponent self, LVector2Int cell)
        {
            return self != null && cell.x >= 0 && cell.x < self.mapW && cell.y >= 0 && cell.y < self.mapH;
        }

        public static bool TryGetNode(this AStarPathComponent self, LVector2Int cell, out AStarNode node)
        {
            node = null;
            return self != null && self.IsInside(cell) && (node = self.nodes[cell.y, cell.x]) != null;
        }

        public static void Clear(this AStarPathComponent self)
        {
            if (self == null) return;

            self.nodes = null;
            self.mapW = 0;
            self.mapH = 0;
            self.openList.Clear();
            self.closeList.Clear();
            self.hsBlocked.Clear();
        }

        private static void TryOpenNode(this AStarPathComponent self, LVector2Int pos, AStarNode current,
        AStarNode endNode)
        {
            if (!self.TryGetNode(pos, out AStarNode node) || node.type == E_Node_Type.Stop)
            {
                return;
            }

            int dx = node.x - current.x;
            int dy = node.y - current.y;
            bool diagonal = dx != 0 && dy != 0;
            if (diagonal && (!self.CanWalk(current.x + dx, current.y) || !self.CanWalk(current.x, current.y + dy)))
            {
                return;
            }

            int moveCost = diagonal ? DiagonalCost : StraightCost;
            int newG = current.g + moveCost;

            int openIndex = self.openList.IndexOf(node);
            int closeIndex = self.closeList.IndexOf(node);

            if (closeIndex >= 0)
            {
                if (newG >= node.g) return;
                self.closeList.RemoveAt(closeIndex);
            }
            else if (openIndex >= 0)
            {
                if (newG >= node.g) return;
                self.openList.RemoveAt(openIndex);
            }

            node.fater = current;
            node.g = newG;
            node.h = Heuristic(node, endNode);
            node.f = node.g + node.h;
            self.openList.Add(node);
        }

        private static bool CanWalk(this AStarPathComponent self, int x, int y)
        {
            return self != null && self.nodes != null && x >= 0 && x < self.mapW && y >= 0 && y < self.mapH &&
                    self.nodes[y, x].type == E_Node_Type.Walk;
        }

        private static void ResetSearchState(this AStarPathComponent self)
        {
            for (int y = 0; y < self.mapH; y++)
            {
                for (int x = 0; x < self.mapW; x++)
                {
                    AStarNode node = self.nodes[y, x];
                    node.f = 0;
                    node.g = 0;
                    node.h = 0;
                    node.fater = null;
                }
            }
        }

        private static int Heuristic(AStarNode node, AStarNode end)
        {
            int dx = System.Math.Abs(node.x - end.x);
            int dy = System.Math.Abs(node.y - end.y);
            int min = System.Math.Min(dx, dy);
            return StraightCost * (dx + dy) + (DiagonalCost - 2 * StraightCost) * min;
        }

        private static List<AStarNode> BuildPath(AStarNode endNode)
        {
            List<AStarNode> path = new List<AStarNode>();
            AStarNode current = endNode;
            while (current != null)
            {
                path.Add(current);
                current = current.fater;
            }

            path.Reverse();
            return path;
        }
    }
}