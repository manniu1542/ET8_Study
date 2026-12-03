// using System.Collections.Generic;
// using Lockstep.Math;
// using UnityEngine;
// using UnityEngine.InputSystem;
//
// namespace ET.Client
// {
//     [EntitySystemOf(typeof(LSSelectionManagerComponent))]
//     [FriendOf(typeof(LSSelectionManagerComponent))]
//     public static partial class LSSelectionManagerComponentSystem
//     {
//         [EntitySystem]
//         private static void Awake(this LSSelectionManagerComponent self)
//         {
//         }
//
//         [EntitySystem]
//         private static void Destroy(this LSSelectionManagerComponent self)
//         {
//             self.SelectedUnitIds.Clear();
//         }
//
//         [EntitySystem]
//         private static void Update(this LSSelectionManagerComponent self)
//         {
//             if (Mouse.current == null)
//             {
//                 return;
//             }
//
//             if (Mouse.current.leftButton.wasPressedThisFrame)
//             {
//                 if (!Keyboard.current.shiftKey.isPressed)
//                 {
//                     self.DeselectAll();
//                 }
//                 self.BoxStartPos = Mouse.current.position.ReadValue();
//                 if (self.SelectionBox != null)
//                 {
//                     self.SelectionBox.gameObject.SetActive(true);
//                 }
//                 self.TrySelectAtPointer();
//             }
//
//             if (Mouse.current.leftButton.wasReleasedThisFrame)
//             {
//                 self.ReleaseSelectionBox();
//             }
//
//             if (Mouse.current.leftButton.isPressed)
//             {
//                 self.UpdateSelectionBox();
//             }
//
//             if (Mouse.current.rightButton.wasPressedThisFrame)
//             {
//                 self.IssueCommandAtPointer();
//             }
//         }
//
//         private static void TrySelectAtPointer(this LSSelectionManagerComponent self)
//         {
//             Camera cam = Camera.main;
//             if (cam == null)
//             {
//                 return;
//             }
//             Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
//             if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, self.SelectionMask))
//             {
//                 return;
//             }
//             LSSelectableComponent selectable = hit.collider.GetComponentInParent<LSSelectableComponent>();
//             if (selectable == null)
//             {
//                 return;
//             }
//             LSUnitView view = selectable.GetParent<LSUnitView>();
//             LSUnit unit = view?.GetUnit();
//             if (unit == null || unit.Faction != 0)
//             {
//                 return;
//             }
//
//             bool shift = Keyboard.current.shiftKey.isPressed;
//             if (shift && self.SelectedUnitIds.Contains(selectable.UnitId))
//             {
//                 self.SelectedUnitIds.Remove(selectable.UnitId);
//                 selectable.Deselect();
//                 return;
//             }
//             if (shift && (int)selectable.Type != self.CurrentSelectType)
//             {
//                 return;
//             }
//
//             self.SelectedUnitIds.Add(selectable.UnitId);
//             selectable.Select();
//             self.CurrentSelectType = (int)selectable.Type;
//         }
//
//         private static void ReleaseSelectionBox(this LSSelectionManagerComponent self)
//         {
//             if (self.SelectionBox != null)
//             {
//                 self.SelectionBox.gameObject.SetActive(false);
//                 if (self.SelectionBox.sizeDelta.magnitude == 0)
//                 {
//                     return;
//                 }
//             }
//             if (self.CurrentSelectType != (int)LSSelectableComponent.SelectType.Unit)
//             {
//                 return;
//             }
//
//             Vector2 min = Vector2.zero;
//             Vector2 max = Vector2.zero;
//             if (self.SelectionBox != null)
//             {
//                 min = self.SelectionBox.anchoredPosition - (self.SelectionBox.sizeDelta / 2f);
//                 max = self.SelectionBox.anchoredPosition + (self.SelectionBox.sizeDelta / 2f);
//             }
//
//             Camera cam = Camera.main;
//             if (cam == null)
//             {
//                 return;
//             }
//             LSUnitViewComponent viewComponent = self.Room().GetComponent<LSUnitViewComponent>();
//             if (viewComponent == null)
//             {
//                 return;
//             }
//
//             foreach (long id in viewComponent.Children.Keys)
//             {
//                 LSArmyUnitView view = viewComponent.GetChild<LSArmyUnitView>(id);
//                 if (view == null)
//                 {
//                     continue;
//                 }
//                 LSUnit unit = view.GetUnit();
//                 if (unit == null || unit.Faction != 0 || self.SelectedUnitIds.Contains(id))
//                 {
//                     continue;
//                 }
//                 Vector3 screenPos = cam.WorldToScreenPoint(view.Transform.position);
//                 if (screenPos.x > min.x && screenPos.x < max.x && screenPos.y > min.y && screenPos.y < max.y)
//                 {
//                     LSSelectableComponent selectable = view.GetComponent<LSSelectableComponent>();
//                     self.SelectedUnitIds.Add(id);
//                     selectable?.Select();
//                 }
//             }
//         }
//
//         private static void UpdateSelectionBox(this LSSelectionManagerComponent self)
//         {
//             if (self.SelectionBox == null)
//             {
//                 return;
//             }
//             Vector2 mousePos = Mouse.current.position.ReadValue();
//             float width = mousePos.x - self.BoxStartPos.x;
//             float height = mousePos.y - self.BoxStartPos.y;
//             self.SelectionBox.sizeDelta = new Vector2(Mathf.Abs(width), Mathf.Abs(height));
//             self.SelectionBox.anchoredPosition = self.BoxStartPos + new Vector2(width / 2f, height / 2f);
//         }
//
//         private static void IssueCommandAtPointer(this LSSelectionManagerComponent self)
//         {
//             if (self.SelectedUnitIds.Count == 0)
//             {
//                 return;
//             }
//             Camera cam = Camera.main;
//             if (cam == null)
//             {
//                 return;
//             }
//
//             Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
//             if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, self.CommandMask))
//             {
//                 return;
//             }
//
//             long[] ids = new long[self.SelectedUnitIds.Count];
//             int idx = 0;
//             foreach (long id in self.SelectedUnitIds)
//             {
//                 ids[idx++] = id;
//             }
//             int[] intIds = new int[ids.Length];
//             for (int i = 0; i < ids.Length; ++i)
//             {
//                 intIds[i] = (int)ids[i];
//             }
//
//             Room room = self.Room();
//             if (room.PlayerIds.Count == 0)
//             {
//                 return;
//             }
//             LSWorld world = room.LSWorld;
//             LSMapComponent map = world.GetComponent<LSMapComponent>();
//             LSPlayer localPlayer = world.GetComponent<LSPlayerComponent>()?.GetChild<LSPlayer>(room.PlayerIds[0]);
//             if (localPlayer == null)
//             {
//                 return;
//             }
//
//             OneInput one = new OneInput();
//             one.UnitIds = intIds;
//             LSSelectableComponent targetSelectable = hit.collider.GetComponentInParent<LSSelectableComponent>();
//             if (targetSelectable != null)
//             {
//                 LSUnitView targetView = targetSelectable.GetParent<LSUnitView>();
//                 LSUnit targetUnit = targetView?.GetUnit();
//                 if (targetUnit != null && targetUnit.Faction != 0)
//                 {
//                     one.CommandType = LSCommandType.Attack;
//                     one.TargetEntityId = (int)targetUnit.Id;
//                 }
//             }
//             if (one.CommandType == LSCommandType.None)
//             {
//                 one.CommandType = LSCommandType.Move;
//                 if (map != null)
//                 {
//                     LVector2Int cell = map.WorldToCell(hit.point.ToLVector3());
//                     one.MoveGridXZ = new LVector2(cell.x, cell.y);
//                 }
//             }
//
//             LSInputComponent inputComp = localPlayer.GetComponent<LSInputComponent>();
//             if (inputComp != null)
//             {
//                 LSInput input = inputComp.LSInput;
//                 input.Add(one);
//                 inputComp.LSInput = input;
//             }
//         }
//
//         public static void DeselectAll(this LSSelectionManagerComponent self)
//         {
//             LSUnitViewComponent viewComponent = self.Room().GetComponent<LSUnitViewComponent>();
//             if (viewComponent != null)
//             {
//                 foreach (long id in self.SelectedUnitIds)
//                 {
//                     LSUnitView view = viewComponent.GetChild<LSUnitView>(id);
//                     view?.GetComponent<LSSelectableComponent>()?.Deselect();
//                 }
//             }
//             self.SelectedUnitIds.Clear();
//         }
//     }
// }
