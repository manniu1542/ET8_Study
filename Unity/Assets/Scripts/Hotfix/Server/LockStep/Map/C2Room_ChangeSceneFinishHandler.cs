using System.Collections.Generic;
using Lockstep.Math;

namespace ET.Server
{
    [MessageHandler(SceneType.RoomRoot)]
    [FriendOf(typeof (RoomServerComponent))]
    public class C2Room_ChangeSceneFinishHandler: MessageHandler<Scene, C2Room_ChangeSceneFinish>
    {
        protected override async ETTask Run(Scene root, C2Room_ChangeSceneFinish message)
        {
            Room room = root.GetComponent<Room>();
            RoomServerComponent roomServerComponent = room.GetComponent<RoomServerComponent>();
            RoomPlayer roomPlayer = room.GetComponent<RoomServerComponent>().GetChild<RoomPlayer>(message.PlayerId);
            roomPlayer.Progress = 100;
            //等待所有人都加载完成100%
            if (!roomServerComponent.IsAllPlayerProgress100())
            {
                return;
            }
           
            await room.Fiber.Root.GetComponent<TimerComponent>().WaitAsync(1000);
           //推送游戏开始的广播消息
            Room2C_Start room2CStart = Room2C_Start.Create();
            room2CStart.StartTime = TimeInfo.Instance.ServerFrameTime();
            foreach (RoomPlayer rp in roomServerComponent.Children.Values)
            {
                LockStepUnitInfo lockStepUnitInfo = LockStepUnitInfo.Create();
                lockStepUnitInfo.PlayerId = rp.Id;
                lockStepUnitInfo.Position = new LVector3(-6, 0, -10);
                lockStepUnitInfo.Rotation = LQuaternion.identity;
                room2CStart.UnitInfo.Add(lockStepUnitInfo);
            }

            room.Init(room2CStart.UnitInfo, room2CStart.StartTime);
            //帧同步驱动器,
            room.AddComponent<LSServerUpdater>();

            RoomMessageHelper.BroadCast(room, room2CStart);
        }
    }
}