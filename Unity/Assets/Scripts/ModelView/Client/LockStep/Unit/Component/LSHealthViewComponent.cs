using UnityEngine;
using UnityEngine.UI;

namespace ET
{
    /// <summary>血条视图组件：挂在建筑/士兵 View 上。</summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSHealthViewComponent : Entity, IAwake<Transform>, ILSRollback
    {
        public Image FillTransform;
    }
}
