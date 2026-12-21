using Lockstep.Math;
using MemoryPack;

namespace ET
{
    ///<summary>碰撞体信息</summary>
    [EnableClass]
    [MemoryPackable]
    public partial class CollisionInfo
    {
        ///<summary>类型</summary>
        public int Type;
        ///<summary>子碰撞</summary>
        public bool IsChild;
        ///<summary>子碰撞相对位置</summary>
        public LVector3 Local;
        ///<summary>Box碰撞大小</summary>
        public LVector3 Scale;
        ///<summary>球形碰撞半径</summary>
        public LFloat Radius;
    }
}
