using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A* 寻路管理器（单例）。
/// 负责地图格子的创建、开启/关闭列表维护以及路径计算。
/// 坐标约定：Vector3Int.x 为列，Vector3Int.y 为行；内部数组以 nodes[y, x] 访问。
/// </summary>
public class AStarMgr
{
    private static AStarMgr _instance;

    /// <summary>全局唯一实例</summary>
    public static AStarMgr Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new AStarMgr();
            }
            return _instance;
        }
    }

    // 地图宽（列数）、高（行数）
    private int mapW;
    private int mapH;

    // 全部格子：nodes[y, x]
    private AStarNode[,] nodes;

    // 待检查的格子集合（按 f 值从小到大取出）
    private readonly List<AStarNode> openList = new List<AStarNode>();
    // 已检查完成的格子集合
    private readonly List<AStarNode> closeList = new List<AStarNode>();

    // 8 个方向的偏移；斜向移动代价更高
    private static readonly Vector2Int[] NeighborOffsets =
    {
        new Vector2Int(-1, -1), new Vector2Int(0, -1), new Vector2Int(1, -1),
        new Vector2Int(-1,  0),                         new Vector2Int(1,  0),
        new Vector2Int(-1,  1), new Vector2Int(0,  1), new Vector2Int(1,  1),
    };

    // 定点数移动代价：直线 1000，斜线 1414（约等于 1000 * √2）
    public const int StraightCost = 1000;
    public const int DiagonalCost = 1414;

    /// <summary>
    /// 初始化地图信息。每次调用都会重建格子数据。
    /// </summary>
    /// <param name="w">地图宽度（列数）</param>
    /// <param name="h">地图高度（行数）</param>
    /// <param name="listStop">不可通行的格子坐标列表，可为空</param>
    public void InitMapInfo(int w, int h, List<Vector3Int> listStop)
    {
        if (w <= 0 || h <= 0)
        {
            Debug.LogError($"地图尺寸非法：{w}x{h}，宽高必须大于 0");
            return;
        }

        mapW = w;
        mapH = h;
        nodes = new AStarNode[h, w];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                nodes[y, x] = new AStarNode(x, y, E_Node_Type.Walk);
            }
        }

        if (listStop != null)
        {
            for (int i = 0; i < listStop.Count; i++)
            {
                Vector3Int p = listStop[i];
                if (p.x < 0 || p.x >= mapW || p.y < 0 || p.y >= mapH)
                {
                    Debug.LogWarning($"障碍物坐标 {p} 超出地图范围，已忽略");
                    continue;
                }
                nodes[p.y, p.x].type = E_Node_Type.Stop;
            }
        }

        openList.Clear();
        closeList.Clear();
    }

    /// <summary>从共享 JSON（StreamingAssets）初始化地图与障碍。</summary>
    public bool InitMapInfoFromJson(string path = null)
    {
        MapObstacleData data = MapObstacleData.Load(path);
        if (data == null) return false;
        return InitMapInfo(data);
    }

    /// <summary>从 TextAsset 形式的共享 JSON 初始化地图与障碍。</summary>
    public bool InitMapInfo(TextAsset jsonAsset)
    {
        if (jsonAsset == null)
        {
            Debug.LogError("AStarMgr: JSON TextAsset 为空");
            return false;
        }
        MapObstacleData data;
        try
        {
            data = JsonUtility.FromJson<MapObstacleData>(jsonAsset.text);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"AStarMgr: JSON 解析失败\n{e.Message}");
            return false;
        }
        return InitMapInfo(data);
    }

    /// <summary>使用流场编辑器导出的障碍数据初始化 A* 地图。</summary>
    public bool InitMapInfo(MapObstacleData data)
    {
        if (data == null)
        {
            Debug.LogError("AStarMgr: 地图障碍数据为空");
            return false;
        }
        if (data.width <= 0 || data.height <= 0)
        {
            Debug.LogError($"AStarMgr: 地图尺寸非法 {data.width}x{data.height}");
            return false;
        }

        List<Vector3Int> stops = new List<Vector3Int>();
        if (data.obstacles != null)
        {
            for (int i = 0; i < data.obstacles.Count; i++)
            {
                Vector2Int cell = data.obstacles[i];
                if (cell.x >= 0 && cell.x < data.width && cell.y >= 0 && cell.y < data.height)
                {
                    stops.Add(new Vector3Int(cell.x, cell.y, 0));
                }
            }
        }

        InitMapInfo(data.width, data.height, stops);
        return true;
    }

    /// <summary>
    /// 将格子坐标转换为 AStarNode。
    /// </summary>
    /// <param name="cellPos">格子坐标（x=列，y=行）</param>
    /// <param name="node">转换结果；失败时为 null</param>
    /// <returns>坐标是否在地图范围内</returns>
    public bool CellPosToAStarNode(Vector3Int cellPos, out AStarNode node)
    {
        node = null;
        if (nodes == null)
        {
            Debug.LogWarning("地图尚未初始化，请先调用 InitMapInfo");
            return false;
        }
        if (cellPos.x < 0 || cellPos.x >= mapW || cellPos.y < 0 || cellPos.y >= mapH)
        {
            Debug.LogWarning($"格子坐标 {cellPos} 不在地图范围内（合法范围 x:0~{mapW - 1}, y:0~{mapH - 1}）");
            return false;
        }
        node = nodes[cellPos.y, cellPos.x];
        return true;
    }

    /// <summary>
    /// A* 核心寻路。
    /// 返回从起点到终点的格子列表（包含起点和终点）；参数非法或无路可走时返回 null。
    /// </summary>
    /// <param name="startCellPos">起点格子坐标</param>
    /// <param name="endCellPos">终点格子坐标</param>
    public List<AStarNode> FindPath(Vector3Int startCellPos, Vector3Int endCellPos)
    {
        if (nodes == null)
        {
            Debug.LogError("地图尚未初始化，无法寻路");
            return null;
        }

        AStarNode startNode;
        AStarNode endNode;
        if (!CellPosToAStarNode(startCellPos, out startNode) ||
            !CellPosToAStarNode(endCellPos, out endNode))
        {
            Debug.LogError("起点或终点不在地图范围内");
            return null;
        }

        if (startNode.type == E_Node_Type.Stop || endNode.type == E_Node_Type.Stop)
        {
            Debug.LogWarning("起点或终点是障碍物，无法寻路");
            return null;
        }

        // 起终点相同，直接返回
        if (startNode == endNode)
        {
            return new List<AStarNode> { startNode };
        }

        // 每次寻路前清空上一次的搜索残留
        ResetSearchState();
        openList.Clear();
        closeList.Clear();

        startNode.g = 0;
        startNode.h = Heuristic(startNode, endNode);
        startNode.f = startNode.h;
        startNode.fater = null;
        closeList.Add(startNode);

        AStarNode current = startNode;
        int guard = 0;
        int maxIterations = mapW * mapH * 4;

        while (guard++ < maxIterations)
        {
            // 检查 current 的 8 个邻居，符合条件的加入/更新开启列表
            for (int i = 0; i < NeighborOffsets.Length; i++)
            {
                Vector2Int offset = NeighborOffsets[i];
                Vector3Int neighborPos = new Vector3Int(current.x + offset.x, current.y + offset.y, 0);
                FindNearlyNodeToOpenList(neighborPos, current, endNode);
            }

            if (openList.Count == 0)
            {
                Debug.LogWarning("寻路结束：没有可到达终点的路径");
                return null;
            }

            // 取 f 值最小的格子继续搜索
            openList.Sort(SortByF);
            AStarNode next = openList[0];
            openList.RemoveAt(0);
            closeList.Add(next);
            current = next;

            if (current == endNode)
            {
                return BuildPath(current);
            }
        }

        Debug.LogError("寻路迭代次数异常，已终止以避免死循环");
        return null;
    }

    /// <summary>
    /// 检查某个坐标对应的格子是否可以加入/更新到开启列表。
    /// 已在开启列表但找到更短路径时会更新；已在关闭列表但找到更短路径时会重新开启。
    /// </summary>
    /// <param name="pos">待检查的格子坐标</param>
    /// <param name="startNode">当前格子</param>
    /// <param name="endNode">终点格子</param>
    public void FindNearlyNodeToOpenList(Vector3Int pos, AStarNode startNode, AStarNode endNode)
    {
        // 越界忽略
        if (nodes == null || pos.x < 0 || pos.x >= mapW || pos.y < 0 || pos.y >= mapH)
        {
            return;
        }
        //障碍物忽略
        AStarNode node = nodes[pos.y, pos.x];
        if (node.type == E_Node_Type.Stop)
        {
            return;
        }

        int dx = node.x - startNode.x;
        int dy = node.y - startNode.y;
        bool diagonal = dx != 0 && dy != 0;
        // 禁止穿角：斜向移动时，两个相邻的正交格子都必须可通行
        if (diagonal)
        {
          
            if (!CanWalk(startNode.x + dx, startNode.y) || !CanWalk(startNode.x, startNode.y + dy))
            {
                return;
            }
        }

        int moveCost = diagonal ? DiagonalCost : StraightCost;
        int newG = startNode.g + moveCost;

        int openIndex = openList.IndexOf(node);
        int closeIndex = closeList.IndexOf(node);

        if (closeIndex >= 0)
        {
            // 已关闭：只有更短路径才重新开启
            if (newG >= node.g)
            {
                return;
            }
            closeList.RemoveAt(closeIndex);
        }
        else if (openIndex >= 0)
        {
            // 已开启：只有更短路径才更新
            if (newG >= node.g)
            {
                return;
            }
            openList.RemoveAt(openIndex);
        }

        node.fater = startNode;
        node.g = newG;
        node.h = Heuristic(node, endNode);
        node.f = node.g + node.h;
        openList.Add(node);
    }

    /// <summary>
    /// 判断格子是否可通行（越界视为不可通行）。
    /// </summary>
    private bool CanWalk(int x, int y)
    {
        if (nodes == null || x < 0 || x >= mapW || y < 0 || y >= mapH)
        {
            return false;
        }
        return nodes[y, x].type == E_Node_Type.Walk;
    }

    /// <summary>
    /// 重置所有格子的搜索状态（不影响格子类型/障碍物）。
    /// </summary>
    private void ResetSearchState()
    {
        for (int y = 0; y < mapH; y++)
        {
            for (int x = 0; x < mapW; x++)
            {
                AStarNode node = nodes[y, x];
                node.f = 0;
                node.g = 0;
                node.h = 0;
                node.fater = null;
            }
        }
    }

    /// <summary>
    /// 八方向移动使用 Octile 距离作为启发函数，与移动代价一致且可采纳。
    /// </summary>
    private static int Heuristic(AStarNode node, AStarNode end)
    {
        int dx = Mathf.Abs(node.x - end.x);
        int dy = Mathf.Abs(node.y - end.y);
        int min = Mathf.Min(dx, dy);
        // Octile 距离的整数形式：直线部分 + 斜线节省部分
        return StraightCost * (dx + dy) + (DiagonalCost - 2 * StraightCost) * min;
    }

    /// <summary>
    /// 按 f 值升序排序，f 相同时保持稳定。
    /// </summary>
    private static int SortByF(AStarNode a, AStarNode b)
    {
        return a.f.CompareTo(b.f);
    }

    /// <summary>
    /// 从终点沿 fater 回溯到起点并反转，得到起点 -> 终点的路径。
    /// </summary>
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
