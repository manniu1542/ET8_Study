namespace ET.Client
{
    
    [ComponentOf(typeof(Room))]
    public class LockStepPingComponent : Entity, IAwake, IDestroy
    {
        public long RTT { get; set; } //延迟值

        /// <summary>
        /// 帧同步的ping的间隔时间
        /// </summary>
        public long FrameSyncIntervalTime = 1000;
        //根据调整的 更新间隔
        public int NewUpdateInterval{ get; set; } 
        
        

    }
}