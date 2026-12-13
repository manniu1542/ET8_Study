using UnityEngine;

/// <summary>
/// 挂在单位模型（或其子节点）上的射线命中桥接脚本。
/// 只保存一个 int 类型的 LSUnitView 实体 Id：
/// 选择管理器命中碰撞体后，先取本脚本，再用 Id 反查 LSUnitView，最后拿到 LSSelectableViewComponent。
/// Id 由 LSSelectableViewComponent 在 Awake 时写入。
/// </summary>
public class LSUnitViewIdMono : MonoBehaviour
{
    [SerializeField] private int unitViewId;

    /// <summary>对应的 LSUnitView 实体 Id（与逻辑单位 Id 一致）。</summary>
    public int UnitViewId => this.unitViewId;

    /// <summary>由 LSSelectableViewComponent 初始化 Id。</summary>
    public void SetUnitViewId(int id)
    {
        this.unitViewId = id;
    }
}
