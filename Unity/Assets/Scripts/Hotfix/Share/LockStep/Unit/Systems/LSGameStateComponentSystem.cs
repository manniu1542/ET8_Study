using System.Collections.Generic;

namespace ET
{
    [FriendOf(typeof(LSUnitComponent))]
    [FriendOf(typeof(LSPlayerComponent))]
    [FriendOf(typeof(LSPlayer))]
    [EntitySystemOf(typeof(LSGameStateComponent))]
    [LSEntitySystemOf(typeof(LSGameStateComponent))]
    public static partial class LSGameStateComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSGameStateComponent self)
        {
            Room room = self.LSWorld().Parent.IScene as Room;
            if (room == null)
            {
                return;
            }

            self.PlayerIds.Clear();
            self.PlayerIds.AddRange(room.PlayerIds);
        }

        [LSEntitySystem]
        private static void LSUpdate(this LSGameStateComponent self)
        {
            if (self.PlayerIds == null || self.PlayerIds.Count == 0)
            {
                return;
            }

            LSWorld world = self.LSWorld();
            LSPlayerComponent playerComponent = world.GetComponent<LSPlayerComponent>();
            LSUnitComponent unitComponent = world.GetComponent<LSUnitComponent>();
            if (playerComponent == null || unitComponent == null)
            {
                return;
            }

            Room room = world.Parent.IScene as Room;
            if (room == null)
            {
                return;
            }

            int count = 0;
            LSPlayer winPlayer = null;
            foreach (long playerId in self.PlayerIds)
            {
                LSPlayer player = playerComponent.GetChild<LSPlayer>(playerId);
                if (player == null)
                {
                    continue;
                }
                //玩家存活，没有完成游戏。
                if (player.IsAlive && !player.IsFinishGame)
                {
                   
                   //游戏失败了
                    if (player.IsGameLose())
                    {
                        player.SetGameLose();
                    
                        self.LSWorld().GetComponent<LSUnitDestroyComponent>().AddRemovePlayerAllUnit(player);
                        EventSystem.Instance.Publish(room, new LSPlayerResult()
                        {
                            IsWin = false,
                            PlayerId = playerId,
                        });
                    }
                    else
                    {
                        winPlayer = player;
                    }
                }
                else
                {
                    count++;
                }
                    
           
            }

            if (count == self.PlayerIds.Count - 1 && winPlayer != null)
            {
                winPlayer.SetGameWin();
                EventSystem.Instance.Publish(room, new LSPlayerResult()
                {
                    IsWin = true,
                    PlayerId = winPlayer.Id,
                });
            }
            
        }
    }
}