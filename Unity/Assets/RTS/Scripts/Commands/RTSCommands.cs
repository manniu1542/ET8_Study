using System.Collections.Generic;
using UnityEngine;

public abstract class RTSCommand
{
    public abstract void Execute();
}

public sealed class MoveCommand : RTSCommand
{
    private readonly int[] unitIds;
    private readonly Vector3 destination;

    public MoveCommand(IList<int> ids, Vector3 destination)
    {
        unitIds = new int[ids.Count];
        ids.CopyTo(unitIds, 0);
        this.destination = destination;
    }

    public override void Execute()
    {
        for (int i = 0; i < unitIds.Length; i++)
        {
            Unit unit = RTSRegistry.Get<Unit>(unitIds[i]);
            if (unit != null) unit.IssueMove(destination);
        }
    }
}

public sealed class AttackCommand : RTSCommand
{
    private readonly int[] unitIds;
    private readonly int targetId;

    public AttackCommand(IList<int> ids, int targetEntityId)
    {
        unitIds = new int[ids.Count];
        ids.CopyTo(unitIds, 0);
        targetId = targetEntityId;
    }

    public override void Execute()
    {
        RTSEntity targetEntity = RTSRegistry.Get(targetId);
        if (targetEntity == null) return;

        Targetable target = targetEntity.GetComponent<Targetable>();
        if (target == null) target = targetEntity.GetComponentInChildren<Targetable>();
        if (target == null) return;

        for (int i = 0; i < unitIds.Length; i++)
        {
            Unit unit = RTSRegistry.Get<Unit>(unitIds[i]);
            if (unit == null || !unit.IsEnemy(targetEntity)) continue;
            unit.IssueAttack(target);
        }
    }
}

public sealed class TrainUnitCommand : RTSCommand
{
    private readonly int spawnerId;

    public TrainUnitCommand(int spawnerEntityId)
    {
        spawnerId = spawnerEntityId;
    }

    public override void Execute()
    {
        UnitSpawner spawner = RTSRegistry.Get<RTSEntity>(spawnerId)?.GetComponent<UnitSpawner>();
        if (spawner != null) spawner.RequestUnit();
    }
}

public sealed class PlaceBuildingCommand : RTSCommand
{
    private readonly int buildingConfigId;
    private readonly Vector3 point;

    public PlaceBuildingCommand(int configId, Vector3 worldPoint)
    {
        buildingConfigId = configId;
        point = worldPoint;
    }

    public override void Execute()
    {
        if (LocalPlayer.Instance != null)
        {
            LocalPlayer.Instance.TryPlaceBuilding(buildingConfigId, point);
        }
    }
}

/// <summary>
/// 单机命令队列。后续帧同步时可以按 tick 收集、排序并执行同样的命令。
/// </summary>
public static class RTSCommandBus
{
    private static readonly Queue<RTSCommand> commands = new Queue<RTSCommand>();
    private static bool accepting = true;

    public static void Submit(RTSCommand command)
    {
        if (command == null || !accepting) return;
        commands.Enqueue(command);
    }

    public static void ProcessAll()
    {
        while (commands.Count > 0)
        {
            commands.Dequeue().Execute();
        }
    }

    public static void SetAccepting(bool value)
    {
        accepting = value;
        if (!value) commands.Clear();
    }

    public static void Clear()
    {
        commands.Clear();
        accepting = true;
    }
}
