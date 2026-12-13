using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    /// <summary>碰撞表现组件：挂在带 Collider 的 LSUnitView 上。</summary>
    [ComponentOf(typeof(LSUnitView))]
    public class LSCollisionViewComponent : Entity, IAwake<GameObject,LSCollisionComponent>, ILSRollback, IDestroy
    {

        /// <summary>对应的 Unity 碰撞体，仅用于表现层同步。</summary>
        public EntityRef<LSCollisionComponent> Collider;

        public GameObject renderGO;

    }
}
