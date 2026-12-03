namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [EntitySystemOf(typeof(LSGameStateSystemComponent))]
    [LSEntitySystemOf(typeof(LSGameStateSystemComponent))]
    public static partial class LSGameStateSystem
    {
        [EntitySystem]
        private static void Awake(this LSGameStateSystemComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSGameStateSystemComponent self)
        {
            if (self.GameResult != 0)
            {
                return;
            }
            LSUnitComponent unitComponent = self.LSWorld().GetComponent<LSUnitComponent>();
            if (unitComponent == null)
            {
                return;
            }

            bool playerBaseAlive = false;
            bool enemyBaseAlive = false;
            foreach (long id in unitComponent.Children.Keys)
            {
                LSBuilding building = unitComponent.GetChild<LSBuilding>(id);
                if (building == null || building.GetComponent<LSBaseComponent>() == null)
                {
                    continue;
                }
                LSHealthComponent health = building.GetComponent<LSHealthComponent>();
                if (health == null || health.IsDead)
                {
                    continue;
                }
                // if (building.Faction == 0)
                // {
                //     playerBaseAlive = true;
                // }
                // else
                // {
                //     enemyBaseAlive = true;
                // }
            }

            if (!playerBaseAlive)
            {
                self.GameResult = 2;
            }
            else if (!enemyBaseAlive)
            {
                self.GameResult = 1;
            }
        }
    }
}
