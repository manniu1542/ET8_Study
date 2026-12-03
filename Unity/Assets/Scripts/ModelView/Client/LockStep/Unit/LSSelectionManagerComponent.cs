using System.Collections.Generic;

namespace ET
{
    /// <summary>
    /// 选择管理器：挂 Room 下，纯客户端，不进快照。
    /// 对标单机 SelectionManager.cs。
    /// </summary>
    [ComponentOf(typeof(Room))]
    public class LSSelectionManagerComponent : Entity, IAwake, IUpdate, IDestroy
    {
        public readonly HashSet<long> SelectedUnitIds = new();
        public int CurrentSelectType { get; set; }

        /// <summary>框选起点屏幕坐标与选框 RectTransform 由外部注入。</summary>
        public UnityEngine.Vector2 BoxStartPos;
        public UnityEngine.RectTransform SelectionBox;
        public UnityEngine.LayerMask SelectionMask;
        public UnityEngine.LayerMask CommandMask;
    }
}
