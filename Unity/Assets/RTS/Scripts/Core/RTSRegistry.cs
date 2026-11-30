using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 运行期实体注册表。命令层通过 Id 查找实体，为后续帧同步命令序列化做准备。
/// </summary>
public static class RTSRegistry
{
    private static readonly Dictionary<int, RTSEntity> entities = new Dictionary<int, RTSEntity>();
    private static int nextEntityId = 1;

    public static int NextEntityId()
    {
        return nextEntityId++;
    }

    public static void Register(RTSEntity entity)
    {
        if (entity == null || entity.EntityId <= 0) return;

        entities[entity.EntityId] = entity;
        if (entity.EntityId >= nextEntityId)
        {
            nextEntityId = entity.EntityId + 1;
        }
    }

    public static void Unregister(int entityId)
    {
        entities.Remove(entityId);
    }

    public static RTSEntity Get(int entityId)
    {
        RTSEntity entity;
        return entities.TryGetValue(entityId, out entity) ? entity : null;
    }

    public static T Get<T>(int entityId) where T : RTSEntity
    {
        RTSEntity entity = Get(entityId);
        return entity as T;
    }
}
