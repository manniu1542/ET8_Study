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
            if (args.TeamId == (int)LSPlayerType.None) return;

            var scr = root.GetComponent<LSPlayerComponent>();
            var player = scr?.GetChild<LSPlayer>(args.TeamId);
            if (player == null) return;

            switch (args.type)
            {
                case LSUnitType.Build:
                    (player.listBuildIds ??= new List<long>()).Add(args.unitId);
                    break;
                case LSUnitType.Soloder:
                    (player.listSoldierIds ??= new List<long>()).Add(args.unitId);
                    break;
                case LSUnitType.Bullet:
                    (player.listBulletIds ??= new List<long>()).Add(args.unitId);
                    break;
            }

            await ETTask.CompletedTask;
        }
    }

    [Event(SceneType.LockStepClient | SceneType.LockStepServer)]
    [FriendOfAttribute(typeof(ET.LSPlayer))]
    public class LSPlayerUnitEvent_Destroy : AEvent<LSWorld, UnitEvent_Destroy>
    {
        protected override async ETTask Run(LSWorld root, UnitEvent_Destroy args)
        {
            if (args.TeamId == (int)LSPlayerType.None) return;

            var scr = root.GetComponent<LSPlayerComponent>();
            var player = scr?.GetChild<LSPlayer>(args.TeamId);
            if (player == null) return;

            switch (args.type)
            {
                case LSUnitType.Build:
                    player.listBuildIds?.Remove(args.unitId);

                    break;
                case LSUnitType.Soloder:
                    player.listSoldierIds?.Remove(args.unitId);
                    break;
                case LSUnitType.Bullet:
                    player.listBulletIds?.Remove(args.unitId);
                    break;
            }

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
            self.listBuildIds = new List<long>();
            self.listSoldierIds = new List<long>();
            self.listBulletIds = new List<long>();
        }

        [EntitySystem]
        private static void Destroy(this LSPlayer self)
        {
            self.listBuildIds?.Clear();
            self.listSoldierIds?.Clear();
            self.listBulletIds?.Clear();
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

        public static bool IsGameLose(this LSPlayer self)
        {
            return self.listBuildIds.Count == 0;
        }

        public static void SetGameLose(this LSPlayer self)
        {
            self.IsFinishGame = true;
            self.IsAlive = false;
        }
        public static void SetGameWin(this LSPlayer self)
        {
            self.IsFinishGame = true;
            self.IsAlive = true;
        }
    }
}