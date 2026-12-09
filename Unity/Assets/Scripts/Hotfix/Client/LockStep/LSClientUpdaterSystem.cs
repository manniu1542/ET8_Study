using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using Lockstep.Math;
using MemoryPack;
using Random = Lockstep.Math.Random;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSClientUpdater))]
    [FriendOf(typeof(LSClientUpdater))]
    public static partial class LSClientUpdaterSystem
    {
        [EntitySystem]
        private static void Awake(this LSClientUpdater self)
        {
            Room room = self.GetParent<Room>();
            self.MyId = room.Root().GetComponent<PlayerComponent>().MyId;
            self.Input = LSInput.GetNewInput();
            self.EmptyInput = LSInput.GetNewInput();
        }

        [EntitySystem]
        private static void Update(this LSClientUpdater self)
        {
            Room room = self.GetParent<Room>();
            long timeNow = TimeInfo.Instance.ServerNow();
            Scene root = room.Root();

            int i = 0;
            while (true)
            {
                // 如果当前时间小于预测帧的帧时间，就跳出
                if (timeNow < room.FixedTimeCounter.FrameTime(room.PredictionFrame + 1))
                {
                    return;
                }

                // 预测帧 如果 比实际 小的时候。就继续运行。
                if (room.PredictionFrame - room.AuthorityFrame >= room.MaxPredictionCount)
                {
                    return;
                }

                ++room.PredictionFrame;
                //快照当前的输入
                OneFrameInputs oneFrameInputs = self.GetOneFrameMessages(room.PredictionFrame);
                //根据这一帧的输入数据。来驱动 帧同步逻辑（房间的 数据缓存，以及帧同步世界的玩家 逻辑表现）
                room.Update(oneFrameInputs);
                //发送这一帧的哈希值比对到服务器（让服务器来校验这一帧 ，客户的输入是否有问题）
                room.SendHash(room.PredictionFrame, "predict");

                room.SpeedMultiply = ++i;
                //这一帧的玩家输入消息，发给服务器
                FrameMessage frameMessage = FrameMessage.Create();
                frameMessage.Frame = room.PredictionFrame;
                //对齐输入过程中不发送消息
                if (room.PredictionFrame < LSConstValue.RunAlignmentFrames)
                {
                    self.Input.Reset();
                    LSLog.Info(room.LSWorld, $"当前延迟{room.GetComponent<LockStepPingComponent>().RTT}，预期领先{room.MaxPredictionCount}帧" + "，调节器：" + room.FixedTimeCounter);
                }

                frameMessage.Input = self.Input;
                // if (frameMessage.Input.listInput != null && frameMessage.Input.listInput.Length > 0)
                    LSLog.Warning(room.LSWorld, $"客户端推送的输入信息：" + self.Input);
                root.GetComponent<ClientSenderComponent>().Send(frameMessage);

                //指令重置
                self.Input.Reset();
                //如果权威帧大于等于  预测帧  ，则需要追帧
                if (room.AuthorityFrame >= room.PredictionFrame && i <= LSConstValue.OneCatchUpFramesMax)
                {
                    continue;
                }
                // 如果处理超过 5 毫秒，就先跳出，避免一帧内处理太久，避免让客户端根服务端差距太大。导致客户端一直回滚数据，回滚数据过大导致客户端卡死

                long timeNow2 = TimeInfo.Instance.ServerNow();
                if (timeNow2 - timeNow > 5 && room.PredictionFrame > room.AuthorityFrame)
                {
                    break;
                }
            }
        }

        private static OneFrameInputs GetOneFrameMessages(this LSClientUpdater self, int frame)
        {
            Room room = self.GetParent<Room>();
            FrameBuffer frameBuffer = room.FrameBuffer;
            //如果这一帧是确定帧的输入。就直接那一帧的输入消息
            if (frame <= room.AuthorityFrame)
            {
                return frameBuffer.FrameInputs(frame);
            }

            // predict  获取预测帧的输入数据，只把当前自己输入丢入进去
            OneFrameInputs predictionFrame = frameBuffer.FrameInputs(frame);
            // 推进 FrameBuffer 到当前帧（准备好数据结构）
            frameBuffer.MoveForward(frame);
            //也是避免回滚做的预测输入，权威帧那一帧拿出来看看其他玩家有什么输入依旧保持，RTS游戏不适合
            // if (frameBuffer.CheckFrame(room.AuthorityFrame))
            // {
            //     OneFrameInputs authorityFrame = frameBuffer.FrameInputs(room.AuthorityFrame);
            //     authorityFrame.CopyTo(predictionFrame);
            // }
            foreach (long roomPlayerId in room.PlayerIds)
            {
                predictionFrame.Inputs.TryAdd(roomPlayerId, self.EmptyInput);
                if (roomPlayerId == self.MyId)
                    predictionFrame.Inputs[self.MyId] = self.Input;
            }

            return predictionFrame;
        }

        /// <summary>
        /// 测试序列化
        /// </summary>
        /// <param name="self"></param>
        public static void TestSerialize(this LSClientUpdater self)
        {
            // OneFrameInputs sendInputMessage2 = OneFrameInputs.Create();
            // sendInputMessage2.Inputs.Add(self.MyId, new LSInput() { V = new LVector2(1, -1), Button = 0, });
            // byte[] bytes2 = MemoryPackHelper.Serialize(sendInputMessage2);
            //
            // Log.Error("MESSAGE：" + BitConverter.ToString(bytes2));
            //
            // OneFrameInputs lsWorld2 = MemoryPackHelper.Deserialize(typeof(OneFrameInputs), bytes2, 0, bytes2.Length) as OneFrameInputs;
            //
            // Log.Error($"原始{sendInputMessage2}，反序列化后{lsWorld2}：");
        }
    }
}