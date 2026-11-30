using UnityEngine;

/// <summary>
/// 根据 A* 地图数据生成可见墙体，确保视觉障碍与寻路障碍完全一致。
/// </summary>
public class RTSMapBuilder : MonoBehaviour
{
    [SerializeField] private Transform wallRoot = null;
    [SerializeField] private Material wallMaterial = null;
    [SerializeField] private float wallHeight = 1f;

    private bool built;

    private void Start()
    {
        Build();
    }

    [ContextMenu("Rebuild Map Visuals")]
    public void Build()
    {
        if (built) return;

        RTSGame game = RTSGame.Instance;
        if (game == null || game.GridMap == null)
        {
            Debug.LogWarning("RTSMapBuilder: 未找到 RTSGridMap");
            return;
        }

        RTSGridMap map = game.GridMap;
        if (!map.IsInitialized && !map.Initialize()) return;

        if (wallRoot == null)
        {
            GameObject root = new GameObject("AStarWalls");
            root.transform.SetParent(transform, false);
            wallRoot = root.transform;
        }

        System.Collections.Generic.IReadOnlyList<Vector2Int> obstacles = map.GetStaticObstacles();
        for (int i = 0; i < obstacles.Count; i++)
        {
            Vector2Int cell = obstacles[i];
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Wall_" + cell.x + "_" + cell.y;
            wall.transform.SetParent(wallRoot, false);
            wall.transform.position = map.CellToWorld(cell, wallHeight * 0.5f);
            wall.transform.localScale = new Vector3(map.CellSize, wallHeight, map.CellSize);

            if (wallMaterial != null)
            {
                Renderer renderer = wall.GetComponent<Renderer>();
                if (renderer != null) renderer.sharedMaterial = wallMaterial;
            }
        }

        built = true;
    }
}
