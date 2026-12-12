using MemoryPack;

namespace ET
{
    /// <summary>资源产出组件：挂在 ResGenerator 建筑上。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSResGeneratorComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        /// <summary>每次产出数量</summary>
        public int AmountPerInterval { get; set; }

        /// <summary>产出间隔（帧）</summary>
        public int IntervalFrame { get; set; }

        /// <summary>当前产出计时（帧）</summary>
        public int TimerFrame { get; set; }
    }
}
