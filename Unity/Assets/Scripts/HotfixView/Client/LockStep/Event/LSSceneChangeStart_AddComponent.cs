using Lockstep.Math;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ET.Client
{
    [Event(SceneType.LockStep)]
    [FriendOf(typeof(LSMapComponent))]
    [FriendOf(typeof(BSceneRegistryViewComponent))]
    public class LSSceneChangeStart_AddComponent : AEvent<Scene, LSSceneChangeStart>
    {
        protected override async ETTask Run(Scene clientScene, LSSceneChangeStart args)
        {
            Room room = clientScene.GetComponent<Room>();
            ResourcesLoaderComponent resourcesLoaderComponent = room.AddComponent<ResourcesLoaderComponent>();
            room.AddComponent<UIComponent>();

      
        // 创建房间UI
            await UIHelper.Create(args.Room, UIType.UILSRoom, UILayer.Low);
            // 加载场景资源
            await resourcesLoaderComponent.LoadSceneAsync($"Assets/Bundles/Scenes/{room.Name}.unity", LoadSceneMode.Single);
            //组件依赖于这个场景的 
            room.AddComponent<BSceneRegistryViewComponent>();
            //对象池组件 
            var gamePool = room.AddComponent<GamePoolViewComponent>();
          
         
            
            //预加载 需要的 资源对象
            string[] prefabNames =
            {
                "Building",
                "BuildingPreview",
                "BuildingsDisplay",
                "CountDownCanvas",
                "NMeleeUnitSpawner",
                "NRangedUnitSpawner",
                "ResourceDisplay",
                "NResourceGenerator",
                "NUnitBase",
                "NMeleeMilitaryUnit",
                "NRangedMilitaryUnit",
                "UnitSpawner",
                "NProjectile",
                "Ground",
                "Wall",
                "SelectionBoxCanvas",
                "CameraController",
                "ClickMarker",
                "GameOverDisplay",
                "Minimap",
                "HealthBarCanvas",
          
                "MeleeProjectile",
            
                
                "Unit",
            };

            foreach (string prefabName in prefabNames)
            {
                GameObject prefabInstance = await gamePool.CreateObject(prefabName);
                gamePool.Recovery(prefabInstance);
            }


        }

     
    }
}