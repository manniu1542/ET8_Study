using UnityEngine;

namespace ET
{
    [ChildOf(typeof(LSPlayerComponentView))]
    public class LSPlayerView: Entity, IAwake<LSPlayer>, IUpdate, ILSRollback
    {

        // public GameObject GameObject { get; set; }
        // public Transform Transform { get; set; }
        private EntityRef<LSPlayer> _Player;

        public LSPlayer Player
        {
            get
            {
                return this._Player;
            }
            set
            {
                this._Player = value;
            }
        }
        // public Vector3 Position;
        // public Quaternion Rotation;
        // public float totalTime;
        // public float t;
        
    }
}