using System;
using Lockstep.Math;
using UnityEngine;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSPlayerComponentView))]
    [LSEntitySystemOf(typeof(LSPlayerComponentView))]
    [FriendOf(typeof(LSPlayerComponentView))]
    public static partial class LSPlayerComponentViewSystem
    {
        [EntitySystem]
        private static void Awake(this ET.LSPlayerComponentView self)
        {
            self.SyncPlayers();
        }

        [EntitySystem]
        private static void Destroy(this ET.LSPlayerComponentView self)
        {
        }

        [LSEntitySystem]
        private static void LSRollback(this LSPlayerComponentView self)
        {
            self.SyncPlayers();

        }

        public static void SyncPlayers(this LSPlayerComponentView self)
        {
            Room room = self.Room();
            if (room == null || room.LSWorld == null)
            {
                return;
            }

            LSPlayerComponent playerComponent = room.LSWorld.GetComponent<LSPlayerComponent>();
            if (playerComponent == null)
            {
                return;
            }
     
            PlayerComponent localPlayerComponent = self.Root().GetComponent<PlayerComponent>();
            self.PlayerID = localPlayerComponent.MyId;
            foreach (long playerId in room.PlayerIds)
            {
                LSPlayer player = playerComponent.GetChild<LSPlayer>(playerId);
                if (player == null)
                {
                    continue;
                }

                LSPlayerView view = self.GetChild<LSPlayerView>(playerId);
                if (view == null)
                {
                    view = self.AddChildWithId<LSPlayerView, LSPlayer>(playerId, player);
                }
                else
                {
                    view.Player = player;
                }
              
                EventSystem.Instance.Publish(room, new LSPlayerResChanged()
                {
                    PlayerId = player.Id,
                    ResourcesCount = player.ResourcesCount
                });
            }
        }

        public static bool IsLocal(this LSPlayerComponentView self, long playerID)
        {
            return self.PlayerID == playerID;
        }
    }
}