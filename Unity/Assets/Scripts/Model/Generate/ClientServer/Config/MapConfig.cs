using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;
using System.ComponentModel;

namespace ET
{
    [Config]
    public partial class MapConfigCategory : Singleton<MapConfigCategory>, IMerge
    {
        [BsonElement]
        [BsonDictionaryOptions(DictionaryRepresentation.ArrayOfArrays)]
        private Dictionary<int, MapConfig> dict = new();
		
        public void Merge(object o)
        {
            MapConfigCategory s = o as MapConfigCategory;
            foreach (var kv in s.dict)
            {
                this.dict.Add(kv.Key, kv.Value);
            }
        }
		
        public MapConfig Get(int id)
        {
            this.dict.TryGetValue(id, out MapConfig item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (MapConfig)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, MapConfig> GetAll()
        {
            return this.dict;
        }

        public MapConfig GetOne()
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

	public partial class MapConfig: ProtoObject, IConfig
	{
		/// <summary>主键</summary>
		public int Id { get; set; }
		/// <summary>地图名</summary>
		public string Name { get; set; }
		/// <summary>宽度</summary>
		public int Width { get; set; }
		/// <summary>高度</summary>
		public int Height { get; set; }
		/// <summary>格子大小</summary>
		public int CellSize { get; set; }
		/// <summary>世界坐标到格子坐标系的X向量</summary>
		public int OriginX { get; set; }
		/// <summary>世界坐标到格子坐标系的Y向量</summary>
		public int OriginZ { get; set; }
		/// <summary>障碍数量</summary>
		public int ObstacleCount { get; set; }
		/// <summary>障碍坐标(x,y交替)</summary>
		public int[] Obstacles { get; set; }
		/// <summary>玩家初始点（x,y交替）</summary>
		public int[] PlayerInitPos { get; set; }

	}
}
