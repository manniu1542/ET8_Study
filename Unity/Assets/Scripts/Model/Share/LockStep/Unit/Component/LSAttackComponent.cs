using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>攻击组件：挂在可攻击的 LSUnit 上。</summary>
    [ComponentOf(typeof(LSUnit))]
    [MemoryPackable]
    public partial class LSAttackComponent : LSEntity, IAwake, ISerializeToEntity,IDestroy
    {
        /// <summary>射程</summary>
        public LFloat AttackRange { get; set; }
        /// <summary>攻击间隔（帧）</summary>
        public int AttackIntervalFrame { get; set; }
        /// <summary>上次攻击帧</summary>
        public int LastAttackFrame { get; set; }
        /// <summary>伤害</summary>
        public int Damage { get; set; }
        /// <summary>远程攻击时生成的子弹配置 Id</summary>
        public int ProjectileConfigId { get; set; }
    }
}
