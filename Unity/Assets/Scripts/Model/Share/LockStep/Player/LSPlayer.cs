using System;
using System.Collections.Generic;
using Lockstep.Math;
using MemoryPack;
using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
    [ChildOf(typeof(LSPlayerComponent))]
    [MemoryPackable]
    public partial class LSPlayer : LSEntity, IAwake<int,int,bool>, ISerializeToEntity,IDestroy
    {
        //资源数量
        public int ResourcesCount
        {
            get;
            set;
        }

        /// <summary>
        /// 位置序号
        /// </summary>
        public int Seq
        {
            get;
            set;
        }
        /// <summary>
        /// 当前的建筑
        /// </summary>
        public List<long> listBuilds;

        /// <summary>
        /// 所有单位
        /// </summary>
        public List<long> listUnits;
        //是否存活（玩家主机地死亡了，玩家投降了）
        public bool IsAlive
        {
            get;
            set;
        }
    }

}