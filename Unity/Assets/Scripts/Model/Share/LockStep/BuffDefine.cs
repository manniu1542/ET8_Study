using Lockstep.Math;
using MemoryPack;

namespace ET
{
    ///<summary>Buff执行接口</summary>
    public interface IBuffRun
    {
        void Run(LSEntity unit, Buff buff);
        void RollBack(LSEntity unit, Buff buff);
        void Stop(LSEntity unit, Buff buff);
    }

    ///<summary>Buff执行接口实现</summary>
    [EnableClass]
    public abstract class ABuffRun : IBuffRun
    {
        public abstract void Run(LSEntity unit, Buff buff);
        public abstract void RollBack(LSEntity unit, Buff buff);
        public abstract void Stop(LSEntity unit, Buff buff);
    }

    ///<summary>Buff执行属性</summary>
    public class BuffRunAttribute : BaseAttribute
    {
        public int Type { get; }

        public BuffRunAttribute(int type)
        {
            this.Type = type;
        }
    }

    ///<summary>Buff</summary>
    [ChildOf(typeof(UnitBuffComponent))]
    [MemoryPackable]
    public partial class Buff : LSEntity, IAwake<int, LSEntity>, ISerializeToEntity, IDestroy
    {
        ///<summary>创建的帧号</summary>
        public int Frame;
        ///<summary>Id</summary>
        public int BuffId;
        ///<summary>计时</summary>
        public long Timer;
        ///<summary>附加值</summary>
        public LFloat Added;
        ///<summary>加时间</summary>
        public LFloat AddTime;
        ///<summary>减益Buff</summary>
        public bool IsDerogation;
        ///<summary>Buff持续时间</summary>
        public LFloat Duration;
        ///<summary>Buff数值</summary>
        public LFloat AffectValue;
        ///<summary>剩余时间</summary>
        public long SurplusTime;
        ///<summary>buff来源</summary>
        [MemoryPackIgnore]
        public LSEntity BuffForm { get; set; }
        ///<summary>运行</summary>
        public bool IsRun;

        ///<summary>配置</summary>
        [MemoryPackIgnore]
        public BuffConfig Config => BuffConfigCategory.Instance.Get(this.BuffId);
    }
}
