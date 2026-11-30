using System;
using System.Collections.Generic;

namespace ET
{
    ///<summary>Buff配置（脚手架：沿用 SSR2 的 Get 接口，数据可在后续接入配置表加载）</summary>
    [EnableClass]
    public class BuffConfig
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Explain { get; set; }
        public int BuffType { get; set; }
        public double Duration { get; set; }
        public double AffectValue { get; set; }
        public string Effect { get; set; }
        public string Icon { get; set; }
        public string Pos { get; set; }
    }

    [EnableClass]
    public class BuffConfigCategory
    {
        [StaticField]
        public static BuffConfigCategory Instance = new BuffConfigCategory();

        private readonly Dictionary<int, BuffConfig> dict = new Dictionary<int, BuffConfig>();

        public void Add(BuffConfig config)
        {
            this.dict[config.Id] = config;
        }

        public void Merge(IEnumerable<BuffConfig> configs)
        {
            foreach (BuffConfig config in configs)
            {
                this.Add(config);
            }
        }

        public BuffConfig Get(int id)
        {
            if (!this.dict.TryGetValue(id, out BuffConfig item))
            {
                throw new Exception($"配置找不到，配置表名: {nameof(BuffConfig)}，配置id: {id}");
            }
            return item;
        }

        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, BuffConfig> GetAll()
        {
            return this.dict;
        }
    }
}
