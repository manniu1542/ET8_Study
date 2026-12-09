namespace ET
{
    public static class 
            LSConstValue
    {
        public const bool IsDebugLS = true;

        /// <summary>
        /// 匹配的人数
        /// </summary>
        public const int MatchCount = 1;

   

        /// <summary>
        /// 更新间隔 毫秒
        /// </summary>
        public const int MinUpdateInterval = 35;

        /// <summary>
        /// 最大间隔 毫秒
        /// </summary>
        public const int MaxUpdateInterval = 80;

        /// <summary>
        /// 更新间隔 毫秒
        /// </summary>
        public const int UpdateInterval = 50;

        /// <summary>
        /// 每秒帧数
        /// </summary>
        public const int FrameCountPerSecond = 1000 / UpdateInterval;

        /// <summary>
        /// 间隔几帧保存下帧同步世界的帧快照
        /// </summary>
        public const int SaveLSWorldFrameCount = 60 * FrameCountPerSecond;

        /// <summary>
        /// 默认最多预测帧   格斗类2帧， 多人在线的话就 5-8帧  ,服务端丢弃超前帧数量
        /// </summary>
        public const int PreFrameMaxCount = 5;

      
        /// <summary>
        /// 环形快照初始容量 ，   实际使用的数量是（FrameBufferFrameSize-FrameBufferClearRemainSign）环形存储循环        
        /// </summary>
        public const int FrameBufferFrameSize = FrameCountPerSecond*2; //默认2秒 ，如果遇到在手机推后台短时间回来能够无缝衔接

        /// <summary>
        /// 快照缓存清除计数标记。当快照容量跟当前帧的差值小于这个值就开始 循环清除了
        /// </summary>
        public const int FrameBufferClearRemainSign = 3;

        /// <summary>
        /// 运行对齐帧数 （目的 前面多少帧 进行调节 预测帧超过 权威帧）   
        /// </summary>
        public const int RunAlignmentFrames = FrameCountPerSecond*3; //调节3秒 ，每秒都会产生一个 ping的进行延迟RTT调节
        
        /// <summary>
        /// 单次追帧循环次数30
        /// </summary>
        public const int OneCatchUpFramesMax = 30;
    }
}