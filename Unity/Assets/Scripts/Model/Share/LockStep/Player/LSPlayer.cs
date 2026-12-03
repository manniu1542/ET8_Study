using System;
using Lockstep.Math;
using MemoryPack;
using MongoDB.Bson.Serialization.Attributes;

namespace ET
{
    [ChildOf(typeof(LSPlayerComponent))]
    [MemoryPackable]
    public partial class LSPlayer : LSEntity, IAwake, ISerializeToEntity
    {
        //资源数量
        public int ResourcesCount
        {
            get;
            set;
        }

        
        
    }

}