using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 沿 A* waypoint 移动。Tick 与 Update 分离，方便后续接入固定帧同步。
/// </summary>
public class AStarMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 360f;
    [SerializeField] private float arriveDistance = 0.05f;

    private readonly List<Vector3> waypoints = new List<Vector3>();
    private int waypointIndex;

    public bool HasPath { get { return waypointIndex < waypoints.Count; } }
    public int RemainingWaypoints { get { return Mathf.Max(0, waypoints.Count - waypointIndex); } }

    public void Configure(float newMoveSpeed, float newRotationSpeed, float newArriveDistance)
    {
        moveSpeed = newMoveSpeed;
        rotationSpeed = newRotationSpeed;
        arriveDistance = newArriveDistance;
    }

    public void SetPath(List<Vector3> path)
    {
        waypoints.Clear();
        waypointIndex = 0;
        if (path == null) return;

        waypoints.AddRange(path);
        if (waypoints.Count > 0 && Vector3.Distance(transform.position, waypoints[0]) <= arriveDistance)
        {
            waypointIndex = 1;
        }
    }

    public void Stop()
    {
        waypoints.Clear();
        waypointIndex = 0;
    }

    private void Update()
    {
        if (GameState.IsOver) return;
        Tick(Time.deltaTime);
    }

    public void Tick(float deltaTime)
    {
        if (!HasPath || deltaTime <= 0f) return;

        Vector3 target = waypoints[waypointIndex];
        target.y = transform.position.y;

        Vector3 delta = target - transform.position;
        if (delta.sqrMagnitude <= arriveDistance * arriveDistance)
        {
            waypointIndex++;
            return;
        }

        Vector3 direction = delta.normalized;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * deltaTime);

        if (direction.sqrMagnitude > 0.0001f && rotationSpeed > 0f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * deltaTime);
        }
    }
}
