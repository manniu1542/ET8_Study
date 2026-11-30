using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 寻路请求入口。业务代码只依赖这个静态接口，不直接触碰 AStarMgr。
/// </summary>
public static class AStarPathAgent
{
    public static bool TryFindPath(RTSGridMap map, Vector3 start, Vector3 destination, List<Vector3> waypoints)
    {
        if (map == null || waypoints == null) return false;
        return map.FindPath(start, destination, waypoints);
    }
}
