using System;
using System.Collections.Generic;
using DotRecast.Core;
using Lockstep.Math;

namespace ET.Server
{
    [EntitySystemOf(typeof(LSServerUpdater))]
    [FriendOf(typeof(LSServerUpdater))]
    public static partial class
            LSServerUpdaterSystem
    {
        [EntitySystem]
        private static void Awake(this LSServerUpdater self)
        {
        }

        [EntitySystem]
        private static void Update(this LSServerUpdater self)
        {
            Room room = self.GetParent<Room>();
            long timeNow = TimeInfo.Instance.ServerFrameTime();

            int frame = room.AuthorityFrame + 1;
            //到下一帧的时间再继续
            if (timeNow < room.FixedTimeCounter.FrameTime(frame))
            {
                return;
            }

            OneFrameInputs oneFrameInputs = self.GetOneFrameMessage(frame);
            ++room.AuthorityFrame;

            self.FakeMessageInjection(ref oneFrameInputs);

            OneFrameInputs sendInput = OneFrameInputs.Create();

            oneFrameInputs.CopyTo(sendInput);

            //广播该确定帧的所有玩家输入
            RoomMessageHelper.BroadCast(room, sendInput);
            // Log.Info($"服务端：发送{room.AuthorityFrame} 广播消息");
            //驱动服务端，所有玩家的 帧同步世界中的数据，以及 房间的缓存数据
            room.Update(oneFrameInputs);
        }

        /// <summary>
        ///    伪造消息插入！！
        /// </summary>
        /// <param name="self"></param>
        /// <param name="oneFrameInputs"></param>
        public static void FakeMessageInjection(this LSServerUpdater self, ref OneFrameInputs oneFrameInputs)
        {
            Room room = self.GetParent<Room>();
            if (room.AuthorityFrame == -1)
            {
                var tt = LSInput.GetNewInput();
                tt.Add(new OneInput()
                {
                    CommandType = LSCommandType.CreateUnit,
                    ConfigID = 1,
                    V3Position = new LVector3(),
                });
                foreach (long roomPlayerId in room.PlayerIds)
                {
                    oneFrameInputs.Inputs[roomPlayerId] = tt;
                }
            }
        }

        /// <summary>
        /// 获取这一帧服务器收集到的所有输入。
        /// </summary>
        /// <param name="self"></param>
        /// <param name="frame"></param>
        /// <returns></returns>
        public static OneFrameInputs GetOneFrameMessage(this LSServerUpdater self, int frame)
        {
            Room room = self.GetParent<Room>();
            FrameBuffer frameBuffer = room.FrameBuffer;
            OneFrameInputs oneFrameInputs = frameBuffer.FrameInputs(frame);
            frameBuffer.MoveForward(frame);
            //收集到所有人的输入。把这些输入返出去
            if (oneFrameInputs.Inputs.Count == LSConstValue.MatchCount)
            {
                return oneFrameInputs;
            }

            // OneFrameInputs preFrameInputs = null;
            // if (frameBuffer.CheckFrame(frame - 1))
            // {
            //     preFrameInputs = frameBuffer.FrameInputs(frame - 1);
            // }

            // 有人输入的消息没过来，给他使用上一帧的操作，伪造策略。 使用这个人上一帧的操作。不适合RTS
            foreach (long playerId in room.PlayerIds)
            {
                if (oneFrameInputs.Inputs.ContainsKey(playerId))
                {
                    continue;
                }

                // if (preFrameInputs != null && preFrameInputs.Inputs.TryGetValue(playerId, out LSInput input))
                // {
                //     // 使用上一帧的输入
                //     oneFrameInputs.Inputs[playerId] = input;
                // }
                // else
                // {
                oneFrameInputs.Inputs[playerId] = LSInput.GetNewInput();
                // }
            }

            return oneFrameInputs;
        }
    }
}