using System.Collections.Generic;
using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>移动组件：挂在可移动的 LSUnit 上。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSMoveComponent : LSEntity, IAwake, ISerializeToEntity,IDestroy
    {
        public LFloat MoveSpeed { get; set; }
        /// <summary>最终目标；Path 为空时按该点直移（战斗追击用）</summary>
        public LVector3 TargetPosition { get; set; }
        public bool HasTarget { get; set; }
        public bool IsMoving { get; set; }

        /// <summary>寻路路径（世界坐标路点）</summary>
        public List<LVector3> Path { get; set; }
        public int PathIndex { get; set; }
    }
}
