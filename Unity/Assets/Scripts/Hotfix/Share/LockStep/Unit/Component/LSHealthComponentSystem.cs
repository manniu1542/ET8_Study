namespace ET
{
    [EntitySystemOf(typeof(LSHealthComponent))]
    public static partial class LSHealthComponentSystem
    {
        [LSUnitComponent("Health")]
        public class LSHealthComponentCreator : ALSUnitComponentCreator<LSHealthComponent>
        {
            public override LSHealthComponent CreateComponent(LSUnit unit, LSUnitCreateInfo info)
            {
              return unit.AddComponent<LSHealthComponent>();
            }

            public override void InitBuild(LSHealthComponent cpt, LSUnitCreateInfo info, BuildConfig config)
            {
                cpt.CurHp = config.HP;
                cpt.MaxHp = config.HP;
            }

            public override void InitSoldier(LSHealthComponent cpt, LSUnitCreateInfo info, SoldierConfig config)
            {
                cpt.CurHp = config.HP;
                cpt.MaxHp = config.HP;
            }

      
        }

        [EntitySystem]
        public static void Awake(this LSHealthComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSHealthComponent self)
        {
            self.MaxHp = 0;
            self.CurHp = 0;
        }

  
        public static void Damage(this LSHealthComponent self, int damage)
        {
            if (self == null || self.IsDead || damage <= 0)
            {
                return;
            }

            self.CurHp -= damage;
            if (self.CurHp <= 0)
            {
                self.CurHp = 0;
                EventSystem.Instance.Publish(self.LSWorld(),new UnitEvent_AddDestroy()
                {
                    unitId =  self.Parent.Id
                });
            }
            else
            {
                EventSystem.Instance.Publish(self.LSWorld().Parent.Room(),new UnitEvent_HpChange()
                {
                    unitId =  self.Parent.Id,
                    MaxHp =  self.MaxHp,
                    CurHp =   self.CurHp
                });
            }
        }
    }
}