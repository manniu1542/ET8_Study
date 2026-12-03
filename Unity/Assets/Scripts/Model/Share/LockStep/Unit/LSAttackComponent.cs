using Lockstep.Math;
using MemoryPack;

namespace ET
{
    /// <summary>攻击组件：挂在 LSArmyUnit / 可攻击建筑上。</summary>
    [MemoryPackable]
    public partial class LSAttackComponent : LSEntity, IAwake, ISerializeToEntity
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
