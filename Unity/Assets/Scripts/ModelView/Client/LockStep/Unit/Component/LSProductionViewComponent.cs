using Lockstep.Math;
using UnityEngine;
using UnityEngine.UI;

namespace ET
{
    /// <summary>生产表现组件：挂在 SpawnerUnit 建筑 View 上。</summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSProductionViewComponent : Entity, IAwake, IUpdate, ILSRollback, IDestroy
    {
        public GameObject CountDownCanvas;
        public Image TimerImage;
        public Text RemainingUnitsText;
        public GameObject GatherPoint;

        public int QueueCount;
        public int TimerFrame;
        public int ProduceIntervalFrame;
        public int ProduceConfigId;
        public LVector3 GatherPointPos;
    }
}
