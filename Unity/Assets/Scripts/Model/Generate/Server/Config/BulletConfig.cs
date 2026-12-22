using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;
using System.ComponentModel;

namespace ET
{
    [Config]
    public partial class BulletConfigCategory : Singleton<BulletConfigCategory>, IMerge
    {
        [BsonElement]
        [BsonDictionaryOptions(DictionaryRepresentation.ArrayOfArrays)]
        private Dictionary<int, BulletConfig> dict = new();
		
        public void Merge(object o)
        {
            BulletConfigCategory s = o as BulletConfigCategory;
            foreach (var kv in s.dict)
            {
                this.dict.Add(kv.Key, kv.Value);
            }
        }
		
        public BulletConfig Get(int id)
        {
            this.dict.TryGetValue(id, out BulletConfig item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (BulletConfig)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, BulletConfig> GetAll()
        {
            return this.dict;
        }

        public BulletConfig GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            
            var enumerator = this.dict.Values.GetEnumerator();
            enumerator.MoveNext();
            return enumerator.Current; 
        }
    }

	public partial class BulletConfig: ProtoObject, IConfig
	{
		/// <summary>主键</summary>
		public int Id { get; set; }
		/// <summary>资源名</summary>
		public string Res { get; set; }
		/// <summary>攻击伤害</summary>
		public int HP { get; set; }
		/// <summary>移动速度</summary>
		public int MoveSpeed { get; set; }
		/// <summary>存活多少帧</summary>
		public int LiveFrameCount { get; set; }
		/// <summary>玩家初始点（x,y交替）</summary>
		public int[] PlayerInitPos { get; set; }

	}
}
