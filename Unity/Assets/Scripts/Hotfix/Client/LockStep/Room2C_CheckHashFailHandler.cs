namespace ET.Client
{
    [MessageHandler(SceneType.LockStep)]
    public class Room2C_CheckHashFailHandler : MessageHandler<Scene, Room2C_CheckHashFail>
    {
        protected override async ETTask Run(Scene root, Room2C_CheckHashFail message)
        {
            //比对输入哈希值失败的处理
            LSWorld serverWorld = MemoryPackHelper.Deserialize(typeof(LSWorld), message.LSWorldBytes, 0, message.LSWorldBytes.Length) as LSWorld;
            string serverJson;
            using (root.AddChild(serverWorld))
            {
                serverJson = serverWorld.ToJson();
                Log.Debug($"check hash fail, server: {message.Frame} {serverJson}");
            }

            Room room = root.GetComponent<Room>();
            //获取客户端的那一帧的 LSWorld
            LSWorld clientWorld = room.GetLSWorld(SceneType.LockStepClient, message.Frame);
            string clientJson;
            using (root.AddChild(clientWorld))
            {
                clientJson = clientWorld.ToJson();
                Log.Debug($"check hash fail, client: {message.Frame} {clientJson}");
            }

            if (LockStepTrace.Enabled)
            {
                long serverHash = message.LSWorldBytes.Hash(0, message.LSWorldBytes.Length);
                long clientHash = room.FrameBuffer.GetHash(message.Frame);
                LSClientUpdater updater = room.GetComponent<LSClientUpdater>();
                LockStepTrace.Log(
                    LockStepTrace.EvHashFail,
                    message.Frame,
                    authorityFrame: room.AuthorityFrame,
                    predictionFrame: room.PredictionFrame,
                    equal: false,
                    detail: "client/server hash mismatch",
                    inputs: LockStepTrace.InputsJson(room.FrameBuffer.FrameInputs(message.Frame)),
                    units: LockStepTrace.UnitsJson(room),
                    worldJson: $"SERVER:\n{serverJson}\nCLIENT:\n{clientJson}",
                    clientId: updater == null ? null : updater.MyId.ToString(),
                    clientHash: clientHash,
                    serverHash: serverHash);
            }

            //TODO: 后续可以添加 回滚逻辑  以服务端的逻辑该帧为基准。
            
            //1.先对比输入是否一致。如果不一致则无需关注  2.可能是 客户端和服务端的快照组件逻辑不一致了 3.可能是 客户端本地数据/逻辑被改了可能开挂
            Log.Warning($"前后端对比哈希值失败,在{message.Frame}帧,可查看 LockStepTrace 日志中的 HashFail 记录");

            await ETTask.CompletedTask;
        }
    }
}
