using System;
using System.Collections.Generic;
using Lockstep.Collision;
using Lockstep.Math;
using MemoryPack;

namespace ET
{
    public enum LSCollisionType
    {
        Enter,
        Stay,
        Exit
    }

    ///<summary>碰撞组件</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSCollisionComponent : LSEntity, IAwake, ISerializeToEntity, IDestroy
    {
        ///<summary>静态</summary>
        public bool IsStatic;
        // ///<summary>孩碰撞</summary>
        // public bool IsChild;
        // ///<summary>局部坐标</summary>
        // public LVector3 Local;
        // ///<summary>类型</summary>
        // public int Type;
        
        ///<summary>包裹器</summary>
        public Sphere BoundSphere { get; set; }
        ///<summary>碰撞体</summary>

        public BaseShape Collider { get; set; }
        ///<summary>是否启用</summary>
        public bool IsEnabled;
        /// <summary>
        /// 是否触发回调
        /// </summary>
        public bool IsTriggerCB;
      
        ///<summary>触发中的所有碰撞器</summary>
        public List<long> OnTriggers { get; set; } = new List<long>();

        ///<summary>当前帧所有碰撞器</summary>
        public List<long> FrameOnTriggers { get; set; } = new List<long>();

        ///<summary>位置信息</summary>
        [MemoryPackIgnore]
        private EntityRef<LSTransformComponent> _LsTransform;
        [MemoryPackIgnore]
        public LSTransformComponent LsTransform
        {
            get
            {
                if ((LSTransformComponent)_LsTransform == null)
                {
                    this._LsTransform = this.GetParent<LSUnit>().GetComponent<LSTransformComponent>();
                }
                return this._LsTransform;
            }
        }
    }
}
