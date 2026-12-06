namespace ET
{
    /// <summary>
    /// LSUnit 的配置 Id：所有建筑、士兵、子弹都通过 ConfigId 区分，不再使用派生类型。
    /// </summary>
    public static class LSUnitConfigId
    {
        public const int None = 0;

        /// <summary>基地</summary>
        public const int Base = 1;
        /// <summary>兵营</summary>
        public const int Spawner = 2;
        /// <summary>资源建筑</summary>
        public const int ResourceGenerator = 3;

        /// <summary>近战士兵</summary>
        public const int Melee = 101;
        /// <summary>远程士兵</summary>
        public const int Ranged = 102;

        /// <summary>子弹</summary>
        public const int Projectile = 201;

        /// <summary>输入命令里的 TaskID(1/2) 转成 LSUnit 配置 Id。</summary>
        public static int FromProduceConfigId(int produceConfigId)
        {
            return produceConfigId == 2 ? Ranged : Melee;
        }

        /// <summary>LSUnit 配置 Id 转回生产组件使用的配置 Id。</summary>
        public static int ToProduceConfigId(int configId)
        {
            return configId == Ranged ? 2 : 1;
        }
    }
}
