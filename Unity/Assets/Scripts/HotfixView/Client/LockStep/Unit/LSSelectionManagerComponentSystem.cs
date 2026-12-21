using System.Collections.Generic;
using Lockstep.Math;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ET.Client
{
    /// <summary>
    /// RTS 选择管理器系统（纯客户端）：
    /// 1. 左键点击己方士兵或建筑；Shift/框选只多选己方士兵；
    /// 2. 点击空地、Shift+点击已选单位或 Esc 取消本次多选；
    /// 3. 单选己方单位作为指挥对象，单选其他方单位作为攻击目标；
    /// 4. 右键提交移动/攻击指令，X 键提交停止指令，输入统一走 LSOperaViewComponent；
    /// 5. 移动/攻击/停止只使用当前选中的士兵 Id，建筑不会被卷入指挥。
    /// </summary>
    [EntitySystemOf(typeof(LSSelectionManagerViewComponent))]
    [FriendOf(typeof(LSSelectionManagerViewComponent))]
    [FriendOfAttribute(typeof(ET.Client.BSceneRegistryViewComponent))]
    public static partial class LSSelectionManagerViewComponentSystem
    {
        /// <summary>创建点击标记与框选 UI；未注入 LayerMask 时给出可用默认值。</summary>
        [EntitySystem]
        private static void Awake(this LSSelectionManagerViewComponent self)
        {
            var bscene = self.Room().GetComponent<BSceneRegistryViewComponent>();
         
            GamePoolViewComponent gamePool = self.Room().GetComponent<GamePoolViewComponent>();
            
            self.scrClickMarker = gamePool.CreateNewObject("ClickMarker", bscene.Gameplay).GetComponent<ClickMarker>();
            self.scrClickMarker.Init();
            self.SelectionBox = gamePool.CreateNewObject("SelectionBoxCanvas", bscene.Gameplay)
                    .transform.Find("SelectBox").GetComponent<RectTransform>();

            // LayerMask 默认值 0 表示不检测任何层，此处补齐工程里的常用层。
            if (self.SelectionMask == 0)
            {
                self.SelectionMask = LayerMask.GetMask("Default", "Unit", "Building");
            }

            if (self.CommandMask == 0)
            {
                self.CommandMask = LayerMask.GetMask("Default", "Unit", "Building", "Ground", "World");
            }
        }

        /// <summary>房间销毁时清空多选集合和当前攻击目标。</summary>
        [EntitySystem]
        private static void Destroy(this LSSelectionManagerViewComponent self)
        {
            self.SelectedUnitIds.Clear();
            self.SelectedTargetId = 0;
        }

        /// <summary>每帧读取鼠标/键盘：左键点选与框选、右键下令、Esc 取消选择。</summary>
        [EntitySystem]
        private static void Update(this LSSelectionManagerViewComponent self)
        {
            if (Keyboard.current != null)
            {
                if (Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    self.DeselectAll();
                }

                if (Keyboard.current.xKey.wasPressedThisFrame)
                {
                    self.SubmitStopCommand();
                }
            }

            if (Mouse.current == null)
            {
                return;
            }

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                self.BoxStartPos = Mouse.current.position.ReadValue();
                if (self.SelectionBox != null)
                {
                    self.SelectionBox.gameObject.SetActive(true);
                }

                self.TrySelectAtPointer();
            }

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                self.ReleaseSelectionBox();
            }

            if (Mouse.current.leftButton.isPressed)
            {
                self.UpdateSelectionBox();
            }

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                self.IssueCommandAtPointer();
            }
        }

        /// <summary>
        /// 左键按下时的点选逻辑：
        /// 己方单位 -> 单选或 Shift 多选；其他方单位 -> 作为攻击目标；空地 -> 取消本次选择。
        /// </summary>
        private static void TrySelectAtPointer(this LSSelectionManagerViewComponent self)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, self.SelectionMask))
            {
                // 点击空地：取消本次多选（按住 Shift 时保留）。
                if (!IsShiftPressed())
                {
                    self.DeselectAll();
                }

                return;
            }

            // 命中碰撞体后先取 Mono 桥接脚本，再通过其 Id 反查 LSUnitView 和可选组件。
            LSSelectableViewComponent selectableView = self.GetSelectableAtCollider(hit.collider, out LSUnitView view);
            if (selectableView == null || view == null)
            {
                if (!IsShiftPressed())
                {
                    self.DeselectAll();
                }

                return;
            }

            LSUnit unit = view.GetUnit();
            if (unit == null || unit.Type == LSUnitType.Bullet)
            {
                return;
            }

            long unitId = selectableView.UnitId;

            if (self.IsLocalUnit(unit))
            {
                bool shiftPressed = IsShiftPressed();

                // 唯一选中的己方生产建筑再次左键点击：提交一次生产命令并保持选中。
                if (!shiftPressed
                    && self.TryGetSelectedProducibleBuilding(selectableView, unit, out LSSpawnerUnitComponent production, out BuildConfig buildConfig))
                {
                    LSOperaViewComponent produceOpera = self.Room().GetComponent<LSOperaViewComponent>();
                    LSTransformComponent transform = unit.GetComponent<LSTransformComponent>();
                    if (produceOpera != null && transform != null)
                    {
                        produceOpera.SubmitProduceUnitCMD(unitId, buildConfig.SpawnerUnit, transform.Position, production.GatherPoint);
                        return;
                    }
                }

                if (shiftPressed)
                {
                    // Shift + 点击已选中的士兵：从多选集合中移除。
                    if (self.SelectedUnitIds.Contains(unitId))
                    {
                        self.SelectedUnitIds.Remove(unitId);
                        selectableView.Deselect();
                        return;
                    }

                    // Shift 多选只允许士兵，建筑只能单选。
                    if (unit.Type != LSUnitType.Soloder
                        || (self.SelectedUnitIds.Count > 0 && self.CurrentSelectType != LSUnitType.Soloder))
                    {
                        return;
                    }
                }
                else
                {
                    // 不带 Shift 点击己方单位：士兵或建筑都可以单选，替换上一次选择。
                    self.DeselectAll();
                }

                self.SelectedUnitIds.Add(unitId);
                selectableView.Select();
                self.CurrentSelectType = shiftPressed ? LSUnitType.Soloder : selectableView.Type;
                return;
            }

            // 点击其他方单位：只作为目标选中，不加入己方指挥队列，也不清掉已选中的己方单位。
            if (IsShiftPressed())
            {
                return;
            }

            self.SetTarget(unitId, selectableView);
        }

        /// <summary>
        /// 左键抬起时结束框选：只有真正拖动过才处理，并且只框选当前客户端的 LSUnitView。
        /// </summary>
        private static void ReleaseSelectionBox(this LSSelectionManagerViewComponent self)
        {
            if (self.SelectionBox != null)
            {
                self.SelectionBox.gameObject.SetActive(false);
                if (self.SelectionBox.sizeDelta.magnitude == 0)
                {
                    return;
                }
            }

            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            LSUnitViewComponent viewComponent = self.Room().GetComponent<LSUnitViewComponent>();
            if (viewComponent == null)
            {
                return;
            }

            Vector2 min = Vector2.zero;
            Vector2 max = Vector2.zero;
            if (self.SelectionBox != null)
            {
                min = self.SelectionBox.anchoredPosition - (self.SelectionBox.sizeDelta / 2f);
                max = self.SelectionBox.anchoredPosition + (self.SelectionBox.sizeDelta / 2f);
            }

            // 不带 Shift 的框选替换旧选择；带 Shift 时只在已有选择全是士兵的情况下追加。
            // 建筑是单选对象，不能被框选，也不能和框选出的士兵混在同一个多选集合里。
            if (!IsShiftPressed()
                || (self.SelectedUnitIds.Count > 0 && self.CurrentSelectType != LSUnitType.Soloder))
            {
                self.DeselectAll();
            }

            foreach (long id in viewComponent.Children.Keys)
            {
                LSUnitView view = viewComponent.GetChild<LSUnitView>(id);
                if (view == null)
                {
                    continue;
                }

                LSUnit unit = view.GetUnit();
                // 框选属于多选：只框选当前客户端的己方士兵，建筑与子弹都跳过。
                if (unit == null || unit.Type != LSUnitType.Soloder || !self.IsLocalUnit(unit))
                {
                    continue;
                }

                if (self.SelectedUnitIds.Contains(id))
                {
                    continue;
                }

                Vector3 screenPos = cam.WorldToScreenPoint(view.Transform.position);
                if (screenPos.x > min.x && screenPos.x < max.x && screenPos.y > min.y && screenPos.y < max.y)
                {
                    LSSelectableViewComponent selectableView = view.GetComponent<LSSelectableViewComponent>();
                    if (selectableView == null)
                    {
                        continue;
                    }

                    self.SelectedUnitIds.Add(id);
                    selectableView.Select();
                    self.CurrentSelectType = LSUnitType.Soloder;
                }
            }
        }

        /// <summary>根据鼠标拖动距离实时更新框选 RectTransform 的大小和位置。</summary>
        private static void UpdateSelectionBox(this LSSelectionManagerViewComponent self)
        {
            if (self.SelectionBox == null)
            {
                return;
            }

            Vector2 mousePos = Mouse.current.position.ReadValue();
            float width = mousePos.x - self.BoxStartPos.x;
            float height = mousePos.y - self.BoxStartPos.y;
            self.SelectionBox.sizeDelta = new Vector2(Mathf.Abs(width), Mathf.Abs(height));
            self.SelectionBox.anchoredPosition = self.BoxStartPos + new Vector2(width / 2f, height / 2f);
        }

        /// <summary>
        /// 右键下令：命中敌方单位时提交 Attack，否则提交 Move。
        /// 指令只包含当前选中的己方士兵 Id，由 LSOperaViewComponent 写入帧同步输入通道。
        /// </summary>
        private static void IssueCommandAtPointer(this LSSelectionManagerViewComponent self)
        {
            if (self.SelectedUnitIds.Count == 0)
            {
                return;
            }

            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, self.CommandMask))
            {
                return;
            }

            LSOperaViewComponent opera = self.Room().GetComponent<LSOperaViewComponent>();
            if (opera == null)
            {
                // 回放模式不创建操作组件，不产生输入。
                return;
            }

            LSSelectableViewComponent hitSelectable = self.GetSelectableAtCollider(hit.collider, out LSUnitView hitView);
            LSUnit hitUnit = hitView?.GetUnit();

            // 唯一选中的己方生产建筑右键点击：取消一次生产，不再走移动/攻击。
            if (self.TryGetSelectedProducibleBuilding(hitSelectable, hitUnit, out _, out _))
            {
                opera.SubmitCancelProductionCMD(hitSelectable.UnitId);
                return;
            }

            long[] unitIds = self.GetSelectedSoldierIds();
            if (unitIds.Length == 0)
            {
                return;
            }

            bool enemyHit = hitSelectable != null && hitUnit != null
                            && hitUnit.Type != LSUnitType.Bullet && !self.IsLocalUnit(hitUnit);
            if (enemyHit)
            {
                self.SetTarget(hitSelectable.UnitId, hitSelectable);
            }

            // 右键敌方单位才攻击；右键地面或其他单位时清除旧目标并移动。
            LSUnitView targetView = enemyHit ? self.GetTargetView() : null;
            if (targetView != null)
            {
                opera.SubmitAttackCMD(unitIds, targetView.Id);
                return;
            }

            self.ClearTarget();

            // Move 指令使用世界坐标，不传格子坐标。
            opera.SubmitMoveCMD(unitIds, hit.point.ToLVector3());
        }

        /// <summary>提交停止指令：只停止当前选中的己方士兵，并清除旧攻击目标。</summary>
        private static void SubmitStopCommand(this LSSelectionManagerViewComponent self)
        {
            long[] unitIds = self.GetSelectedSoldierIds();
            if (unitIds.Length == 0)
            {
                return;
            }

            LSOperaViewComponent opera = self.Room().GetComponent<LSOperaViewComponent>();
            if (opera == null)
            {
                // 回放模式不创建操作组件，不产生输入。
                return;
            }

            opera.SubmitStopCMD(unitIds);
            self.ClearTarget();
        }

        /// <summary>
        /// 从当前选中集合中筛选出存活的己方士兵 Id。
        /// 单选建筑时集合里只有建筑 Id，不会把建筑作为移动/攻击/停止的操控对象。
        /// </summary>
        private static long[] GetSelectedSoldierIds(this LSSelectionManagerViewComponent self)
        {
            LSUnitViewComponent viewComponent = self.Room().GetComponent<LSUnitViewComponent>();
            if (viewComponent == null)
            {
                return new long[0];
            }

            List<long> soldierIds = new List<long>(self.SelectedUnitIds.Count);
            foreach (long id in self.SelectedUnitIds)
            {
                LSUnit unit = viewComponent.GetChild<LSUnitView>(id)?.GetUnit();
                if (unit != null && unit.Type == LSUnitType.Soloder && self.IsLocalUnit(unit))
                {
                    soldierIds.Add(id);
                }
            }

            return soldierIds.ToArray();
        }

        /// <summary>
        /// 射线命中的碰撞体 -> LSUnitViewIdMono -> LSUnitView -> LSSelectableViewComponent。
        /// 不直接从碰撞体取 ET 组件，避免命中子节点与视图实体挂载点不一致。
        /// </summary>
        private static LSSelectableViewComponent GetSelectableAtCollider(this LSSelectionManagerViewComponent self, Collider collider, out LSUnitView view)
        {
            view = null;
            if (collider == null)
            {
                return null;
            }

            LSUnitViewIdMono idMono = collider.GetComponentInParent<LSUnitViewIdMono>();
            if (idMono == null)
            {
                return null;
            }

            LSUnitViewComponent viewComponent = self.Room().GetComponent<LSUnitViewComponent>();
            view = viewComponent?.GetChild<LSUnitView>(idMono.UnitViewId);
            return view?.GetComponent<LSSelectableViewComponent>();
        }

        /// <summary>把某个其他方单位设为当前攻击目标，并更新其选中光圈。</summary>
        private static void SetTarget(this LSSelectionManagerViewComponent self, long unitId, LSSelectableViewComponent selectableView)
        {
            self.ClearTarget();
            self.SelectedTargetId = unitId;
            selectableView.MarkTarget();
        }

        /// <summary>清除当前攻击目标，包括目标单位上的选中光圈。</summary>
        public static void ClearTarget(this LSSelectionManagerViewComponent self)
        {
            if (self.SelectedTargetId == 0)
            {
                return;
            }

            LSUnitView targetView = self.GetTargetView();
            targetView?.GetComponent<LSSelectableViewComponent>()?.ClearTarget();
            self.SelectedTargetId = 0;
        }

        /// <summary>获取当前目标仍然存在的单位 View；目标已销毁时返回 null。</summary>
        private static LSUnitView GetTargetView(this LSSelectionManagerViewComponent self)
        {
            if (self.SelectedTargetId == 0)
            {
                return null;
            }

            return self.Room().GetComponent<LSUnitViewComponent>()?.GetChild<LSUnitView>(self.SelectedTargetId);
        }

        /// <summary>读取本机玩家 Id，优先取帧同步输入组件，其次取根场景的 PlayerComponent。</summary>
        private static long? GetLocalPlayerId(this LSSelectionManagerViewComponent self)
        {
            Room room = self.Room();
            LSClientUpdater updater = room.GetComponent<LSClientUpdater>();
            if (updater != null)
            {
                return updater.MyId;
            }

            return room.Root()?.GetComponent<PlayerComponent>()?.MyId;
        }

        /// <summary>判断单位是否属于当前客户端，即是否为己方单位。</summary>
        private static bool IsLocalUnit(this LSSelectionManagerViewComponent self, LSUnit unit)
        {
            if (unit == null || unit.IsDead)
            {
                return false;
            }

            long? localPlayerId = self.GetLocalPlayerId();
            return localPlayerId.HasValue && unit.TeamId == localPlayerId.Value;
        }

        /// <summary>读取 Shift 键状态。</summary>
        private static bool IsShiftPressed()
        {
            return Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
        }

        /// <summary>
        /// 判定点击目标是否为"唯一选中、已选中、己方、带生产组件的建筑"。
        /// 满足时才允许左键生产 / 右键取消，避免影响普通单位的移动与攻击指令。
        /// </summary>
        private static bool TryGetSelectedProducibleBuilding(
            this LSSelectionManagerViewComponent self, LSSelectableViewComponent selectableView, LSUnit unit,
            out LSSpawnerUnitComponent spawnerUnit, out BuildConfig config)
        {
            spawnerUnit = null;
            config = null;
            if (selectableView == null || !selectableView.IsSelected)
            {
                return false;
            }

            long unitId = selectableView.UnitId;
            if (self.SelectedUnitIds.Count != 1 || !self.SelectedUnitIds.Contains(unitId))
            {
                return false;
            }

            if (unit == null || unit.IsDead || unit.Type != LSUnitType.Build || !self.IsLocalUnit(unit))
            {
                return false;
            }

            spawnerUnit = unit.GetComponent<LSSpawnerUnitComponent>();
            if (spawnerUnit == null || !BuildConfigCategory.Instance.Contain(unit.ConfigId))
            {
                spawnerUnit = null;
                return false;
            }

            config = BuildConfigCategory.Instance.Get(unit.ConfigId);
            return true;
        }

        /// <summary>
        /// 取消本次多选：清掉所有己方单位的选中状态以及当前攻击目标。
        /// </summary>
        public static void DeselectAll(this LSSelectionManagerViewComponent self)
        {
            LSUnitViewComponent viewComponent = self.Room().GetComponent<LSUnitViewComponent>();
            if (viewComponent != null)
            {
                foreach (long id in self.SelectedUnitIds)
                {
                    viewComponent.GetChild<LSUnitView>(id)?.GetComponent<LSSelectableViewComponent>()?.Deselect();
                }
            }

            self.SelectedUnitIds.Clear();
            self.CurrentSelectType = LSUnitType.Build;
            self.ClearTarget();
        }
    }
}
