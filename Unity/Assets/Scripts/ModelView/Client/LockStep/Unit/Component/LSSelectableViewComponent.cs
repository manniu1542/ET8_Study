using UnityEngine;

namespace ET
{
    /// <summary>
    /// 可点击组件：挂在建筑/士兵 View 上（子弹不挂）。
    /// IsSelected 表示作为己方指挥对象被选中，IsTarget 表示作为攻击目标被选中。
    /// 对标单机 Selectable.cs。
    /// </summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSSelectableViewComponent : Entity, IAwake, ILSRollback, IDestroy
    {
        /// <summary>单位类型（建筑 / 士兵 / 子弹）。</summary>
        public LSUnitType Type { get; set; }

        /// <summary>是否被当作己方单位选中。</summary>
        public bool IsSelected { get; set; }

        /// <summary>是否被当作其他方的攻击目标选中。</summary>
        public bool IsTarget { get; set; }

        /// <summary>场景中的选中光圈对象。</summary>
        public GameObject SelectMark;

        /// <summary>所属逻辑实体 Id，用于命令生成。</summary>
        public long UnitId { get; set; }
    }
}
