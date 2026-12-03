using System;
using System.Collections.Generic;
using Lockstep.Collision;
using Lockstep.Math;
using MemoryPack;

namespace ET
{
    ///<summary>碰撞触发回调集合（以普通类承载，避免实体内声明委托成员）</summary>
    [EnableClass]
    public class CollisionTriggerCallbacks
    {
        public Action<CollisionComponent, CollisionComponent> OnTriggerEnter;
        public Action<CollisionComponent, CollisionComponent> OnTriggerStay;
        public Action<CollisionComponent, CollisionComponent> OnTriggerExit;
    }

    ///<summary>碰撞组件</summary>
    [MemoryPackable]
    public partial class CollisionComponent : LSEntity, IAwake<CollisionInfo, bool, LVector3>, ISerializeToEntity, IDestroy
    {
        ///<summary>静态</summary>
        public bool IsStatic;
        ///<summary>孩碰撞</summary>
        public bool IsChild;
        ///<summary>局部坐标</summary>
        public LVector3 Local;
        ///<summary>类型</summary>
        public int Type;
        ///<summary>包裹器</summary>
        [MemoryPackIgnore]
        public Sphere BoundSphere { get; set; }
        ///<summary>碰撞体</summary>
        [MemoryPackIgnore]
        public BaseShape Collider { get; set; }
        ///<summary>是否启用</summary>
        public bool IsEnabled;
        ///<summary>位置信息</summary>
        [MemoryPackIgnore]
        public TransformComponent Transform { get; set; }

        ///<summary>触发中的所有碰撞器</summary>
        [MemoryPackIgnore]
        public List<CollisionComponent> OnTriggers { get; set; } = new List<CollisionComponent>();

        ///<summary>当前帧所有碰撞器</summary>
        [MemoryPackIgnore]
        public List<CollisionComponent> FrameOnTriggers { get; set; } = new List<CollisionComponent>();

        ///<summary>触发回调</summary>
        [MemoryPackIgnore]
        public CollisionTriggerCallbacks Callbacks { get; set; } = new CollisionTriggerCallbacks();
    }
}
