using System;
using Lockstep.Math;
using MemoryPack;

namespace ET
{
    [Flags] //技能输入接受，1.Flags 方便打印枚举值。可以让枚举有位与运算。   2.最多有31个按键输入，如果不够的话。可以改成long接受 之多就63个按键输入了
    public enum LSInputButton : int
    {
        None = 0,
        Jump = 1,
        AttackJ = 1 << 2,
        AttackK = 1 << 3,
        AttackL = 1 << 4,
    }

    /// <summary>
    /////技能输入接受，1.Flags 方便打印枚举值。可以让枚举有位与运算。   2.最多有31个按键输入，如果不够的话。可以改成long接受 之多就63个按键输入了
    /// </summary>
    public enum LSCommandType : int
    {
        None = 0,

        // 生产
        ProduceUnit = 1, // 兵营生产单位
        CancelProduction = 2, // 取消尚未开始的生产任务
        // 单位指挥
        Move = 3, // 移动到目标格
        Attack = 4, // 攻击指定目标
        Stop = 5, // 停止当前指令

        // 创建单位：TaskID 传 LSUnitConfigId，MoveGridXZ 传生成格坐标
        CreateUnit = 6,
    }

    /// <summary>
    ///  一帧的输入      标记为 MemoryPack 可序列化结构体（方便网络传输/存档）
    ///  注意：LSInput 是 struct，listInput 必须按"不可变数组"使用，只能通过 Add/Reset 整体替换引用，
    ///  不能原地修改元素。否则 struct 值拷贝会造成多个副本共享同一个可变数组，污染快照与输入。
    /// </summary>
    [MemoryPackable]
    public partial struct LSInput
    {
        // 权威有序：下标即执行顺序，先发生的操作在前
        [MemoryPackOrder(0)]
        public OneInput[] listInput ;

        // [MemoryPackConstructor]
        // public LSInput()
        // {
        //     
        // }

        /// <summary>
        /// 清空输入：整体替换为新的空数组，避免 Clear() 原地修改影响其他副本。
        /// </summary>
        public void Reset()
        {
            this.listInput = Array.Empty<OneInput>();
        }

        public static LSInput GetNewInput()
        {
            LSInput input = new LSInput();
            input.Reset();
            
            return input;
        }
        /// <summary>
        /// 追加一条输入：新建数组并整体替换，避免 Add() 原地修改影响其他副本。
        /// </summary>
        public void Add(OneInput input)
        {
            OneInput[] old = this.listInput ?? Array.Empty<OneInput>();
            OneInput[] next = new OneInput[old.Length + 1];
            Array.Copy(old, next, old.Length);
            next[old.Length] = input;
            this.listInput = next;
        }

        public bool Equals(LSInput other)
        {
            bool thisEmpty = this.listInput == null || this.listInput.Length == 0;
            bool otherEmpty = other.listInput == null || other.listInput.Length == 0;
            if (thisEmpty || otherEmpty)
                return thisEmpty == otherEmpty;

            if (this.listInput.Length != other.listInput.Length)
                return false;

            // 顺序敏感：下标即顺序，不排序、不按集合比
            for (int i = 0; i < this.listInput.Length; i++)
            {
                if (!this.listInput[i].Equals(other.listInput[i]))
                    return false;
            }

            return true;
        }

        public override bool Equals(object obj) => obj is LSInput other && Equals(other);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            if (this.listInput != null)
            {
                // 顺序敏感：不能求和/异或，必须按顺序 Add
                foreach (var input in this.listInput)
                    hash.Add(input.GetHashCode());
            }

            return hash.ToHashCode();
        }

        public static bool operator ==(LSInput a, LSInput b) => a.Equals(b);
        public static bool operator !=(LSInput a, LSInput b) => !a.Equals(b);

        public override string ToString()
        {
            if (this.listInput == null || this.listInput.Length == 0)
                return "LSInput{empty}";

            var sb = new System.Text.StringBuilder("LSInput{");
            for (int i = 0; i < this.listInput.Length; i++)
            {
                if (i > 0) sb.Append(" | ");
                sb.Append(this.listInput[i].ToString());
            }

            sb.Append('}');
            return sb.ToString();
        }
    }

    [MemoryPackable]
    public partial struct OneInput
    {
        [MemoryPackOrder(0)]
        public LSCommandType CommandType;

        [MemoryPackOrder(1)]
        public long TargetUnitId;

        [MemoryPackOrder(2)]
        public int ConfigID;

        [MemoryPackOrder(3)]
        public LVector3 V3Position;

        [MemoryPackOrder(4)]
        public long[] UnitIds;

        // 父级单位 id（CreateUnit 使用；旧数据未设置时兼容 TargetUnitId）
        [MemoryPackOrder(5)]
        public long ParentUnitId;

        // 目标位置（生产单位使用：出生后前往的集结点，世界坐标）
        [MemoryPackOrder(6)]
        public LVector3 V3TargetPos;

        public void Reset()
        {
            this.CommandType = LSCommandType.None;
            this.TargetUnitId = 0;
            this.ConfigID = 0;
            this.V3Position = LVector3.zero;
            this.UnitIds = null;
            this.ParentUnitId = 0;
            this.V3TargetPos = LVector3.zero;
        }

        public bool Equals(OneInput other)
        {
            if (this.CommandType != other.CommandType) return false;
            if (this.TargetUnitId != other.TargetUnitId) return false;
            if (this.ConfigID != other.ConfigID) return false;
            if (this.V3Position != other.V3Position) return false;
            if (this.ParentUnitId != other.ParentUnitId) return false;
            if (this.V3TargetPos != other.V3TargetPos) return false;

            if (this.UnitIds == null || other.UnitIds == null)
                return this.UnitIds == other.UnitIds;
            if (this.UnitIds.Length != other.UnitIds.Length) return false;
            for (int i = 0; i < this.UnitIds.Length; i++)
            {
                if (this.UnitIds[i] != other.UnitIds[i]) return false;
            }

            return true;
        }

        public override bool Equals(object obj) => obj is OneInput other && Equals(other);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add((int)this.CommandType);
            hash.Add(this.TargetUnitId);
            hash.Add(this.ConfigID);
            hash.Add(this.V3Position);
            hash.Add(this.ParentUnitId);
            hash.Add(this.V3TargetPos);
            if (this.UnitIds != null)
            {
                foreach (var id in this.UnitIds)
                    hash.Add(id);
            }

            return hash.ToHashCode();
        }

        public static bool operator ==(OneInput a, OneInput b) => a.Equals(b);
        public static bool operator !=(OneInput a, OneInput b) => !a.Equals(b);

        public override string ToString()
        {
            return $"Type:{this.CommandType} TargetUnitId:{this.TargetUnitId} " +
                    $"ParentUnitId:{this.ParentUnitId} " +
                    $"ConfigID:{this.ConfigID} V3Position:({this.V3Position.x},{this.V3Position.y},{this.V3Position.z}) " +
                    $"V3TargetPos:({this.V3TargetPos.x},{this.V3TargetPos.y},{this.V3TargetPos.z}) " +
                    $"Units:[{string.Join(",", this.UnitIds ?? Array.Empty<long>())}]";
        }
    }
}