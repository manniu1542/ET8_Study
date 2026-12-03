using UnityEngine;

namespace ET
{
    /// <summary>血条视图组件：挂在建筑/士兵 View 上。</summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSHealthBarComponent : Entity, IAwake<Transform>, IUpdate, ILSRollback
    {
        public Transform FillTransform;
        public float LastRatio = -1f;
    }
}
