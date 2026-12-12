using Lockstep.Math;
using MemoryPack;
using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
    ///<summary>帧同步世界中的定点数 Transform</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSTransformComponent : LSEntity, IAwake, ISerializeToEntity,IDestroy
    {
        public LVector3 Position { get; set; }

        public LQuaternion Rotation { get; set; }

        public LFloat HeightHalf { get; set; }
    
        [MemoryPackIgnore]
        [BsonIgnore]
        public LVector3 forward => this.Rotation * LVector3.forward;
        [MemoryPackIgnore]
        [BsonIgnore]
        public LVector3 up => this.Rotation * LVector3.up;
       [MemoryPackIgnore]
        [BsonIgnore]
        public LVector3 down => this.Rotation * LVector3.down;
        [MemoryPackIgnore]
        [BsonIgnore]
        public LVector3 right => this.Rotation * LVector3.right;
       [MemoryPackIgnore]
        [BsonIgnore]
        public LVector3 left => this.Rotation * LVector3.left;
    }
}
