using System;
using UnityEngine;

public enum RTSFaction
{
    Player,
    Enemy
}

public enum RTSEntityKind
{
    Unit,
    Building,
    Base,
    Projectile
}

/// <summary>
/// 所有可参与玩法的实体都有稳定的运行期 Id 和阵营。
/// 帧同步阶段可以把这些 Id 作为命令参数，替换当前的引用传递。
/// </summary>
public class RTSEntity : MonoBehaviour
{
    [SerializeField] private int entityId = 0;
    [SerializeField] private RTSFaction faction = RTSFaction.Player;
    [SerializeField] private RTSEntityKind kind = RTSEntityKind.Unit;

    public int EntityId { get { return entityId; } }
    public RTSFaction Faction { get { return faction; } }
    public RTSEntityKind Kind { get { return kind; } }

    public static event Action<RTSEntity> Spawned;
    public static event Action<RTSEntity> Despawned;

    protected virtual void Awake()
    {
        if (entityId <= 0)
        {
            entityId = RTSRegistry.NextEntityId();
        }

        RTSRegistry.Register(this);
        Spawned?.Invoke(this);
    }

    protected virtual void OnDestroy()
    {
        Despawned?.Invoke(this);
        RTSRegistry.Unregister(entityId);
    }

    public bool IsEnemy(RTSEntity other)
    {
        return other != null && other.Faction != faction;
    }

    public void SetFaction(RTSFaction newFaction)
    {
        faction = newFaction;
    }
}
