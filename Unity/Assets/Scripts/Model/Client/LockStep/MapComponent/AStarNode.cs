namespace ET
{
    public enum E_Node_Type
    {
        Walk,
        Stop,
    }

    /// <summary>
    /// A* 格子数据。
    /// 坐标约定：x 为列，y 为行。
    /// </summary>
    [EnableClass]
    public class AStarNode
    {
        public int x;
        public int y;

        public int f;
        public int g;
        public int h;

        public AStarNode fater;

        public E_Node_Type type;

        public AStarNode()
        {
        }

        public AStarNode(int x, int y, E_Node_Type type)
        {
            this.x = x;
            this.y = y;
            this.type = type;
        }

        public bool IsComparePos(int x, int y)
        {
            return this.x == x && this.y == y;
        }

        public bool IsComparePos(AStarNode node)
        {
            return node != null && this.x == node.x && this.y == node.y;
        }

        public AStarNode CopyData(AStarNode node)
        {
            if (node == null) return this;

            this.x = node.x;
            this.y = node.y;
            this.type = node.type;
            this.f = node.f;
            this.g = node.g;
            this.h = node.h;
            this.fater = node.fater;
            return this;
        }

        public override string ToString()
        {
            return $"x:{this.x},y:{this.y},type:{this.type}";
        }
    }
}
