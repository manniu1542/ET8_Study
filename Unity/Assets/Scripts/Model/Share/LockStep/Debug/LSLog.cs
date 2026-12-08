using System;
using System.Diagnostics;
using System.Text;

namespace ET
{
    public static class LSLog
    {
        public static string AllStrPre(LSWorld world)
        {
            StringBuilder build = new StringBuilder("【LS】_");
            build.Append(world.SceneType == SceneType.LockStepClient ? "客_" : "服_");
            Room room = world.GetParent<Room>();
            if (world.SceneType == SceneType.LockStepClient)
            {
                build.Append($"逻辑帧{room.PredictionFrame},权威帧{room.AuthorityFrame}:");
            }
            else
            {
                build.Append($"帧{room.AuthorityFrame}:");
            }

            return build.ToString();
        }

        public static void Debug(LSWorld world, string msg)
        {
            if (!LSConstValue.IsDebugLS) return;
            Log.Debug(AllStrPre(world) + msg);
        }

        public static void Trace(LSWorld world, string msg)
        {
            if (!LSConstValue.IsDebugLS) return;
            Log.Trace(AllStrPre(world) + msg);
        }

        public static void Info(LSWorld world, string msg)
        {
            if (!LSConstValue.IsDebugLS) return;
            Log.Info(AllStrPre(world) + msg);
        }

        public static void Warning(LSWorld world, string msg)
        {
            if (!LSConstValue.IsDebugLS) return;

            Log.Warning(AllStrPre(world) + msg);
        }

        public static void Error(LSWorld world, string msg)
        {
            if (!LSConstValue.IsDebugLS) return;
            Log.Error(AllStrPre(world) + msg);
        }
    }
}