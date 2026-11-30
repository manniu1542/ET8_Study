namespace ET
{
    ///<summary>Buff类型</summary>
    public static class BuffType
    {
        ///<summary>停滞</summary>
        public const int Stagnate = 0;
        ///<summary>速度变化</summary>
        public const int SpeedChange = 1;
        ///<summary>禁止</summary>
        public const int Prohibit = 3;
        ///<summary>伤害</summary>
        public const int Hurt = 4;
        ///<summary>加血</summary>
        public const int AddLife = 5;
        ///<summary>能量变化</summary>
        public const int EnergyChange = 6;
        ///<summary>无敌</summary>
        public const int Invincible = 7;
        ///<summary>体积变化</summary>
        public const int VolumeChange = 8;
        ///<summary>免疫护盾</summary>
        public const int ImmuneShield = 9;
        ///<summary>伤害护盾</summary>
        public const int DamageShield = 10;
        ///<summary>净化</summary>
        public const int Purify = 11;
        ///<summary>遮挡视线UI</summary>
        public const int OcclusionUI = 12;
        ///<summary>魅惑</summary>
        public const int Charm = 13;
        ///<summary>变形</summary>
        public const int ModelChange = 14;
        ///<summary>震屏</summary>
        public const int Shake = 15;
        ///<summary>眩晕</summary>
        public const int Vertigo = 16;
        ///<summary>死亡黑屏</summary>
        public const int BlankScreen = 21;
        ///<summary>混乱</summary>
        public const int Chaos = 22;

        public static bool IsResetBuff(int bufftype)
        {
            if (bufftype == SpeedChange || bufftype == Shake || bufftype == Hurt || bufftype == AddLife || bufftype == EnergyChange || bufftype == Purify)
                return false;
            return true;
        }

        public static bool IsDerogationBuff(int bufftype)
        {
            if (bufftype == AddLife || bufftype == Invincible || bufftype == ImmuneShield || bufftype == Purify || bufftype == DamageShield)
                return false;
            return true;
        }

        public static bool IsImmuneBuff(int bufftype)
        {
            if (bufftype == Stagnate || bufftype == Vertigo || bufftype == Prohibit || bufftype == VolumeChange || bufftype == OcclusionUI || bufftype == ModelChange || bufftype == Charm || bufftype == Shake || bufftype == Chaos)
                return true;
            return false;
        }

        public static bool IsDamageShield(int bufftype)
        {
            return bufftype == Hurt;
        }
    }
}
