using System.IO;

namespace ET.Client
{
    public static partial class LSClientHelper
    {
        /// <summary>
        /// 执行回滚 回调方法
        /// </summary>
        /// <param name="entity"></param>
        public static void RunLSRollbackSystem(Entity entity)
        {
            if (entity is LSEntity || entity is LSWorld)
            {
                LSEntitySystemSingleton.Instance.LSRollback(entity);

                if (entity.ComponentsCount() > 0)
                {
                    foreach (var kv in entity.Components)
                    {
                        RunLSRollbackSystem(kv.Value);
                    }
                }

                if (entity.ChildrenCount() > 0)
                {
                    foreach (var kv in entity.Children)
                    {
                        RunLSRollbackSystem(kv.Value);
                    }
                }
            }
        }

        /// <summary>
        /// 执行回滚 视图的回调方法
        /// </summary>
        /// <param name="entity"></param>
        public static void RunLSViewRollbackSystem(Entity entity)
        {
            if (entity is LSEntity)
            {
                return;
            }

            LSEntitySystemSingleton.Instance.LSRollback(entity);

            if (entity.ComponentsCount() > 0)
            {
                foreach (var kv in entity.Components)
                {
                    RunLSViewRollbackSystem(kv.Value);
                }
            }

            if (entity.ChildrenCount() > 0)
            {
                foreach (var kv in entity.Children)
                {
                    RunLSViewRollbackSystem(kv.Value);
                }
            }
        }

        /// <summary>
        /// 客户端端回滚到指定帧
        /// </summary>
        /// <param name="room"></param>
        /// <param name="frame"></param>
        public static void Rollback(Room room, int frame)
        {
            room.LSWorld.Dispose();
            FrameBuffer frameBuffer = room.FrameBuffer;

            // 回滚到指定的帧快照中 
            room.LSWorld = room.GetLSWorld(SceneType.LockStepClient, frame);
            RunLSRollbackSystem(room.LSWorld);
            OneFrameInputs authorityFrameInput = frameBuffer.FrameInputs(frame);
            // 执行AuthorityFrame
            room.Update(authorityFrameInput);
            room.SendHash(frame, "rollback");

            // 重新执行预测的帧
            for (int i = room.AuthorityFrame + 1; i <= room.PredictionFrame; ++i)
            {
                OneFrameInputs oneFrameInputs = frameBuffer.FrameInputs(i);
                //TODO:重新预测： 基于不同步的时候其他玩家输入。后续预测他继续输入这些不同步的输入，但是要做个处理 回滚的最大次数。超过该次数。就降低客户端的刷新间隔，获取服务器更多的权威帧。
                //目前是预测帧使用其他玩家权威帧的继续输入，可能会减少回滚。  本地玩家依然采用之前输入的帧,其他玩家暂时不用上一帧的输入
                // LSClientHelper.CopyOtherInputsTo(room, authorityFrameInput, oneFrameInputs); 

                room.Update(oneFrameInputs);
            }

            RunLSViewRollbackSystem(room);
        }

        /// <summary>
        /// 发送某一帧的hash去跟服务端的hash对比。这样就知道那些 输入的不对了。方便做复盘。
        /// 同时作为"权威帧最终落地"的统一埋点：只有 frame &lt;= AuthorityFrame 才会走到这里。
        /// </summary>
        /// <param name="self"></param>
        /// <param name="frame"></param>
        /// <param name="source">落地来源：predict / predict-match / rollback</param>
        public static void SendHash(this Room self, int frame, string source = null)
        {
            if (frame > self.AuthorityFrame)
            {
                return;
            }

            long hash = self.FrameBuffer.GetHash(frame);

            if (LockStepTrace.Enabled)
            {
                LSClientUpdater updater = self.GetComponent<LSClientUpdater>();
                LockStepTrace.Log(LockStepTrace.EvAuthorityApplied,
                    frame,
                    hash: hash,
                    authorityFrame: self.AuthorityFrame,
                    predictionFrame: self.PredictionFrame,
                    source: source ?? "unknown",
                    inputs: LockStepTrace.InputsJson(self.FrameBuffer.FrameInputs(frame)),
                    units: LockStepTrace.UnitsJson(self),
                    clientId: updater == null ? null : updater.MyId.ToString());
            }

            C2Room_CheckHash c2RoomCheckHash = C2Room_CheckHash.Create();
            c2RoomCheckHash.Frame = frame;
            c2RoomCheckHash.Hash = hash;
            self.Root().GetComponent<ClientSenderComponent>().Send(c2RoomCheckHash);
        }

        // 重新调整预测消息，只需要调整其他玩家的输入
        public static void CopyOtherInputsTo(Room room, OneFrameInputs from, OneFrameInputs to)
        {
            long myId = room.GetComponent<LSClientUpdater>().MyId;
            foreach (var kv in from.Inputs)
            {
                if (kv.Key == myId)
                {
                    continue;
                }

                to.Inputs[kv.Key] = kv.Value;
            }
        }

        public static void SaveReplay(Room room, string path)
        {
            if (room.IsReplay)
            {
                return;
            }

            Log.Debug($"save replay: {path} frame: {room.Replay.FrameInputs.Count}");
            byte[] bytes = MemoryPackHelper.Serialize(room.Replay);
            File.WriteAllBytes(path, bytes);
        }

        public static void JumpReplay(Room room, int frame)
        {
            if (!room.IsReplay)
            {
                return;
            }

            if (frame >= room.Replay.FrameInputs.Count)
            {
                frame = room.Replay.FrameInputs.Count - 1;
            }

            int snapshotIndex = frame / LSConstValue.SaveLSWorldFrameCount;
            Log.Debug($"jump replay start {room.AuthorityFrame} {frame} {snapshotIndex}");
            if (snapshotIndex != room.AuthorityFrame / LSConstValue.SaveLSWorldFrameCount || frame < room.AuthorityFrame)
            {
                room.LSWorld.Dispose();
                // 回滚
                byte[] memoryBuffer = room.Replay.Snapshots[snapshotIndex];
                LSWorld lsWorld = MemoryPackHelper.Deserialize(typeof(LSWorld), memoryBuffer, 0, memoryBuffer.Length) as LSWorld;
                room.LSWorld = lsWorld;
                room.AuthorityFrame = snapshotIndex * LSConstValue.SaveLSWorldFrameCount;
                RunLSRollbackSystem(room);
            }

            room.FixedTimeCounter.Reset(TimeInfo.Instance.ServerFrameTime() - frame * LSConstValue.UpdateInterval, 0);

            Log.Debug($"jump replay finish {frame}");
        }
    }
}