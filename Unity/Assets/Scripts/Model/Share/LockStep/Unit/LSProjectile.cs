using MemoryPack;

namespace ET
{
    /// <summary>子弹：继承 LSUnit，挂子弹组件，复用基类碰撞做命中。</summary>
    [ChildOf(typeof(LSUnitComponent))]
    [MemoryPackable]
    public partial class LSProjectile : LSEntity, IAwake, ISerializeToEntity
    {
    }
}
