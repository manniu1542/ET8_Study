using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>移动组件：挂在 LSArmyUnit 上。</summary>
     [ComponentOf()]
    [MemoryPackable]
    public partial class LSMoveComponent : LSEntity, IAwake, ISerializeToEntity
    {
        public LFloat MoveSpeed { get; set; }
        public LVector3 TargetPosition { get; set; }
        public bool HasTarget { get; set; }
        public bool IsMoving { get; set; }

        /// <summary>寻路路径（定点格坐标）</summary>
        public LVector2Int[] Path { get; set; }
        public int PathIndex { get; set; }
    }
}
