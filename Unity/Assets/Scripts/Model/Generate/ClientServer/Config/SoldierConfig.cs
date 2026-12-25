using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;
using System.ComponentModel;

namespace ET
{
    [Config]
    public partial class SoldierConfigCategory : Singleton<SoldierConfigCategory>, IMerge
    {
        [BsonElement]
        [BsonDictionaryOptions(DictionaryRepresentation.ArrayOfArrays)]
        private Dictionary<int, SoldierConfig> dict = new();
		
        public void Merge(object o)
        {
            SoldierConfigCategory s = o as SoldierConfigCategory;
            foreach (var kv in s.dict)
            {
                this.dict.Add(kv.Key, kv.Value);
            }
        }
		
        public SoldierConfig Get(int id)
        {
            this.dict.TryGetValue(id, out SoldierConfig item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (SoldierConfig)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, SoldierConfig> GetAll()
        {
            return this.dict;
        }

        public SoldierConfig GetOne()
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

	public partial class SoldierConfig: ProtoObject, IConfig
	{
		/// <summary>主键</summary>
		public int Id { get; set; }
		/// <summary>建筑名</summary>
		public string Name { get; set; }
		/// <summary>资源名</summary>
		public string Res { get; set; }
		/// <summary>移动速度（单位是1000=1米）</summary>
		public int MoveSpeed { get; set; }
		/// <summary>血量</summary>
		public int HP { get; set; }
		/// <summary>攻击伤害</summary>
		public int AttackValue { get; set; }
		/// <summary>攻击冷却</summary>
		public int AttackInterval { get; set; }
		/// <summary>生产价值</summary>
		public int CreateValue { get; set; }
		/// <summary>攻击的Unit</summary>
		public int AttackUnit { get; set; }
		/// <summary>攻击范围</summary>
		public int AttackRange { get; set; }
		/// <summary>玩家初始点（x,y交替）</summary>
		public int[] PlayerInitPos { get; set; }

	}
}
