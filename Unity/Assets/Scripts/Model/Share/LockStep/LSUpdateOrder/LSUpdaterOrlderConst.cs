namespace ET
{
    /// <summary>
    /// 帧同步更新顺序的帮助类
    /// </summary>
    public static class LSUpdaterOrlderConst
    {
        public const long PlayerInput = 10;//玩家是根据玩家的id顺序+基础顺序 ；（10-50）内。
        public const long FrameTimerComponent = 1000;
        public const long LSUnitCreatorComponent = 1002;
        public const long LSResourceSystemComponent = 1004;
        public const long LSMoveSystemComponent = 1005;
        public const long LSProjectileSystemComponent = 1007;
        public const long WorldCollisionComponent = 1008;
        public const long LSCombatSystemComponent = 1009;
        public const long LSGameStateSystemComponent = 1010;
        public const long LSUnitDestroyComponent = 1011;
        public const long LSSpawnerUnitSystemComponent = 1012;
    }
}