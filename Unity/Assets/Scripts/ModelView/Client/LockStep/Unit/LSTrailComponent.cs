using UnityEngine;

namespace ET
{
    /// <summary>子弹轨迹视图组件：朝向速度方向。</summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSTrailComponent : Entity, IAwake<Transform>, IUpdate, ILSRollback
    {
        public Transform TrailTransform;
    }
}
