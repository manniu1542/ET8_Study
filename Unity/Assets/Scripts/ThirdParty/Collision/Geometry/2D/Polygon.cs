using MemoryPack;

namespace Lockstep.Collision
{
    [MemoryPackable]
    [System.Serializable]
    public partial class Polygon:BaseShape
    {
               
        /// <summary>
        /// Collision Type
        /// </summary>
        public override EColType ColType{get { return EColType.Polygon;}}
    }
}