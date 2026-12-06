using System;
using Lockstep.Math;

namespace ET
{
    [Event(SceneType.LockStep)]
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
    public static partial class LSPlayerSystem
    {
        [EntitySystem]
        private static void Awake(this LSPlayer self,int res,int seq,bool isAlive)
        {
            self.Seq = seq;
            self.ResourcesCount = res;
            self.IsAlive = isAlive;
        }

        [EntitySystem]
        private static void Destroy(this LSPlayer self)
        {
        }

  
        
    }
}