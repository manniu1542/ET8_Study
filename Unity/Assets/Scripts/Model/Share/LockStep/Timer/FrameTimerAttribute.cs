using System;

namespace ET
{
    ///<summary>帧时间属性</summary>
    public class FrameTimerAttribute : BaseAttribute
    {
        public int Type { get; }

        public FrameTimerAttribute(int type)
        {
            this.Type = type;
        }
    }

    ///<summary>帧时间接口</summary>
    public interface IFrameTimer
    {
        void Handle(object args);
    }

    ///<summary>帧时间接口实现</summary>
    [EnableClass]
    public abstract class AFrameTimer<T> : IFrameTimer where T : class
    {
        public void Handle(object args)
        {
            this.Run(args as T);
        }

        public abstract void Run(T t);
    }
}
