using MemoryPack;

namespace ET
{
    /// <summary>资源产出组件：挂在 ResourceGenerator 建筑上。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSResourceGenComponent : LSEntity, IAwake, ISerializeToEntity
    {
        /// <summary>每次产出数量</summary>
        public int AmountPerInterval { get; set; }
        /// <summary>产出间隔（帧）</summary>
        public int IntervalFrame { get; set; }
        /// <summary>当前计时（帧）</summary>
        public int TimerFrame { get; set; }
    }
}
