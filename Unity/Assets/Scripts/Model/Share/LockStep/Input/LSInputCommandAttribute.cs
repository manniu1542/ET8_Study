namespace ET
{
    ///<summary>输入指令</summary>
    public interface ILSInputCommand
    {
        void Handle(LSWorld lsWorld, OneInput input,long playerId);
    }

    ///<summary></summary>
    [EnableClass]
    public abstract class ALSInputCommand<T> : ILSInputCommand where T : LSEntity
    {
        public void Handle(LSWorld lsWorld, OneInput input,long playerId)
        {
            T lsEntity = lsWorld.GetComponent<T>();
            this.Run(lsEntity, input,playerId);
        }

        public abstract void Run(T t, OneInput input,long playerId);
    }

    ///<summary></summary>
    public class LSInputCommandAttribute : BaseAttribute
    {
        public LSCommandType Type { get; }

        public LSInputCommandAttribute(LSCommandType type)
        {
            
            Type = type;
        }
    }

 
}