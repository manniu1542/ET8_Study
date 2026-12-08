using UnityEngine;

namespace ET
{
    [ComponentOf(typeof(LSUnitView))]
    public class LSMoveViewComponent : Entity, IAwake<Transform>, IUpdate, ILSRollback
    {
        public Transform Transform;
        public Vector3 Position;
        public Quaternion Rotation;
        public float totalTime;
        public float t;
    }
}
