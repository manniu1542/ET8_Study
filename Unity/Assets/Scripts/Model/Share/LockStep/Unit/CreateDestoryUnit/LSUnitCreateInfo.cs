using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>
    /// 一条待创建的 LSUnit 数据。会随 LSWorld 一起进入帧快照，保证回滚后队列一致。
    /// </summary>
    [MemoryPackable]
    public partial struct LSUnitCreateInfo
    {
        //配置表id
        [MemoryPackOrder(1)]
        public int ConfigId;
        //归属的玩家id
        [MemoryPackOrder(2)]
        public long PlayerId;
        //父级单位id
        [MemoryPackOrder(3)]
        public long ParentUnitId;
        //位置信息
        [MemoryPackOrder(4)]
        public LVector3 V3Pos;
        //目标位置信息
        [MemoryPackOrder(5)]
        public LVector3 V3TargetPos;
        
    }
}
