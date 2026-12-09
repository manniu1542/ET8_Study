using System;

namespace ET.Client
{
    [EntitySystemOf(typeof(LockStepPingComponent))]
    [FriendOf(typeof(ET.Client.LockStepPingComponent))]
    public static partial class
            LockStepPingComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LockStepPingComponent self)
        {
            self.PingAsync().Coroutine();
        }

        [EntitySystem]
        private static void Destroy(this LockStepPingComponent self)
        {
        }

        private static async ETTask PingAsync(this LockStepPingComponent self)
        {
            ClientSenderComponent csc = self.Root().GetComponent<ClientSenderComponent>();
            long instanceId = self.InstanceId;
            Fiber fiber = self.Fiber();

            while (true)
            {
                try
                {
                    await fiber.Root.GetComponent<TimerComponent>().WaitAsync(self.FrameSyncIntervalTime);
                    if (self.InstanceId != instanceId)
                    {
                        return;
                    }

                    //获取 客户端当前的时间戳
                    long clineAfter = TimeInfo.Instance.ClientNow();
                    C2Room_Ping c2GPing = C2Room_Ping.Create(true);
                    //请求 获取 当前的 ping的帧 号。
                    Room2C_Ping m2C_Ping = (Room2C_Ping)await csc.Call(c2GPing);

                    if (self.InstanceId != instanceId)
                    {
                        return;
                    }

                    long clientNow = TimeInfo.Instance.ClientNow();
                    //得到ping值
                    self.RTT = clientNow - clineAfter;
                    //设置 服务端与客户端的时间差的误差
                    TimeInfo.Instance.ServerMinusClientTime =  m2C_Ping.Time - clientNow + self.RTT /2;
                   
                    self.ClientHandleExceptionNet( m2C_Ping);
                }
                catch (RpcException e)
                {
                    // session断开导致ping rpc报错，记录一下即可，不需要打成error
                    Log.Debug($"session disconnect, ping error: {self.Id} {e.Error}");
                    return;
                }
                catch (Exception e)
                {
                    Log.Debug($"ping error: \n{e}");
                }
            }
        }

        ///<summary>目的： 根据延迟动态调整 客户端逻辑帧 更新间隔 ，使客户端始终领先服务端的固定帧
        ///动态固定帧的FPS = 默认1秒需要执行的帧数 + （目标 - 实际）
        public static void ClientHandleExceptionNet(this LockStepPingComponent self, Room2C_Ping Data)
        {
            Room room = self.GetParent<Room>();

            #region 目标 客户端跟服务器 帧差

            int PreFrameLeadCount = (int)(LSConstValue.PreFrameMaxCount * 0.7f);

            #endregion

            #region 实际 客户端跟服务端之间的帧差   [获取当前 服务端所在的固定帧]

            //模拟服务器发到客户端时，那个时候服务端所在的帧， 到达客户端此时 服务端运行了多久
            long serverToClientTimeDiff = TimeInfo.Instance.ServerNow() - Data.Time;
            int serverToClientRunFrame = (int)(serverToClientTimeDiff / LSConstValue.UpdateInterval);
            //当前服务端所在的帧
            int ServerCurrentFrame = Data.Frame + serverToClientRunFrame;
            //客户端跟服务端之间的帧差
            int CurrentAheadOfFrame = room.PredictionFrame - ServerCurrentFrame;

            #endregion

            //固定帧的刷新率 = 默认1秒需要执行的帧数 + （目标 - 实际）
            float floatingFps = MathF.Max(1, LSConstValue.FrameCountPerSecond + PreFrameLeadCount - CurrentAheadOfFrame);
            //时间的更新频率
            self.NewUpdateInterval = Math.Clamp((int)(1000 / floatingFps), LSConstValue.MinUpdateInterval, LSConstValue.MaxUpdateInterval);
            // 参数：新的间隔 + 当前预测帧（保证调整后时间对齐）
            room.FixedTimeCounter.ChangeInterval(self.NewUpdateInterval, room.PredictionFrame);
        }
    }
}