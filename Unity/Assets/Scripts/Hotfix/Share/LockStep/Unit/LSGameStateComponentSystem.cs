namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [EntitySystemOf(typeof(LSGameStateComponent))]
    [LSEntitySystemOf(typeof(LSGameStateComponent))]
    public static partial class LSGameStateComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSGameStateComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSGameStateComponent self)
        {
         
            // if (self.GameResult != 0)
            // {
            //     return;
            // }
            // LSUnitComponent unitComponent = self.LSWorld().GetComponent<LSUnitComponent>();
            // if (unitComponent == null)
            // {
            //     return;
            // }
            //
            // bool playerBaseAlive = false;
            // bool enemyBaseAlive = false;
            // foreach (long id in unitComponent.Children.Keys)
            // {
            //     LSUnit building = unitComponent.GetChild<LSUnit>(id);
            //     if (building == null || building.ConfigId != LSUnitConfigId.Base)
            //     {
            //         continue;
            //     }
            //     LSHealthComponent health = building.GetComponent<LSHealthComponent>();
            //     if (health == null || health.IsDead)
            //     {
            //         continue;
            //     }
            //     // if (building.Faction == 0)
            //     // {
            //     //     playerBaseAlive = true;
            //     // }
            //     // else
            //     // {
            //     //     enemyBaseAlive = true;
            //     // }
            // }
            //
            // if (!playerBaseAlive)
            // {
            //     self.GameResult = 2;
            // }
            // else if (!enemyBaseAlive)
            // {
            //     self.GameResult = 1;
            // }
        }
    }
}
