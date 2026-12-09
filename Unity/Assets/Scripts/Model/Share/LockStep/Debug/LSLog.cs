using System;
using System.Diagnostics;
using System.Text;
using ET.Client;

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
                var ping = room.GetComponent<LockStepPingComponent>();
                if (ping == null)
                {
                    build.Append($"逻辑帧{room.PredictionFrame},权威帧{room.AuthorityFrame}");
                    
                }
                else
                {
                    build.Append($"逻辑帧{room.PredictionFrame},权威帧{room.AuthorityFrame},延迟{ping.RTT}ms,更新间隔{ping.NewUpdateInterval}ms:");

                }
           }
            else
            {
                build.Append($"权威帧{room.AuthorityFrame}:");
            }

            return build.ToString();
        }

        public static void Debug(LSWorld world, string msg)
        {
            if (LSConstValue.IsDebugLS)
            {
                Log.Debug(AllStrPre(world) + msg);
            }

        }
    
        public static void Trace(LSWorld world, string msg)
        {
            
            if (LSConstValue.IsDebugLS)
            {
                Log.Trace(AllStrPre(world) + msg);
            }
        }

        public static void Info(LSWorld world, string msg)
        {
            if (LSConstValue.IsDebugLS)
            {
                Log.Info(AllStrPre(world) + msg);
            }
        }

        public static void Warning(LSWorld world, string msg)
        {
            if (LSConstValue.IsDebugLS)
            {
                Log.Warning(AllStrPre(world) + msg);
            }
        }

        public static void Error(LSWorld world, string msg)
        {
            if (LSConstValue.IsDebugLS)
            {
                Log.Error(AllStrPre(world) + msg);
            }
        }
    }
}