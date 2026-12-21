using UnityEngine;

namespace ET
{
    /// <summary>子弹表现组件：对逻辑抛物线位置做插值跟随。</summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSProjectileViewComponent : Entity, IAwake<Transform>, IUpdate, ILSRollback
    {
        public Transform Transform;
        public Vector3 Position;
        public Quaternion Rotation;
        public float totalTime;
        public float t;
    }
}
