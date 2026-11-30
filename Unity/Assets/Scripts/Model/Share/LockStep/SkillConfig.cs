using System;
using System.Collections.Generic;

namespace ET
{
    ///<summary>技能配置（脚手架：沿用 SSR2 的 Get 接口）</summary>
    [EnableClass]
    public class SkillConfig
    {
        public int Id { get; set; }
        public int SkillType { get; set; }
        public int[] BuffId { get; set; }
        public int ReleaseObjType { get; set; }
        public int OwnScope { get; set; }
        public int LinearRange { get; set; }
        public int Consume { get; set; }
        public double CD { get; set; }
        public int IsBallistic { get; set; }
        public int[] skillSimp { get; set; }
    }

    [EnableClass]
    public class SkillConfigCategory
    {
        [StaticField]
        public static SkillConfigCategory Instance = new SkillConfigCategory();

        private readonly Dictionary<int, SkillConfig> dict = new Dictionary<int, SkillConfig>();

        public void Add(SkillConfig config)
        {
            this.dict[config.Id] = config;
        }

        public void Merge(IEnumerable<SkillConfig> configs)
        {
            foreach (SkillConfig config in configs)
            {
                this.Add(config);
            }
        }

        public SkillConfig Get(int id)
        {
            if (!this.dict.TryGetValue(id, out SkillConfig item))
            {
                throw new Exception($"配置找不到，配置表名: {nameof(SkillConfig)}，配置id: {id}");
            }
            return item;
        }

        public Dictionary<int, SkillConfig> GetAll()
        {
            return this.dict;
        }
    }
}
