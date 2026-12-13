using System.Collections.Generic;

namespace ET
{
    /// <summary>
    /// 选择管理器：挂 Room 下，纯客户端，不进快照。
    /// 维护己方多选集合、当前单位类型以及被当作攻击目标的敌方单位。
    /// 对标单机 SelectionManager.cs。
    /// </summary>
    [ComponentOf(typeof(Room))]
    public class LSSelectionManagerViewComponent : Entity, IAwake, IUpdate, IDestroy
    {
        /// <summary>右键地面点击标记（由 ClickMarker 自行控制显示）。</summary>
        public ClickMarker scrClickMarker;

        /// <summary>当前选中的己方单位 Id 集合（可多选）。</summary>
        public readonly HashSet<long> SelectedUnitIds = new();

        /// <summary>Shift 多选时使用的单位类型，避免建筑与士兵混选。</summary>
        public LSUnitType CurrentSelectType { get; set; }

        /// <summary>当前被当作目标选中的其他方单位 Id；0 表示没有目标。</summary>
        public long SelectedTargetId { get; set; }

        /// <summary>框选起点屏幕坐标与选框 RectTransform 由外部注入。</summary>
        public UnityEngine.Vector2 BoxStartPos;
        public UnityEngine.RectTransform SelectionBox;

        /// <summary>左键点选/框选使用的射线层；为 0 时系统会初始化为默认层。</summary>
        public UnityEngine.LayerMask SelectionMask;

        /// <summary>右键下令使用的射线层；为 0 时系统会初始化为默认层。</summary>
        public UnityEngine.LayerMask CommandMask;
    }
}
