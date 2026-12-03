using System;

namespace ET.Client
{
    /// <summary>
    /// 帧同步接收服务器下发的权威帧输入。回滚帧同步的消息
    /// </summary>
    [MessageHandler(SceneType.LockStep)]
    public class OneFrameInputsHandler : MessageHandler<Scene, OneFrameInputs>
    {
        protected override async ETTask Run(Scene root, OneFrameInputs input)
        {
            using var _ = input; // 方法结束时回收消息
            Room room = root.GetComponent<Room>();

            FrameBuffer frameBuffer = room.FrameBuffer;
            ++room.AuthorityFrame;
            Log.Debug($"权威帧的下发: {room.AuthorityFrame} ，{input}");
            // 服务端返回的消息比预测的还早，直接采纳服务端这一帧的输入消息 无需对比这个已经是既定的事实了。 后需 需要调整客户端的刷新率 ，
            if (room.AuthorityFrame > room.PredictionFrame)
            {
                OneFrameInputs authorityFrame = frameBuffer.FrameInputs(room.AuthorityFrame);
                input.CopyTo(authorityFrame);
                Log.Debug($"直接采用服务器的帧，权威帧：{room.AuthorityFrame},客户端预测的帧：{room.PredictionFrame}");
            }
            else
            {
                // 服务端返回来的消息，跟预测消息对比
                OneFrameInputs predictionInput = frameBuffer.FrameInputs(room.AuthorityFrame);
                // 对比失败有两种可能，
                // 1是别人的输入预测失败，这种很正常，
                // 2 自己的输入对比失败，这种情况是自己发送的消息比服务器晚到了，服务器使用了你的上一次输入
                // 回滚重新预测的时候，自己的输入不用变化
                if (input != predictionInput)
                {
                    if (LockStepTrace.Enabled)
                    {
                        LSClientUpdater updater = room.GetComponent<LSClientUpdater>();
                        LockStepTrace.Log(LockStepTrace.EvRollback,
                            room.AuthorityFrame,
                            authorityFrame: room.AuthorityFrame,
                            predictionFrame: room.PredictionFrame,
                            equal: false,
                            detail: "authority input differs from prediction",
                            inputs: LockStepTrace.InputsJson(input),
                            inputsPredicted: LockStepTrace.InputsJson(predictionInput),
                            units: LockStepTrace.UnitsJson(room),
                            clientId: updater == null ? null : updater.MyId.ToString(),
                            rollbackFrom: room.AuthorityFrame,
                            rollbackTo: room.AuthorityFrame);
                    }

                    Log.Debug($"frame diff: {predictionInput} {input}");
                    //使用权威帧的输入覆盖之前预测的输入
                    input.CopyTo(predictionInput);
                    // 回滚到frameBuffer.AuthorityFrame
                    Log.Debug($"roll back start {room.AuthorityFrame}");
                    LSClientHelper.Rollback(room, room.AuthorityFrame);
                    Log.Debug($"roll back finish {room.PredictionFrame}");
                }
                else // 对比成功
                {
                    room.Record(room.AuthorityFrame);
                    room.SendHash(room.AuthorityFrame, "predict-match");
                }
            }

            await ETTask.CompletedTask;
        }
    }
}