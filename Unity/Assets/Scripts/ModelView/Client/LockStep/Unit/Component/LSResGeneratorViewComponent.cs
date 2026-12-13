using UnityEngine;
using UnityEngine.UI;

namespace ET
{
    /// <summary>资源产出表现组件：挂在 ResGenerator 建筑 View 上。</summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSResGeneratorViewComponent : Entity, IAwake, ILSRollback, IDestroy
    {
        public GameObject go;
        public Text txt;
        public ETCancellationToken HideResToken;
    }
}
