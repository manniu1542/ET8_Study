using System.Collections.Generic;
using MemoryPack;

namespace ET
{
    public enum FrameTimerType
    {
        None,
        ///<summary>单次计时器</summary>
        OnceTimer,
        ///<summary>重复计时器</summary>
        RepeatedTimer,
        ///<summary>Buff重复计时器</summary>
        BuffRepeatedTimer,
    }

    ///<summary>执行帧时间</summary>
    [ChildOf(typeof(FrameTimerComponent))]
    [MemoryPackable]
    public partial class FrameTimeAction : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        ///<summary>创建的帧号</summary>
        public int Frame;

        public FrameTimerType FrameTimer;

        ///<summary>回调对象（不参与序列化，回滚时由业务层重建）</summary>
        [MemoryPackIgnore]
        public object Object;

        ///<summary>目标时间</summary>
        public long Time;

        ///<summary>当前时间</summary>
        public long CurrentTime;

        ///<summary>接口类型</summary>
        public int Type;
    }

    ///<summary>执行帧管理</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class FrameTimerComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy,ILSUpdate
    {
        ///<summary>每帧执行的实体的id（调用时机：每帧都调用）</summary>
        public Queue<long> EveryFrameTimer = new Queue<long>();

        ///<summary>需要每帧判断的实体的id（调用时机：达到了目标时间进行调用）</summary>
        public List<long> FrameTimeIds = new List<long>();

        ///<summary>所有的执行接口（Type -> IFrameTimer）</summary>
        [MemoryPackIgnore]
        public Dictionary<int, IFrameTimer> TimerActions = new Dictionary<int, IFrameTimer>();

        ///<summary>所有时间实体</summary>
        public List<FrameTimeAction> AllFrameTimeAction { get; set; } = new List<FrameTimeAction>();
    }
}
