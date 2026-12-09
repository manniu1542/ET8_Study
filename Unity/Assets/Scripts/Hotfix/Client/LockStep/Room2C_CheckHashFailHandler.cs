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
            

            //TODO: 后续可以添加 回滚逻辑  以服务端的逻辑该帧为基准。
            
            //1.先对比输入是否一致。如果不一致则无需关注  2.可能是 客户端和服务端的快照组件逻辑不一致了 3.可能是 客户端本地数据/逻辑被改了可能开挂
            Log.Warning($"在权威{message.Frame}帧,后端与客户端对比哈希值失败");

            await ETTask.CompletedTask;
        }
    }
}
