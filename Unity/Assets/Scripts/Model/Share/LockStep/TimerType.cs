namespace ET
{
    // 逻辑层的 timer type 从 1000 起，值不能大于 10000
    public static partial class TimerType
    {
        public const int JumpSlide = 1101;
        public const int Matcher1v1Timer = 1102;
        ///<summary>帧循环时间Buff</summary>
        public const int FrameTimerBuff = 1105;
        ///<summary>技能CD</summary>
        public const int SkillCD = 1106;
        ///<summary>技能准备</summary>
        public const int SkillPrepare = 1107;
        ///<summary>技能弹道移动</summary>
        public const int SkillTrajectoryMove = 1108;
        ///<summary>战斗房间游戏结束倒计时</summary>
        public const int BattleRoomGameEndCountDown = 1110;
        ///<summary>刷新Goods</summary>
        public const int RefreshGoods = 1112;
        ///<summary>死亡加血</summary>
        public const int DeathPlusBlood = 1113;
    }
}
