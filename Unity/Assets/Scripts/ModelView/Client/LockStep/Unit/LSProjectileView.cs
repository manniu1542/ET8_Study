namespace ET
{
    /// <summary>子弹视图：继承 LSUnitView，挂轨迹组件，不挂可点击。</summary>
    [ChildOf(typeof(LSUnitViewComponent))]
    public class LSProjectileView : LSUnitView, IAwake<UnityEngine.GameObject>, IUpdate, ILSRollback
    {
    }
}
