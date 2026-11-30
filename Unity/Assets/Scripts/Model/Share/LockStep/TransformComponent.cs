using Lockstep.Math;
using MemoryPack;

namespace ET
{
    ///<summary>帧同步世界中的定点数 Transform</summary>
    [MemoryPackable]
    public partial class TransformComponent : LSEntity, IAwake, ISerializeToEntity
    {
        public LVector3 Position { get; set; }

        public LQuaternion Rotation { get; set; }

        public LVector3 forward => this.Rotation * LVector3.forward;

        public LVector3 up => this.Rotation * LVector3.up;

        public LVector3 down => this.Rotation * LVector3.down;

        public LVector3 right => this.Rotation * LVector3.right;

        public LVector3 left => this.Rotation * LVector3.left;
    }
}
