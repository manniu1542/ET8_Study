using UnityEngine;

namespace ET
{
    /// <summary>
    /// 可点击组件：挂在建筑/士兵 View 上（子弹不挂）。
    /// 对标单机 Selectable.cs，只允许己方选中。
    /// </summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSSelectableComponent : Entity, IAwake<int>, ILSRollback, IDestroy
    {
        public enum SelectType
        {
            Unit = 0,
            Building = 1,
        }

        public SelectType Type { get; set; }
        public bool IsSelected { get; set; }
        public GameObject SelectMark;

        /// <summary>所属逻辑实体 Id，用于命令生成。</summary>
        public long UnitId { get; set; }
    }
}
