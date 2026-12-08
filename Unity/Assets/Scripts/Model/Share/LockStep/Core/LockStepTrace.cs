using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ET
{
    /// <summary>
    /// 帧同步结构化日志的一条记录。以 JSONL（每行一条 JSON）方式落盘，便于跨端比对。
    /// </summary>
    [Serializable]
    [EnableClass]
    public class LockStepTraceEntry
    {
        public int Seq;
        public string Ts;
        public string Side;
        public string Event;
        public int Frame;

        public long Hash;
        public int AuthorityFrame;
        public int PredictionFrame;
        public string Source;
        public bool Equal;
        public string Detail;
        public string Inputs;
        public string InputsPredicted;
        public string Units;
        public string WorldJson;
        public string ClientId;
        public long ClientHash;
        public long ServerHash;
        public int RollbackFrom;
        public int RollbackTo;
    }

    [Serializable]
    [EnableClass]
    public class LockStepInputSnapshot
    {
        public long PlayerId;
        public List<LockStepCmdSnapshot> Cmds = new();
    }

    [Serializable]
    [EnableClass]
    public class LockStepCmdSnapshot
    {
        public int Cmd;
        public int Target;
        public int Parent;
        public int Task;
        public float GridX;
        public float GridZ;
        public int[] Units;
    }

    [Serializable]
    [EnableClass]
    public class LockStepUnitSnapshot
    {
        public long Id;
        public int Res;
    }

    /// <summary>
    /// 帧同步结构化日志器。独立于 Log.Debug（不受 Conditional("DEBUG") 影响），
    /// 默认关闭，开启后缓冲写入，避免每帧 IO。两端共用同一套事件定义。
    /// </summary>
    public static class LockStepTrace
    {
        public const string EvFrameEnd = "一帧Update结束"; //客户端(1)一帧更新结束的信息
        public const string EvAuthorityApplied = "一帧的快照信息"; //客户端（2）帧的快照信息发送对比信息
        public const string EvClientInput = "客户端上传的输入信息"; //客户端(3)上传输入的信息
        public const string EvRollback = "Rollback"; //客户端（4）接收到输入比对失败了，需要回滚

        public const string EvHashFail = "HashFail"; //客户端（4）接收到hash比对失败了。需要进行甄别处理 ⬇
        //1.先对比输入是否一致。如果不一致则无需关注  2.可能是 客户端和服务端的快照组件逻辑不一致了 3.可能是 客户端本地数据/逻辑被改了可能开挂

        public const string EvInputReceived = "InputReceived";
        public const string EvInputBroadcast = "ServerInputBroadcast";
        public const string EvHashCheck = "HashCheck";

        private const int AutoFlushLines = 32;

        [StaticField]
        private static readonly object LockObj = new();

        [StaticField]
        private static readonly StringBuilder Buffer = new();

        [StaticField]
        private static bool enabled;

        [StaticField]
        private static int seq;

        [StaticField]
        private static int pendingLines;

        [StaticField]
        private static string side = "Client";

        [StaticField]
        private static string filePath;

        public static bool Enabled
        {
            get
            {
                return false;
                lock (LockObj) return enabled;
            }
        }

        public static string FilePath
        {
            get
            {
                lock (LockObj) return filePath;
            }
        }

        public static string Side
        {
            get
            {
                lock (LockObj) return side;
            }
        }

        public static void Enable(string logSide, string logFilePath)
        {
            lock (LockObj)
            {
                enabled = false;
                side = string.IsNullOrEmpty(logSide) ? "Client" : logSide;
                filePath = logFilePath;
                seq = 0;
                pendingLines = 0;
                Buffer.Clear();

                if (!string.IsNullOrEmpty(filePath))
                {
                    string dir = Path.GetDirectoryName(filePath);
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }

                    File.WriteAllText(filePath, string.Empty);
                }

                enabled = true;
            }
        }

        public static void Disable()
        {
            Flush();
            lock (LockObj)
            {
                enabled = false;
            }
        }

        /// <summary>
        /// 写一条日志。未开启时直接返回，不产生任何字符串/对象分配。
        /// </summary>
        public static void Log(
        string eventType,
        int frame,
        long hash = 0,
        int authorityFrame = -1,
        int predictionFrame = -1,
        string source = null,
        bool equal = false,
        string detail = null,
        string inputs = null,
        string inputsPredicted = null,
        string units = null,
        string worldJson = null,
        string clientId = null,
        long clientHash = 0,
        long serverHash = 0,
        int rollbackFrom = -1,
        int rollbackTo = -1)
        {
            //服务端的日志屏蔽
            if (!Enabled || predictionFrame == -1)
            {
                return;
            }

            lock (LockObj)
            {
                if (!enabled || string.IsNullOrEmpty(filePath))
                {
                    return;
                }

                LockStepTraceEntry entry = new()
                {
                    Seq = ++seq,
                    Ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                    Side = side,
                    Event = eventType,
                    Frame = frame,
                    Hash = hash,
                    AuthorityFrame = authorityFrame,
                    PredictionFrame = predictionFrame,
                    Source = source,
                    Equal = equal,
                    Detail = detail,
                    Inputs = inputs,
                    InputsPredicted = inputsPredicted,
                    Units = units,
                    WorldJson = worldJson,
                    ClientId = clientId,
                    ClientHash = clientHash,
                    ServerHash = serverHash,
                    RollbackFrom = rollbackFrom,
                    RollbackTo = rollbackTo,
                };

                Buffer.Append(MongoHelper.ToJson(entry)).Append('\n');
                if (++pendingLines >= AutoFlushLines)
                {
                    FlushInternal();
                }
            }
        }

        public static void Flush()
        {
            lock (LockObj)
            {
                FlushInternal();
            }
        }

        private static void FlushInternal()
        {
            if (!enabled || Buffer.Length == 0 || string.IsNullOrEmpty(filePath))
            {
                return;
            }

            try
            {
                using FileStream fs = new(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                using StreamWriter sw = new(fs);
                sw.Write(Buffer.ToString());
                sw.Flush();
                Buffer.Clear();
                pendingLines = 0;
            }
            catch
            {
                // 日志写入失败不能影响帧同步逻辑
                Buffer.Clear();
                pendingLines = 0;
            }
        }

        public static List<LockStepTraceEntry> ReadAll(string path)
        {
            List<LockStepTraceEntry> result = new();
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                return result;
            }

            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                try
                {
                    result.Add(MongoHelper.FromJson<LockStepTraceEntry>(line));
                }
                catch
                {
                    // 跳过损坏的行，继续读后续记录
                }
            }

            return result;
        }

        public static string InputsJson(OneFrameInputs inputs)
        {
            if (inputs == null)
            {
                return null;
            }

            List<LockStepInputSnapshot> list = new();
            foreach (KeyValuePair<long, LSInput> kv in inputs.Inputs)
            {
                LockStepInputSnapshot item = new() { PlayerId = kv.Key };
                LSInput input = kv.Value;
                if (input.listInput != null)
                {
                    foreach (OneInput one in input.listInput)
                    {
                        item.Cmds.Add(new LockStepCmdSnapshot
                        {
                            Cmd = (int)one.CommandType,
                            Target = one.TargetUnitId,
                            Parent = one.ParentUnitId,
                            Task = one.ConfigID,
                            GridX = one.V3Position.x.ToFloat(),
                            GridZ = one.V3Position.z.ToFloat(),
                            Units = one.UnitIds,
                        });
                    }
                }

                list.Add(item);
            }

            return MongoHelper.ToJson(list);
        }

        public static string UnitsJson(Room room)
        {
            if (room?.LSWorld == null)
            {
                return null;
            }

            List<LockStepUnitSnapshot> list = new();
            LSPlayerComponent playerComponent = room.LSWorld.GetComponent<LSPlayerComponent>();
            if (playerComponent == null)
            {
                return MongoHelper.ToJson(list);
            }

            foreach (long playerId in room.PlayerIds)
            {
                LSPlayer player = playerComponent.GetChild<LSPlayer>(playerId);
                if (player != null)
                {
                    list.Add(new LockStepUnitSnapshot { Id = player.Id, Res = player.ResourcesCount });
                }
            }

            return MongoHelper.ToJson(list);
        }
    }
}