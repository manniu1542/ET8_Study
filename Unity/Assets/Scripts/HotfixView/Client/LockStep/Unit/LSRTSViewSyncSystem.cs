// using System.Collections.Generic;
// using UnityEngine;
//
// namespace ET.Client
// {
//     /// <summary>
//     /// 视图同步：监听 LSUpdateEvent，对比逻辑实体与视图，创建缺失 View、销毁失效 View。
//     /// 资源加载路径按类型区分，后续可替换为配置表。
//     /// </summary>
//     [Event(SceneType.Room)]
//     public class LSRTSViewSyncEventHandler : AEvent<Room, LSUpdateEvent>
//     {
//         protected override async ETTask Run(Room room, LSUpdateEvent args)
//         {
//             if (room.Id > 100)
//             {
//                 return;
//             }
//
//             LSUnitViewComponent viewComponent = room.GetComponent<LSUnitViewComponent>();
//             LSUnitComponent unitComponent = room.LSWorld.GetComponent<LSUnitComponent>();
//             if (viewComponent == null || unitComponent == null)
//             {
//                 return;
//             }
//
//             ResourcesLoaderComponent loader = room.GetComponent<ResourcesLoaderComponent>();
//             if (loader == null)
//             {
//                 return;
//             }
//
//             using var idList = ListComponent<long>.Create();
//             idList.AddRange(unitComponent.Children.Keys);
//             foreach (long id in idList)
//             {
//                 LSUnit unit = unitComponent.GetChild<LSUnit>(id);
//                 if (unit == null)
//                 {
//                     continue;
//                 }
//                 LSUnitView existing = viewComponent.GetChild<LSUnitView>(id);
//                 if (existing != null)
//                 {
//                     continue;
//                 }
//
//                 string prefabPath = PrefabPath(unit);
//                 if (string.IsNullOrEmpty(prefabPath))
//                 {
//                     continue;
//                 }
//                 GameObject prefab = await loader.LoadAssetAsync<GameObject>(prefabPath);
//                 if (prefab == null)
//                 {
//                     continue;
//                 }
//                 TransformComponent transform = unit.GetComponent<TransformComponent>();
//                 Vector3 pos = transform != null ? transform.Position.ToVector3() : Vector3.zero;
//                 GameObject go = Object.Instantiate(prefab, pos, Quaternion.identity);
//
//                 if (unit.ConfigId == LSUnitConfigId.Base
//                     || unit.ConfigId == LSUnitConfigId.Spawner
//                     || unit.ConfigId == LSUnitConfigId.ResourceGenerator)
//                 {
//                     LSBuildingView view = viewComponent.AddChildWithId<LSBuildingView, GameObject>(id, go);
//                     view.AddComponent<LSHealthBarComponent, Transform>(go.transform.Find("HealthBar/Fill"));
//                     LSSelectableComponent selectable = view.AddComponent<LSSelectableComponent, int>(
//                         (int)LSSelectableComponent.SelectType.Building);
//                     selectable.UnitId = id;
//                 }
//                 else if (unit.ConfigId == LSUnitConfigId.Melee || unit.ConfigId == LSUnitConfigId.Ranged)
//                 {
//                     LSArmyUnitView view = viewComponent.AddChildWithId<LSArmyUnitView, GameObject>(id, go);
//                     view.AddComponent<LSHealthBarComponent, Transform>(go.transform.Find("HealthBar/Fill"));
//                     LSSelectableComponent selectable = view.AddComponent<LSSelectableComponent, int>(
//                         (int)LSSelectableComponent.SelectType.Unit);
//                     selectable.UnitId = id;
//                 }
//                 else if (unit.ConfigId == LSUnitConfigId.Projectile)
//                 {
//                     LSProjectileView view = viewComponent.AddChildWithId<LSProjectileView, GameObject>(id, go);
//                     view.AddComponent<LSTrailComponent, Transform>(go.transform);
//                 }
//             }
//
//             // 清理已销毁逻辑实体对应的 View
//             using var viewIds = ListComponent<long>.Create();
//             viewIds.AddRange(viewComponent.Children.Keys);
//             foreach (long id in viewIds)
//             {
//                 LSUnitView view = viewComponent.GetChild<LSUnitView>(id);
//                 if (view == null)
//                 {
//                     continue;
//                 }
//                 LSUnit unit = unitComponent.GetChild<LSUnit>(id);
//                 if (unit == null)
//                 {
//                     view.Dispose();
//                 }
//             }
//         }
//
//         private static string PrefabPath(LSUnit unit)
//         {
//             switch (unit.ConfigId)
//             {
//                 case LSUnitConfigId.Base:
//                 case LSUnitConfigId.Spawner:
//                 case LSUnitConfigId.ResourceGenerator:
//                     return "Assets/Bundles/RTS/Building.prefab";
//                 case LSUnitConfigId.Melee:
//                 case LSUnitConfigId.Ranged:
//                     return "Assets/Bundles/RTS/Unit.prefab";
//                 case LSUnitConfigId.Projectile:
//                     return "Assets/Bundles/RTS/Projectile.prefab";
//                 default:
//                     return null;
//             }
//         }
//     }
// }
