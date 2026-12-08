using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    ///<summary>GameObject 对象池</summary>
    [ComponentOf]
    public class GamePoolViewComponent : Entity, IAwake, IDestroy
    {
     
        ///<summary>Game对象容器</summary>
        public Dictionary<string, Queue<GameObject>> DicObject = new Dictionary<string, Queue<GameObject>>();
        ///<summary>回收后对象的父节点</summary>
        public Transform PoolRoot;
        ///<summary>正在使用的Obj缓存Key</summary>
        public Dictionary<GameObject, string> DicObjectKey = new Dictionary<GameObject, string>();
    }
}