using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// 流场与 A* 共用的地图障碍数据（JSON）。
/// 坐标约定：x = 列，y = 行；网格 (0,0) 位于地图左下角，每格 1 世界单位。
/// 默认存放在 StreamingAssets/map_obstacles.json。
/// </summary>
[Serializable]
public class MapObstacleData
{
    public const int CurrentVersion = 1;
    public const string DefaultFileName = "map_obstacles.json";

    public int version = CurrentVersion;
    public int width;
    public int height;
    public float cellSize = 1f;
    public float originX;
    public float originZ;
    public List<Vector2Int> obstacles = new List<Vector2Int>();

    public static string GetDefaultPath()
    {
        return Path.Combine(Application.streamingAssetsPath, DefaultFileName);
    }

    /// <summary>相对路径按 StreamingAssets 解析，绝对路径直接使用。</summary>
    public static string ResolvePath(string path)
    {
        if (string.IsNullOrEmpty(path)) return GetDefaultPath();
        if (Path.IsPathRooted(path)) return path;
        return Path.Combine(Application.streamingAssetsPath, path);
    }

    public static MapObstacleData Create(int width, int height, float originX, float originZ,
        IEnumerable<Vector2Int> cells)
    {
        MapObstacleData data = new MapObstacleData
        {
            version = CurrentVersion,
            width = width,
            height = height,
            cellSize = 1f,
            originX = originX,
            originZ = originZ,
            obstacles = new List<Vector2Int>()
        };

        if (cells != null)
        {
            foreach (Vector2Int cell in cells)
            {
                if (cell.x < 0 || cell.x >= width || cell.y < 0 || cell.y >= height) continue;
                if (!data.obstacles.Contains(cell)) data.obstacles.Add(cell);
            }
        }

        data.obstacles.Sort((a, b) =>
        {
            int byY = a.y.CompareTo(b.y);
            return byY != 0 ? byY : a.x.CompareTo(b.x);
        });
        return data;
    }

    public static MapObstacleData Load(string path = null)
    {
        string fullPath = ResolvePath(path);
        if (!File.Exists(fullPath))
        {
            Debug.LogWarning($"地图障碍数据不存在：{fullPath}");
            return null;
        }

        try
        {
            MapObstacleData data = JsonUtility.FromJson<MapObstacleData>(File.ReadAllText(fullPath));
            if (data == null)
            {
                Debug.LogError($"地图障碍数据解析失败：{fullPath}");
                return null;
            }
            if (data.version != CurrentVersion)
            {
                Debug.LogWarning($"地图障碍数据版本为 {data.version}，当前工具使用 {CurrentVersion}：{fullPath}");
            }
            if (data.obstacles == null) data.obstacles = new List<Vector2Int>();
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"读取地图障碍数据失败：{fullPath}\n{e.Message}");
            return null;
        }
    }

    public bool Save(string path = null)
    {
        string fullPath = ResolvePath(path);
        try
        {
            string directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            if (obstacles == null) obstacles = new List<Vector2Int>();
            File.WriteAllText(fullPath, JsonUtility.ToJson(this, true));
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"写入地图障碍数据失败：{fullPath}\n{e.Message}");
            return false;
        }
    }

    public HashSet<Vector2Int> ToHashSet()
    {
        HashSet<Vector2Int> set = new HashSet<Vector2Int>();
        if (obstacles == null) return set;
        for (int i = 0; i < obstacles.Count; i++)
        {
            Vector2Int cell = obstacles[i];
            if (cell.x >= 0 && cell.x < width && cell.y >= 0 && cell.y < height)
            {
                set.Add(cell);
            }
        }
        return set;
    }
}
