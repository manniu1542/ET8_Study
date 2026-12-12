namespace ET
{
    /// <summary>士兵生成表现组件：挂在 SpawnerUnit 建筑 View 上。</summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSSpawnerUnitViewComponent : Entity, IAwake, ILSRollback
    {
        public int SpawnUnitConfigId;
        public int SpawnIntervalFrame;
        public int TimerFrame;
        public int QueueCount;
    }
}
