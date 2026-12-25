using UnityEngine;
using UnityEngine.UI;

namespace ET.Client
{
    [FriendOf(typeof(UILSRoomComponent))]
    [Event(SceneType.Room)]
    public class LSPlayerResult_RefreshUI : AEvent<Room, LSPlayerResult>
    {
        protected override async ETTask Run(Room room, LSPlayerResult args)
        {
            
            if (room == null)
            {
                return;
            }
           
            LSPlayerComponentView scrPlayerView = room.GetComponent<LSPlayerComponentView>();
            if (scrPlayerView == null || !scrPlayerView.IsLocal(args.PlayerId))
            {
                return;
            }
            UIComponent uiComponent = room.GetComponent<UIComponent>();
            UI ui = uiComponent == null ? null : uiComponent.Get(UIType.UILSRoom);
            GameObject gameOver = ui?.GetComponent<UILSRoomComponent>()?.GOGameOver;
            if (gameOver != null)
            {
                gameOver.transform.GetComponentInChildren<Text>().text =args.IsWin? "游戏胜利":"游戏失败";
                gameOver.SetActive(true);
            }

            await ETTask.CompletedTask;
        }
    }
}
