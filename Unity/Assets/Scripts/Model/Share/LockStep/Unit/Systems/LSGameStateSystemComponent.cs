using MemoryPack;

namespace ET
{
    /// <summary>胜负系统：检测基地血量归零并标记房间结束。</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSGameStateSystemComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate
    {
        /// <summary>0=进行中，1=玩家胜利，2=敌人胜利</summary>
        public int GameResult { get; set; }
    }
}
