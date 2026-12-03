namespace ET
{
    /// <summary>士兵视图：继承 LSUnitView，按需挂血条/可点击/动画等视图组件。</summary>
    [ChildOf(typeof(LSUnitViewComponent))]
    public class LSArmyUnitView : LSUnitView, IAwake<UnityEngine.GameObject>, IUpdate, ILSRollback
    {
    }
}
