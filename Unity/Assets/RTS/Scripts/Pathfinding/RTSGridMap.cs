using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// RTS 世界坐标与 A* 格子坐标之间的适配层。
/// 地图数据只来自 map_obstacles.json。
/// </summary>
public class RTSGridMap : MonoBehaviour
{
    [SerializeField] private TextAsset obstacleJson = null;
    [SerializeField] private Transform ground = null;
    [SerializeField] private bool deriveBoundsFromGroundWhenJsonMissing = true;

    private readonly HashSet<Vector2Int> dynamicBlocked = new HashSet<Vector2Int>();
    private readonly List<Vector2Int> staticObstacles = new List<Vector2Int>();

    public int Width { get; private set; }
    public int Height { get; private set; }
    public float CellSize { get; private set; }
    public float OriginX { get; private set; }
    public float OriginZ { get; private set; }
    public bool IsInitialized { get; private set; }

    private void Awake()
    {
        Initialize();
    }

    public bool Initialize()
    {
        MapObstacleData data = LoadMapData();
        if (data == null)
        {
            data = CreateFallbackData();
            if (data == null)
            {
                Debug.LogError("RTSGridMap: 无法加载地图障碍数据，也无法从 Ground 推导地图尺寸");
                IsInitialized = false;
                return false;
            }
            Debug.LogWarning("RTSGridMap: 未找到 map_obstacles.json，使用 Ground 推导的空白地图");
        }

        Width = data.width;
        Height = data.height;
        CellSize = data.cellSize > 0f ? data.cellSize : 1f;
        OriginX = data.originX;
        OriginZ = data.originZ;

        dynamicBlocked.Clear();
        staticObstacles.Clear();
        if (data.obstacles != null)
        {
            for (int i = 0; i < data.obstacles.Count; i++)
            {
                Vector2Int cell = data.obstacles[i];
                if (IsInside(cell) && !staticObstacles.Contains(cell))
                {
                    staticObstacles.Add(cell);
                }
            }
        }

        AStarMgr.Instance.InitMapInfo(data);
        IsInitialized = true;
        return true;
    }

    private MapObstacleData LoadMapData()
    {
        TextAsset asset = obstacleJson;
        if (asset == null)
        {
            asset = Resources.Load<TextAsset>("map_obstacles");
        }
        if (asset == null) return null;

        try
        {
            return JsonUtility.FromJson<MapObstacleData>(asset.text);
        }
        catch (System.Exception e)
        {
            Debug.LogError("RTSGridMap: 地图 JSON 解析失败\n" + e.Message);
            return null;
        }
    }

    private MapObstacleData CreateFallbackData()
    {
        if (ground == null || !deriveBoundsFromGroundWhenJsonMissing) return null;

        int width = Mathf.RoundToInt(ground.lossyScale.x);
        int height = Mathf.RoundToInt(ground.lossyScale.z);
        if (width <= 0 || height <= 0) return null;

        return MapObstacleData.Create(
            width,
            height,
            ground.position.x - width * 0.5f,
            ground.position.z - height * 0.5f,
            null);
    }

    public Vector2Int WorldToCell(Vector3 worldPosition)
    {
        return new Vector2Int(
            Mathf.FloorToInt((worldPosition.x - OriginX) / CellSize),
            Mathf.FloorToInt((worldPosition.z - OriginZ) / CellSize));
    }

    public Vector3 CellToWorld(Vector2Int cell, float y = 0f)
    {
        return new Vector3(
            OriginX + (cell.x + 0.5f) * CellSize,
            y,
            OriginZ + (cell.y + 0.5f) * CellSize);
    }

    public bool IsInside(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height;
    }

    public IReadOnlyList<Vector2Int> GetStaticObstacles()
    {
        return staticObstacles;
    }

    public bool IsWalkable(Vector2Int cell)
    {
        if (!IsInside(cell) || dynamicBlocked.Contains(cell)) return false;

        AStarNode node;
        if (!AStarMgr.Instance.CellPosToAStarNode(new Vector3Int(cell.x, cell.y, 0), out node))
        {
            return false;
        }
        return node.type == E_Node_Type.Walk;
    }

    public void SetBlocked(Vector2Int cell, bool blocked)
    {
        if (!IsInside(cell)) return;

        AStarNode node;
        if (!AStarMgr.Instance.CellPosToAStarNode(new Vector3Int(cell.x, cell.y, 0), out node))
        {
            return;
        }

        node.type = blocked ? E_Node_Type.Stop : E_Node_Type.Walk;
        if (blocked) dynamicBlocked.Add(cell);
        else dynamicBlocked.Remove(cell);
    }

    public bool FindPath(Vector3 startWorld, Vector3 endWorld, List<Vector3> waypoints)
    {
        if (waypoints == null) return false;
        waypoints.Clear();
        if (!IsInitialized && !Initialize()) return false;
        //修正起始的格子位置。 终点的格子位置，
        Vector2Int startCell = FindNearestWalkable(WorldToCell(startWorld), 8);
        Vector2Int endCell = FindNearestWalkable(WorldToCell(endWorld), 16);
        if (!IsInside(startCell) || !IsInside(endCell)) return false;

        List<AStarNode> path = AStarMgr.Instance.FindPath(
            new Vector3Int(startCell.x, startCell.y, 0),
            new Vector3Int(endCell.x, endCell.y, 0));

        if (path == null || path.Count == 0) return false;

        for (int i = 0; i < path.Count; i++)
        {
            waypoints.Add(CellToWorld(new Vector2Int(path[i].x, path[i].y), 0f));
        }
        return true;
    }

    private Vector2Int FindNearestWalkable(Vector2Int origin, int maxRadius)
    {
        if (IsWalkable(origin)) return origin;

        for (int radius = 1; radius <= maxRadius; radius++)
        {
            Vector2Int best = new Vector2Int(-1, -1);
            int bestDistance = int.MaxValue;

            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    
                    if (Mathf.Abs(dx) != radius && Mathf.Abs(dy) != radius) continue;

                    Vector2Int candidate = new Vector2Int(origin.x + dx, origin.y + dy);
                    if (!IsWalkable(candidate)) continue;

                    int distance = dx * dx + dy * dy;
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        best = candidate;
                    }
                }
            }

            if (bestDistance != int.MaxValue) return best;
        }

        return new Vector2Int(-1, -1);
    }
}
