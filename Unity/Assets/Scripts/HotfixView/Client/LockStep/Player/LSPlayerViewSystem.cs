using System;
using Lockstep.Math;
using UnityEngine;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSPlayerView))]
    [LSEntitySystemOf(typeof(LSPlayerView))]
    [FriendOf(typeof(LSPlayerView))]
    public static partial class LSPlayerViewSystem
    {
        [EntitySystem]
        private static void Awake(this LSPlayerView self,LSPlayer player)
        {
            self.Player = player;
        }

        [LSEntitySystem]
        private static void LSRollback(this LSPlayerView self)
        {
         
            
        }

        [EntitySystem]
        private static void Update(this LSPlayerView self)
        {
            LSPlayer unit = self.GetPlayer();
            if (unit == null)
            {
                return;
            }
        }

        public static LSPlayer GetPlayer(this LSPlayerView self)
        {
            LSPlayer unit = self.Player;
            if (unit != null)
            {
                return unit;
            }

            self.Player = (self.IScene as Room).LSWorld.GetComponent<LSPlayerComponent>().GetChild<LSPlayer>(self.Id);
            return self.Player;
        }
    }
}