namespace ET.Client
{
    [Event(SceneType.Room)]
    public class UnitEvent_HpChange_RefreshUI : AEvent<Room, UnitEvent_HpChange>
    {
        protected override async ETTask Run(Room room, UnitEvent_HpChange args)
        {
          
            if (room == null)
            {
                return;
            }

            LSUnitViewComponent scrPlayerView = room.GetComponent<LSUnitViewComponent>();
            if (scrPlayerView == null)
            {
                return;
            }

            scrPlayerView.GetChild<LSUnitView>(args.unitId)?
                    .GetComponent<LSHealthViewComponent>()?.UpdateHp(args.CurHp,args.MaxHp);

         
            await ETTask.CompletedTask;
        }
    }
}