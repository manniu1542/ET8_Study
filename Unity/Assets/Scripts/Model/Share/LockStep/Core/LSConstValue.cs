namespace ET
{
    public static class LSConstValue
    {
        public const bool IsDebugLS = true;

        /// <summary>
        /// 匹配的人数
        /// </summary>
        public const int MatchCount = 1;

        /// <summary>
        /// 最大领先帧数 调整更新间隔使用
        /// </summary>
        public const int MaxAheadOfFrameCount = 10;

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
        /// 默认最多预测帧   格斗类2帧， 多人在线的话就 5-8帧
        /// </summary>
        public const int DefaultMaxPredictionCount = 5;

        /// <summary>
        /// 服务端丢弃超前帧数量
        /// </summary>
        public const int DroppedAheadFrameCount = DefaultMaxPredictionCount * 2;

        /// <summary>
        /// 环形快照初始容量 ，   实际使用的数量是（FrameBufferFrameSize-FrameBufferClearRemainSign）环形存储循环        
        /// </summary>
        public const int FrameBufferFrameSize = FrameCountPerSecond*2; //默认2秒 ，如果遇到在手机推后台短时间回来能够无缝衔接

        /// <summary>
        /// 快照缓存清除计数标记。当快照容量跟当前帧的差值小于这个值就开始 循环清除了
        /// </summary>
        public const int FrameBufferClearRemainSign = 3;

        /// <summary>
        /// 客户端输入的最小提前量（毫秒）：预测帧至少比服务端的帧计划提前一帧推进，
        /// 否则本帧输入到达服务端时该帧已经成为权威帧，会被当作空输入处理。
        /// </summary>
        public const int MinInputAdvanceTime = UpdateInterval;

        /// <summary>
        /// 输入提前量的抖动余量（毫秒），叠加在单向延迟之上
        /// </summary>
        public const int InputAdvanceMarginTime = 20;

        /// <summary>
        /// 运行对齐帧数  帧同步开始先对其帧数(客户端不输入具体内容，就不会导致回滚问题，先稳定运行一定时间)， 对齐帧数后开始正常帧同步
        /// </summary>
        public const int RunAlignmentFrames = 64;
        
        /// <summary>
        /// 单次追帧循环次数30
        /// </summary>
        public const int OneCatchUpFramesMax = 30;
    }
}