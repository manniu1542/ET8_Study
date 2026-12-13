using UnityEngine;

namespace ET
{
    /// <summary>集结点视图组件：挂在 Spawner 建筑 View 上。</summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSGatherPointComponent : Entity, IAwake<Transform>
    {
        public Transform GatherPointTransform;
    }
}
