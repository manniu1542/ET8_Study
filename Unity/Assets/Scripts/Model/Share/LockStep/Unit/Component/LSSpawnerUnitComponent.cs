using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>士兵生成组件：挂在 SpawnerUnit 建筑上。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSSpawnerUnitComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        /// <summary>待生成的单位配置 Id</summary>
        public int SpawnUnitConfigId { get; set; }

        /// <summary>生成一个单位需要的帧数</summary>
        public int SpawnIntervalFrame { get; set; }

        /// <summary>当前生成计时（帧）</summary>
        public int TimerFrame { get; set; }

        /// <summary>待生成队列数量</summary>
        public int QueueCount { get; set; }

        /// <summary>集结点（格坐标）</summary>
        public LVector2Int GatherPoint { get; set; }
    }
}
