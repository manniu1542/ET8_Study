using Lockstep.Collision;
using UnityEngine;

namespace ET.Client
{
    /// <summary>可点击组件的创建器：按配置在单位 View 上挂载 LSSelectableViewComponent。</summary>
    [LSUnitComponentView("Selectable")]
    [FriendOfAttribute(typeof(ET.LSUnitView))]
    public class LSSelectableViewComponentCreator : ALSUnitComponentViewCreator<LSSelectableViewComponent>
    {
        /// <summary>在指定的单位 View 上创建可点击组件。</summary>
        public override LSSelectableViewComponent CreateComponent(LSUnitView view)
        {
            
            return view.AddComponent<LSSelectableViewComponent>(true);
        }
    }

    /// <summary>
    /// 可点击组件的视图逻辑：控制选中光圈，并保存与逻辑单位一致的 Id。
    /// 己方选中与敌方目标选中共用同一个光圈，但状态互相独立。
    /// </summary>
    [EntitySystemOf(typeof(LSSelectableViewComponent))]
    [LSEntitySystemOf(typeof(LSSelectableViewComponent))]
    [FriendOf(typeof(LSSelectableViewComponent))]
    [FriendOfAttribute(typeof(ET.LSUnitView))]
    public static partial class LSSelectableViewComponentSystem
    {
        /// <summary>初始化光圈引用、选中状态、单位类型以及逻辑单位 Id。</summary>
        [EntitySystem]
        private static void Awake(this LSSelectableViewComponent self)
        {
            LSUnitView view = self.GetParent<LSUnitView>();
            self.SelectMark = view.scrRC.Get<GameObject>("SelectionSprite");
            LSUnit unit = view?.GetUnit();
            self.IsSelected = false;
            self.IsTarget = false;
            self.Type = unit?.Type ?? LSUnitType.Bullet;

            // 修复：此前 UnitId 从未赋值，选择集合里一直存入 0，命令无法指向正确单位。
            // LSUnitView 是以逻辑单位 Id 作为实体 Id 创建的，两者相等。
            self.UnitId = view.Id;

            // 初始化射线命中用的 Mono 桥接脚本：Prefab 上已挂的都要写入 Id；
            // 没有挂时补一个到根节点，保证 GetComponentInParent 能命中。
            LSUnitViewIdMono[] monoes = view.GameObject.GetComponentsInChildren<LSUnitViewIdMono>(true);
            if (monoes.Length == 0)
            {
                view.GameObject.AddComponent<LSUnitViewIdMono>().SetUnitViewId((int)self.UnitId);
            }
            else
            {
                foreach (LSUnitViewIdMono mono in monoes)
                {
                    mono.SetUnitViewId((int)self.UnitId);
                }
            }
        }

        /// <summary>销毁时释放光圈引用并清空选中/目标状态。</summary>
        [EntitySystem]
        private static void Destroy(this LSSelectableViewComponent self)
        {
            self.SelectMark = null;
            self.IsSelected = false;
            self.IsTarget = false;
        }

        /// <summary>标记为己方选中单位，并显示选中光圈。</summary>
        public static void Select(this LSSelectableViewComponent self)
        {
            if (self.IsSelected)
            {
                return;
            }

            self.IsSelected = true;
            self.UpdateMark();
        }

        /// <summary>取消己方选中；若该单位同时是攻击目标，则保留光圈。</summary>
        public static void Deselect(this LSSelectableViewComponent self)
        {
            if (!self.IsSelected)
            {
                return;
            }

            self.IsSelected = false;
            self.UpdateMark();
        }

        /// <summary>把其他方单位标记为当前攻击目标，并显示选中光圈。</summary>
        public static void MarkTarget(this LSSelectableViewComponent self)
        {
            if (self.IsTarget)
            {
                return;
            }

            self.IsTarget = true;
            self.UpdateMark();
        }

        /// <summary>清除攻击目标标记；若该单位同时被己方选中，则保留光圈。</summary>
        public static void ClearTarget(this LSSelectableViewComponent self)
        {
            if (!self.IsTarget)
            {
                return;
            }

            self.IsTarget = false;
            self.UpdateMark();
        }

        /// <summary>根据两种选中状态统一刷新光圈显示。</summary>
        private static void UpdateMark(this LSSelectableViewComponent self)
        {
            if (self.SelectMark != null)
            {
                self.SelectMark.SetActive(self.IsSelected || self.IsTarget);
            }
        }

        /// <summary>帧同步回滚时清掉所有视图选中状态，避免表现与逻辑不一致。</summary>
        [LSEntitySystem]
        private static void LSRollback(this LSSelectableViewComponent self)
        {
            self.IsSelected = false;
            self.IsTarget = false;
            self.UpdateMark();
        }
    }
}
