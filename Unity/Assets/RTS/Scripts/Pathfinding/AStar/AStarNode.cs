public enum E_Node_Type
{
    //可以走的地方
    Walk,
    //不能走的地方
    Stop,
}
/// <summary>
/// 格子类
/// </summary>
public class AStarNode
{
    //位置信息
    public int x;
    public int y;

    //寻路消耗 （另一个格子到该格子的权重）
    public int f;
    //离起点的距离
    public int g;
    //离终点的距离
    public int h;
    //父对象
    public AStarNode fater;

    //格子类型
    public E_Node_Type type;
    public override string ToString()
    {
        return $"x:{this.x},y:{this.y}";
    }
    public AStarNode()
    {

    }

    public AStarNode(int x, int y, E_Node_Type type)
    {
        this.x = x;
        this.y = y;
        this.type = type;
    }

    public bool IsComaprePos(int x, int y)
    {
        return this.x == x && this.y == y;
    }
    public bool IsComaprePos(AStarNode node)
    {
        return this.x == node.x && this.y == node.y;
    }
    public AStarNode CopyData(AStarNode node)
    {
        this.x = node.x;
        this.y = node.y;
        this.type = node.type;

        this.f = node.f;
        this.g = node.g;
        this.h = node.h;
        this.fater = node.fater;
        return this;
    }
}
