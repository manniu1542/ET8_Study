using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>生产组件：挂在 Spawner 建筑上。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSSpawnerUnitComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        /// <summary>待生产兵种配置 Id</summary>
        public int ProduceConfigId { get; set; }
        /// <summary>排队数量</summary>
        public int QueueCount { get; set; }
        /// <summary>当前生产计时（帧）</summary>
        public int TimerFrame { get; set; }
        /// <summary>生产一个单位需要的帧数</summary>
        public int ProduceIntervalFrame { get; set; }
        /// <summary>集结点（世界坐标）</summary>
        public LVector3 GatherPoint { get; set; }
    }
}
