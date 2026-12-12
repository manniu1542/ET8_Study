using System;
using System.Collections.Generic;
using Lockstep.Math;

namespace ET
{
    [Event(SceneType.LockStepClient | SceneType.LockStepServer)]
    [FriendOfAttribute(typeof(ET.LSPlayer))]
    public class LSPlayerUnitEvent_Create : AEvent<LSWorld, UnitEvent_Create>
    {
        protected override async ETTask Run(LSWorld root, UnitEvent_Create args)
        {

         
            var scr = root.GetComponent<LSPlayerComponent>();
            var player = scr.GetChild<LSPlayer>(args.playerId);
            if (args.type == LSUnitType.Build)
            {
                player.listBuilds.Add(args.unitId);
            }
            player.listUnits.Add(args.unitId);

            await ETTask.CompletedTask;
        }
    }

    [EntitySystemOf(typeof(LSPlayer))]
    [LSEntitySystemOf(typeof(LSPlayer))]
    [FriendOfAttribute(typeof(ET.LSPlayer))]
    public static partial class LSPlayerSystem
    {
        [EntitySystem]
        private static void Awake(this LSPlayer self, int res, int seq, bool isAlive)
        {
            self.Seq = seq;
            self.ResourcesCount = res;
            self.IsAlive = isAlive;
            self.listBuilds = new List<long>();
            self.listUnits = new List<long>();

           
        }

        [EntitySystem]
        private static void Destroy(this LSPlayer self)
        {
            self.listBuilds.Clear();
            self.listUnits.Clear();
        }

        public static bool CostRes(this LSPlayer self, int count)
        {
           
            if (self.ResourcesCount >= count)
            {
                self.ResourcesCount -= count;
                self.PublishResChanged();
                return true;
            }

            return false;

        }
        public static void AddRes(this LSPlayer self, int count)
        {
           
           
                self.ResourcesCount += count;
                self.PublishResChanged();
            


        }
        public static void PublishResChanged(this LSPlayer self)
        {
           
            Room room = self.LSWorld().Parent.IScene as Room;
            if (room == null)
            {
                return;
            }

            EventSystem.Instance.Publish(room, new LSPlayerResChanged()
            {
                PlayerId = self.Id,
                ResourcesCount = self.ResourcesCount,
            });
        }


    }
}