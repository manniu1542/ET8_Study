using System.Collections.Generic;
using Lockstep.Math;

namespace ET
{
    /// <summary>
    /// A* 寻路组件。作为 MapComponent 的子组件使用。
    /// 字段保存在 Model，所有业务方法由 AStarPathComponentSystem 的静态扩展方法实现。
    /// </summary>
    [EnableMethod]
    [ComponentOf(typeof(LSMapComponent))]
    public partial class AStarPathComponent : LSEntity, IAwake, IDestroy
    {
       
        public const int StraightCost = 1000;
        public const int DiagonalCost = 1414;

        public  LVector2Int[] NeighborOffsets =
        {
            new LVector2Int(-1, -1), new LVector2Int(0, -1), new LVector2Int(1, -1),
            new LVector2Int(-1, 0), new LVector2Int(1, 0),
            new LVector2Int(-1, 1), new LVector2Int(0, 1), new LVector2Int(1, 1),
        };

        public int mapW;
        public int mapH;
        public AStarNode[,] nodes;
        public List<AStarNode> openList = new List<AStarNode>();
        public List<AStarNode> closeList = new List<AStarNode>();
        public HashSet<LVector2Int> hsBlocked = new HashSet<LVector2Int>();

        public int Width => this.mapW;

        public int Height => this.mapH;

        public bool IsInitialized => this.nodes != null;

       
    }
}