using System;
using System.Collections.Generic;
using System.IO;

namespace ET
{
    /// <summary>
    /// 帧缓冲区（用于存储帧数据、快照、哈希值）
    /// 典型应用场景：帧同步游戏中，每一帧需要保存玩家输入、游戏状态快照以及校验用的哈希值
    /// </summary>
    public class FrameBuffer : Object
    {
        // 当前能保存的最大帧号（动态向前推进）
        public int MaxFrame { get; private set; }

        // 每一帧的输入集合（例如：玩家操作指令）网络帧消息 (一帧消息存储的当前所有玩家的操作输入)
        private readonly List<OneFrameInputs> frameInputs;

        // 每一帧的游戏状态快照（序列化的内存数据）
        private readonly List<MemoryBuffer> snapshots;

        // 每一帧对应的哈希值（用于帧校验、防止不同步） idex表示帧号，存储的是真快照的 字节流数据的缓存。byte[]得到该帧的哈希值。该帧输入的唯一值。
        private readonly List<long> hashs;

        private Room roomDebug;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="frame">起始帧号</param>
        /// <param name="capacity"></param>
        public FrameBuffer(Room roomDebug,int frame = -1, int capacity = LSConstValue.FrameBufferFrameSize)
        {
            this.roomDebug = roomDebug;
            //使求余可以达成环形      不-1  就会造成 （++this.MaxFrame） % capacity  有bug
            this.MaxFrame = frame + capacity  ;

            this.frameInputs = new List<OneFrameInputs>(capacity);
            this.snapshots = new List<MemoryBuffer>(capacity);
            this.hashs = new List<long>(capacity);
            // 预先分配好所有缓冲区，避免运行时GC压力
            for (int i = 0; i < this.snapshots.Capacity; ++i)
            {
                this.hashs.Add(0); // 初始化哈希值
                this.frameInputs.Add(OneFrameInputs.Create()); // 创建输入对象

                // 初始化每帧的快照内存缓冲区（默认 10KB）
                MemoryBuffer memoryBuffer = new(10240);
                // 把长度设置为0 ，如果是对象池中哪的可能lenth没有被重置
                memoryBuffer.SetLength(0);
                //把游标重置到开头  防止MemoryBuffer从对象池中那
                memoryBuffer.Seek(0, SeekOrigin.Begin);
                this.snapshots.Add(memoryBuffer);
            }
        }

        /// <summary>
        /// 设置某一帧的哈希值（用于校验一致性）
        /// </summary>
        public void SetHash(int frame, long hash)
        {
            EnsureFrame(frame);
            this.hashs[frame % this.frameInputs.Capacity] = hash;
        }

        /// <summary>
        /// 获取某一帧的哈希值
        /// </summary>
        public long GetHash(int frame)
        {
            EnsureFrame(frame);
            return this.hashs[frame % this.frameInputs.Capacity];
        }

        /// <summary>
        /// 检查某一帧是否合法（不能小于0，不能超过最大帧）
        /// </summary>
        public bool CheckFrame(int frame)
        {
            if (frame < 0)
            {
                return false;
            }

            if (frame > this.MaxFrame)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 确保帧合法，否则抛异常
        /// </summary>
        private void EnsureFrame(int frame)
        {
            if (!CheckFrame(frame))
            {
                //1.造成的原因大概是本地逻辑帧不运行造成的bug，可能是在这之前就报错了。
                LSLog.Error(this.roomDebug.LSWorld,"超过设定上限缓存最大帧了,可能是本地逻辑帧不运行，或者异端的消息帧远大于本地帧了需要进行重连操作！");
                // throw new Exception($"frame out: {frame}, maxframe: {this.MaxFrame}");
            }
        }

        /// <summary>
        /// 获取某一帧的输入（玩家操作）
        /// </summary>
        public OneFrameInputs FrameInputs(int frame)
        {
            EnsureFrame(frame);
            OneFrameInputs oneFrameInputs = this.frameInputs[frame % this.frameInputs.Capacity];
            return oneFrameInputs;
        }

        /// <summary>
        /// 环形清理帧
        /// </summary>
        public void MoveForward(int frame)
        {
            //  环形快照 持有数量,  如果预先的帧
            if (this.MaxFrame - frame > LSConstValue.FrameBufferClearRemainSign)
            {
                return;
            }

            // 推进一帧    
            ++this.MaxFrame;

            // 清理该帧对应的输入数据（为新帧复用）
            OneFrameInputs oneFrameInputs = this.FrameInputs(this.MaxFrame);
            oneFrameInputs.Inputs.Clear();
        }

        /// <summary>
        /// 获取某一帧的状态快照     （获取完之后就会设置SaveLSWorld 帧快照。并把快照的内容设置 hash值）
        /// </summary>
        public MemoryBuffer Snapshot(int frame)
        {
            EnsureFrame(frame);
            MemoryBuffer memoryBuffer = this.snapshots[frame % this.snapshots.Capacity];
            return memoryBuffer;
        }
    }
}