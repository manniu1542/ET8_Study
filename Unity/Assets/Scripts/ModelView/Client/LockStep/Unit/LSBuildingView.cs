namespace ET
{
    /// <summary>建筑视图：继承 LSUnitView，按需挂血条/可点击/集结点等视图组件。</summary>
    [ChildOf(typeof(LSUnitViewComponent))]
    public class LSBuildingView : LSUnitView, IAwake<UnityEngine.GameObject>, IUpdate, ILSRollback
    {
    }
}
