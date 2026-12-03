using System.Collections.Generic;
using Lockstep.Math;

namespace ET
{
    /// <summary>
    /// 寻路查询接口。
    /// 1. 寻路地图的初始化
    /// 2. 动态修改节点数据
    /// 3. 获取寻路的路径信息
    /// 4. 更新动态障碍格子类型
    /// </summary>
    public interface IPathfinding
    {
        bool InitMap(int width, int height, IEnumerable<LVector2Int> obstacles);

        bool SetNodeData(LVector2Int cell, AStarNode node);

        public bool TryGetPath(LVector2Int start, LVector2Int end,out List<LVector2Int> path);

        bool UpdateDynamicObstacle(LVector2Int cell, bool blocked);
    }
}
