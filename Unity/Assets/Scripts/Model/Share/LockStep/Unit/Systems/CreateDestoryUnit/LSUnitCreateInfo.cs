using Lockstep.Math;
using MemoryPack;
using MongoDB.Bson.Serialization.Attributes;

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
        public long TemId;
        //父级单位id
        [MemoryPackOrder(3)]
        public long ParentUnitId;
        //位置信息
        [MemoryPackOrder(4)]
        public LVector3 V3Pos;
        //目标位置信息
        [MemoryPackOrder(5)]
        public LVector3 V3TargetPos;
        //目标单位 id（子弹发射时为锁定目标）
        [MemoryPackOrder(6)]
        public long TargetUnitId;
        [MemoryPackOrder(7)]
        public bool IsFree;
        public override string ToString()
        {
            return $"ConfigId:{this.ConfigId} PlayerId:{this.TemId} ParentUnitId:{this.ParentUnitId} " +
                   $"TargetUnitId:{this.TargetUnitId} " +
                   $"IsFree:{this.IsFree} " +
                   $"V3Pos:({this.V3Pos.x},{this.V3Pos.y},{this.V3Pos.z}) " +
                   $"V3TargetPos:({this.V3TargetPos.x},{this.V3TargetPos.y},{this.V3TargetPos.z})";
        }
    }
}
