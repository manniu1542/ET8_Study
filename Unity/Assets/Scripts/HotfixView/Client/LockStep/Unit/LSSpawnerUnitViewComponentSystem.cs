namespace ET.Client
{
    [LSUnitComponentView("SpawnerUnit")]
    [FriendOfAttribute(typeof(ET.LSUnitView))]
    public class LSSpawnerUnitViewComponentCreator : ALSUnitComponentViewCreator<LSSpawnerUnitViewComponent>
    {
        public override LSSpawnerUnitViewComponent CreateComponent(LSUnitView view)
        {
            return view.AddComponent<LSSpawnerUnitViewComponent>();
        }
    }

    [EntitySystemOf(typeof(LSSpawnerUnitViewComponent))]
    [LSEntitySystemOf(typeof(LSSpawnerUnitViewComponent))]
    [FriendOf(typeof(LSSpawnerUnitViewComponent))]
    public static partial class LSSpawnerUnitViewComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSSpawnerUnitViewComponent self)
        {
        }

        [LSEntitySystem]
        private static void LSRollback(this LSSpawnerUnitViewComponent self)
        {
            LSUnitView view = self.GetParent<LSUnitView>();
            LSUnit unit = view?.GetUnit();
            LSSpawnerUnitComponent spawner = unit?.GetComponent<LSSpawnerUnitComponent>();
            if (spawner == null)
            {
                return;
            }

            self.SpawnUnitConfigId = spawner.SpawnUnitConfigId;
            self.SpawnIntervalFrame = spawner.SpawnIntervalFrame;
            self.TimerFrame = spawner.TimerFrame;
            self.QueueCount = spawner.QueueCount;
        }
    }
}
