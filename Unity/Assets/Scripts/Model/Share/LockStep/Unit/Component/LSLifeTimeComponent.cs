using MemoryPack;

namespace ET
{
    /// <summary>
    /// 存活时长组件：按帧倒计时，到期后销毁所属单位。
    /// </summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSLifeTimeComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        /// <summary>剩余存活帧数（来自 BulletConfig.LiveFrameCount）</summary>
        public int LiveFrameCount { get; set; }
    }
}
