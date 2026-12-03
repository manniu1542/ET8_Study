namespace ET
{
    public static class LSHealthSystem
    {
        public static void Damage(LSHealthComponent self, int damage)
        {
            if (self == null || self.IsDead || damage <= 0)
            {
                return;
            }
            self.CurHp -= damage;
            if (self.CurHp <= 0)
            {
                self.CurHp = 0;
                self.IsDead = true;
            }
        }
    }
}
