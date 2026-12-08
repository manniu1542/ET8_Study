namespace ET.Client
{
    [Event(SceneType.Room)]
    public class LSPlayerResChanged_RefreshUI : AEvent<Room, LSPlayerResChanged>
    {
        protected override async ETTask Run(Room room, LSPlayerResChanged args)
        {
          
            if (room == null)
            {
                return;
            }

            LSPlayerComponentView scrPlayerView = room.GetComponent<LSPlayerComponentView>();
            if (scrPlayerView == null)
            {
                return;
            }

            if (!scrPlayerView.IsLocal(args.PlayerId))
            {
                return;
            }

            UIComponent uiComponent = room.GetComponent<UIComponent>();
            UI ui = uiComponent == null ? null : uiComponent.Get(UIType.UILSRoom);
            ui?.GetComponent<UILSRoomComponent>()?.RefreshResTxt(args.ResourcesCount);

            await ETTask.CompletedTask;
        }
    }
}