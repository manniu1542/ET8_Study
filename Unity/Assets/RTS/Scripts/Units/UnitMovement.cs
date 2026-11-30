using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 单位移动决策：处理移动命令和追击时的重新寻路。
/// 移动由 AStarPathAgent + AStarMovement 完成。
/// </summary>
public class UnitMovement : MonoBehaviour
{
    [SerializeField] private Targeter targeter = null;
    [SerializeField] private float minChaseRange = 5.0f;
    [SerializeField] private float maxChaseRange = 10.0f;
    [SerializeField] private RTSGridMap gridMap = null;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 360f;
    [SerializeField] private float arriveDistance = 0.05f;

    private AStarMovement movement;
    private readonly List<Vector3> pathBuffer = new List<Vector3>();
    private Vector2Int lastChaseCell = new Vector2Int(int.MinValue, int.MinValue);

    private void Awake()
    {
        if (targeter == null) targeter = GetComponent<Targeter>();
        movement = GetComponent<AStarMovement>();
        if (movement == null) movement = gameObject.AddComponent<AStarMovement>();
        ConfigureMovement();
    }

    private void ConfigureMovement()
    {
        movement.Configure(moveSpeed, rotationSpeed, arriveDistance);
    }

    private void Update()
    {
        if (GameState.IsOver)
        {
            Stop();
            return;
        }

        HandleChase();
    }

    public void MoveTo(Vector3 worldPosition)
    {
        if (targeter != null) targeter.ClearTarget();
        lastChaseCell = new Vector2Int(int.MinValue, int.MinValue);
        RequestPath(worldPosition);
    }

    public void Stop()
    {
        if (movement != null) movement.Stop();
    }

    private void HandleChase()
    {
        if (targeter == null) return;

        Targetable target = targeter.GetTarget();
        if (target == null)
        {
            lastChaseCell = new Vector2Int(int.MinValue, int.MinValue);
            return;
        }

        float distanceSquared = (target.transform.position - transform.position).sqrMagnitude;
        if (distanceSquared <= minChaseRange * minChaseRange ||
            distanceSquared >= maxChaseRange * maxChaseRange)
        {
            Stop();
            return;
        }

        RTSGridMap map = ResolveGridMap();
        if (map == null) return;

        Vector2Int targetCell = map.WorldToCell(target.transform.position);
        if (targetCell == lastChaseCell) return;

        lastChaseCell = targetCell;
        RequestPath(target.transform.position);
    }

    private void RequestPath(Vector3 destination)
    {
        RTSGridMap map = ResolveGridMap();
        if (map == null || movement == null) return;

        if (AStarPathAgent.TryFindPath(map, transform.position, destination, pathBuffer))
        {
            movement.SetPath(pathBuffer);
        }
        else
        {
            movement.Stop();
        }
    }

    private RTSGridMap ResolveGridMap()
    {
        if (gridMap != null) return gridMap;
        if (RTSGame.Instance != null)
        {
            gridMap = RTSGame.Instance.GridMap;
        }
        if (gridMap == null)
        {
            gridMap = FindObjectOfType<RTSGridMap>();
        }
        return gridMap;
    }
}
