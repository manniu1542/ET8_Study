using Lockstep.Math;
using UnityEngine;

namespace ET.Client
{
    [FriendOf(typeof(BSceneRegistryViewComponent))]
    [FriendOf(typeof(LSMapComponent))]
    [Event(SceneType.LockStep)]
    [FriendOfAttribute(typeof(ET.LSPlayer))]
    public class LSSceneInitFinish_Finish : AEvent<Scene, LSSceneInitFinish>
    {
        protected override async ETTask Run(Scene clientScene, LSSceneInitFinish args)
        {
            Room room = clientScene.GetComponent<Room>();

            //初始化地图元素；
            InitMapGameObejct(room);

            //玩家建筑位置基础信息；
            room.AddComponent<LSPlayerComponentView>();
            // RTS 选择管理器（点击 / 框选 / 右键命令）
            room.AddComponent<LSSelectionManagerViewComponent>();
            // 初始化所有角色
            await room.AddComponent<LSUnitViewComponent>().InitAsync();
       
            // // 添加帧同步相机组件
            // room.AddComponent<LSCameraComponent>();

            
            
            if (!room.IsReplay)
            {
                // 添加帧同步操作组件
                room.AddComponent<LSOperaViewComponent>();
            }

            while (room.LSWorld.Frame<LSConstValue.RunAlignmentFrames)
            {
                await room.Root().GetComponent<TimerComponent>().WaitFrameAsync();
            }
             
            
            await UIHelper.Remove(clientScene, UIType.UILSLobby);
            await ETTask.CompletedTask;
        }

        //初始化默认地图
        public static void InitMapGameObejct(Room room)
        {
            var gamePool = room.GetComponent<GamePoolViewComponent>();
            BSceneRegistryViewComponent bSceneRegistryView = room.GetComponent<BSceneRegistryViewComponent>();
            LSMapComponent lsMap = room.LSWorld.GetComponent<LSMapComponent>();
            //根据地图障碍物信息 初始化 地图元素。
            var goGround = gamePool.CreateNewObject("Ground", bSceneRegistryView.Map);
            goGround.transform.position = Vector3.zero;

            goGround.transform.localScale = new Vector3(lsMap.mapConfig.Width / 10, 1, lsMap.mapConfig.Height / 10);
            goGround.transform.rotation = Quaternion.identity;

            //墙元素

            foreach (LVector2Int cell in lsMap.hsStaticBlocked)
            {
                var wall = gamePool.CreateNewObject("Wall", bSceneRegistryView.StaticOb);
                wall.name = "Wall_" + cell.x + "_" + cell.y;
                wall.transform.position = lsMap.CellToWorld(cell).ToVector3() + (Vector3.up * 0.5f);
                wall.transform.localScale = new Vector3(lsMap.mapConfig.CellSize, 1, lsMap.mapConfig.CellSize);
            }

            //生成相机组件,根据玩家的位置设置相机位置
            GameObject.FindGameObjectWithTag("MainCamera").SetActive(false);
            var camera = gamePool.CreateNewObject("CameraController",bSceneRegistryView.Gameplay);
            camera.name = "CameraController";
            var cameraController = camera.GetComponent<CameraController>();
            cameraController.SetGround(goGround.transform);
            camera.transform.position = new Vector3(-2, 0, 0);
            //
            long myId = room.Root().GetComponent<PlayerComponent>().MyId;
            LSPlayer player = room.LSWorld.GetComponent<LSPlayerComponent>().GetChild<LSPlayer>(myId);
            if (player != null && player.listBuildIds != null)
            {
                foreach (long buildId in player.listBuildIds)
                {
                    LSUnit buildUnit = room.LSWorld.GetComponent<LSUnitComponent>().GetChild<LSUnit>(buildId);
                    LSTransformComponent buildTransform = buildUnit?.GetComponent<LSTransformComponent>();
                    if (buildTransform != null)
                    {
                        camera.transform.position = new Vector3(buildTransform.Position.x.ToFloat(), 0, buildTransform.Position.z.ToFloat());
                    }
                    break;
                }
            }
        }

        //初始化默认玩家信息

        // private void SpawnSide(Base basePrefab, Unit unitPrefab, RTSFaction faction,
        // Vector3 basePosition, int unitCount, int seedOffset)
        // {
        //     if (basePrefab != null)
        //     {
        //         Base baseInstance = Instantiate(basePrefab, basePosition, Quaternion.identity);
        //         SetFactionOnAll(baseInstance.gameObject, faction);
        //     }
        //
        //     if (unitPrefab == null || unitCount <= 0) return;
        //
        //     for (int i = 0; i < unitCount; i++)
        //     {
        //         float angle = (i / (float)unitCount) * Mathf.PI * 2f + seedOffset * 0.01f;
        //         Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * unitRingRadius;
        //         Unit unit = Instantiate(unitPrefab, basePosition + offset, Quaternion.identity);
        //         SetFactionOnAll(unit.gameObject, faction);
        //     }
        // }
        //
        // private static void SetFactionOnAll(GameObject instance, RTSFaction faction)
        // {
        //     if (instance == null) return;
        //     RTSEntity[] entities = instance.GetComponents<RTSEntity>();
        //     for (int i = 0; i < entities.Length; i++)
        //     {
        //         entities[i].SetFaction(faction);
        //     }
        // }
    }
}