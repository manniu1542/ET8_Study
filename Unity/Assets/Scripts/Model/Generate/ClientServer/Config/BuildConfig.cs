using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;
using System.ComponentModel;

namespace ET
{
    [Config]
    public partial class BuildConfigCategory : Singleton<BuildConfigCategory>, IMerge
    {
        [BsonElement]
        [BsonDictionaryOptions(DictionaryRepresentation.ArrayOfArrays)]
        private Dictionary<int, BuildConfig> dict = new();
		
        public void Merge(object o)
        {
            BuildConfigCategory s = o as BuildConfigCategory;
            foreach (var kv in s.dict)
            {
                this.dict.Add(kv.Key, kv.Value);
            }
        }
		
        public BuildConfig Get(int id)
        {
            this.dict.TryGetValue(id, out BuildConfig item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (BuildConfig)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, BuildConfig> GetAll()
        {
            return this.dict;
        }

        public BuildConfig GetOne()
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

	public partial class BuildConfig: ProtoObject, IConfig
	{
		/// <summary>主键</summary>
		public int Id { get; set; }
		/// <summary>位置大小x</summary>
		public int scaleX { get; set; }
		/// <summary>位置大小Y</summary>
		public int scaleY { get; set; }
		/// <summary>位置大小z</summary>
		public int scaleZ { get; set; }
		/// <summary>血量</summary>
		public int HP { get; set; }
		/// <summary>生产价值</summary>
		public int CreateValue { get; set; }
		/// <summary>生成单位</summary>
		public int SpawnerUnit { get; set; }
		/// <summary>生成单位帧间隔</summary>
		public int SpawnerInterval { get; set; }
		/// <summary>每次生成资源数量</summary>
		public int ResCreaterCount { get; set; }
		/// <summary>刷新资源间隔帧的数量</summary>
		public int ResInterval { get; set; }

	}
}
