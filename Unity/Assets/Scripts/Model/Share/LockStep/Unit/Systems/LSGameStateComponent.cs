using System.Collections.Generic;
using MemoryPack;

namespace ET
{
    /// <summary>胜负系统：检测基地血量归零并标记房间结束。</summary>
    [ComponentOf(typeof(LSWorld))]
    [MemoryPackable]
    public partial class LSGameStateComponent : LSEntity, IAwake, ISerializeToEntity, ILSUpdate
    {
        /// <summary>0=进行中，1=玩家胜利，2=敌人胜利</summary>
        [MemoryPackOrder(0)]
        public int GameResult { get; set; }

        /// <summary>房间内的玩家 Id 列表（初始化时从 Room 快照）</summary>
        [MemoryPackOrder(1)]
        public List<long> PlayerIds { get; set; } = new();
    }
}
