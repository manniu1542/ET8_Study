using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor 窗口自用的日志数据结构。
/// 刻意不引用 Unity.Model 中的 LockStepTraceEntry —— Editor 窗口在程序集重载时
/// 会反序列化字段，若字段类型属于尚未就绪的程序集就会抛 TypeLoadException。
/// </summary>
[Serializable]
[BsonIgnoreExtraElements]
public class LockStepTraceViewEntry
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

public class LockStepDebugWindow : EditorWindow
{
    private class CompareRow
    {
        public int Frame;
        public LockStepTraceViewEntry A;
        public LockStepTraceViewEntry B;
        public string Status;
        public bool Same;
    }

    // 事件名保持为字面量，避免编译期依赖 Unity.Model 的常量
    private const string EvFrameEnd = "FrameEnd";
    private const string EvAuthorityApplied = "AuthorityApplied";
    private const string EvRollback = "Rollback";
    private const string EvHashFail = "HashFail";
    private const string EvInputReceived = "InputReceived";
    private const string EvServerInputBroadcast = "ServerInputBroadcast";
    private const string EvHashCheck = "HashCheck";

    private string side = "Client";
    private string logPath;
    private string pathA;
    private string pathB;

    private List<LockStepTraceViewEntry> entries = new();
    private List<CompareRow> compareRows = new();

    private Vector2 scroll;
    private Vector2 detailScroll;
    private string eventFilter = "";
    private int frameFilter = -1;
    private bool showServerEvents;
    private LockStepTraceViewEntry selected;
    private bool compareMode;
    private string status = "";
    private int firstDiffIndex = -1;

    [MenuItem("Tools/LockStep Debug")]
    public static void ShowWindow()
    {
        LockStepDebugWindow window = GetWindow<LockStepDebugWindow>("LockStep Debug");
        window.minSize = new Vector2(720, 520);
        if (string.IsNullOrEmpty(window.logPath))
        {
            window.logPath = Path.Combine(Application.dataPath, "Log", "LockStepTrace_Client.jsonl");
        }
        if (string.IsNullOrEmpty(window.pathA))
        {
            window.pathA = window.logPath;
        }
        if (string.IsNullOrEmpty(window.pathB))
        {
            window.pathB = Path.Combine(Application.dataPath, "Log", "LockStepTrace_Client_B.jsonl");
        }
    }

    private void OnGUI()
    {
        DrawControlPanel();
        EditorGUILayout.Space(6);
        compareMode = EditorGUILayout.Toggle("比对模式（客户端 A vs 客户端 B）", compareMode);
        EditorGUILayout.Space(4);

        if (compareMode)
        {
            DrawComparePanel();
        }
        else
        {
            DrawViewerPanel();
        }

        if (!string.IsNullOrEmpty(status))
        {
            EditorGUILayout.HelpBox(status, MessageType.Info);
        }
    }

    private void DrawControlPanel()
    {
        EditorGUILayout.LabelField("结构化帧同步日志（LockStepTrace）", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        side = EditorGUILayout.TextField("Side", side, GUILayout.Width(220));
        logPath = EditorGUILayout.TextField("当前日志路径", logPath);
        if (GUILayout.Button("浏览", GUILayout.Width(60)))
        {
            string picked = EditorUtility.SaveFilePanel("日志文件", Application.dataPath, "LockStepTrace_" + side, "jsonl");
            if (!string.IsNullOrEmpty(picked))
            {
                logPath = picked;
            }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        bool enabled = TraceEnabled();
        GUI.enabled = !enabled;
        if (GUILayout.Button("启用", GUILayout.Width(90)))
        {
            TraceInvoke("Enable", side, logPath);
            status = "已请求启用：" + logPath;
        }
        GUI.enabled = enabled;
        if (GUILayout.Button("停止并刷盘", GUILayout.Width(110)))
        {
            TraceInvoke("Disable");
            status = "已停止并写入文件";
        }
        GUI.enabled = true;
        if (GUILayout.Button("立即刷盘", GUILayout.Width(90)))
        {
            TraceInvoke("Flush");
            status = "已刷盘";
        }
        EditorGUILayout.LabelField(enabled ? "● 记录中" : "○ 未启用",
            enabled ? EditorStyles.boldLabel : EditorStyles.label, GUILayout.Width(90));
        EditorGUILayout.EndHorizontal();
    }

    private void DrawViewerPanel()
    {
        EditorGUILayout.BeginHorizontal();
        logPath = EditorGUILayout.TextField("日志", logPath);
        if (GUILayout.Button("加载", GUILayout.Width(70)))
        {
            LoadEntries();
        }
        if (GUILayout.Button("导出筛选结果", GUILayout.Width(130)))
        {
            ExportEntries();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        eventFilter = EditorGUILayout.TextField("事件过滤（空=全部）", eventFilter, GUILayout.Width(260));
        frameFilter = EditorGUILayout.IntField("帧号过滤（-1=全部）", frameFilter, GUILayout.Width(220));
        showServerEvents = EditorGUILayout.Toggle("显示服务端事件", showServerEvents, GUILayout.Width(140));
        EditorGUILayout.EndHorizontal();

        List<LockStepTraceViewEntry> filtered = entries.Where(e =>
            (string.IsNullOrEmpty(eventFilter) || e.Event.IndexOf(eventFilter, StringComparison.OrdinalIgnoreCase) >= 0) &&
            (frameFilter < 0 || e.Frame == frameFilter)).ToList();

        EditorGUILayout.LabelField("共 " + filtered.Count + " 条记录（总计 " + entries.Count + "）");

        EditorGUILayout.BeginHorizontal();
        scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.Height(240));
        foreach (LockStepTraceViewEntry entry in filtered)
        {
            string label = "#" + entry.Seq + " [" + entry.Ts + "] " + entry.Side + " " + entry.Event +
                           " frame=" + entry.Frame;
            if (!string.IsNullOrEmpty(entry.Source))
            {
                label += " src=" + entry.Source;
            }
            if (entry.Event == EvAuthorityApplied || entry.Event == EvFrameEnd)
            {
                label += " hash=" + entry.Hash;
            }
            if (entry.Event == EvRollback)
            {
                label += " (回滚)";
            }
            if (entry.Event == EvHashFail)
            {
                label += " (HashFail)";
            }

            bool isSelected = selected != null && selected.Seq == entry.Seq;
            Color old = GUI.color;
            if (entry.Event == EvRollback) GUI.color = new Color(1f, 0.75f, 0.3f);
            if (entry.Event == EvHashFail) GUI.color = new Color(1f, 0.45f, 0.45f);
            if (GUILayout.Button(label, isSelected ? EditorStyles.boldLabel : EditorStyles.label, GUILayout.Height(18)))
            {
                selected = entry;
            }
            GUI.color = old;
        }
        EditorGUILayout.EndScrollView();

        EditorGUILayout.BeginVertical(GUILayout.Width(340));
        EditorGUILayout.LabelField("详情", EditorStyles.boldLabel);
        detailScroll = EditorGUILayout.BeginScrollView(detailScroll);
        if (selected != null)
        {
            EditorGUILayout.TextArea(ET.MongoHelper.ToJson(selected), GUILayout.ExpandHeight(true));
        }
        else
        {
            EditorGUILayout.LabelField("点击左侧记录查看详情");
        }
        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();
    }

    private void DrawComparePanel()
    {
        EditorGUILayout.BeginHorizontal();
        pathA = EditorGUILayout.TextField("客户端 A", pathA);
        if (GUILayout.Button("浏览", GUILayout.Width(60)))
        {
            string picked = EditorUtility.OpenFilePanel("客户端 A 日志", Application.dataPath, "jsonl");
            if (!string.IsNullOrEmpty(picked)) pathA = picked;
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        pathB = EditorGUILayout.TextField("客户端 B", pathB);
        if (GUILayout.Button("浏览", GUILayout.Width(60)))
        {
            string picked = EditorUtility.OpenFilePanel("客户端 B 日志", Application.dataPath, "jsonl");
            if (!string.IsNullOrEmpty(picked)) pathB = picked;
        }
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("按权威帧比对", GUILayout.Width(160)))
        {
            DoCompare();
        }

        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("判定：只比较同一权威帧最终落地的 AuthorityApplied.hash；回滚后一致视为同步。");

        scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.Height(360));
        for (int i = 0; i < compareRows.Count; ++i)
        {
            CompareRow row = compareRows[i];
            Color old = GUI.color;
            if (row.Status == "不同步") GUI.color = new Color(1f, 0.4f, 0.4f);
            else if (row.Status == "同步") GUI.color = new Color(0.5f, 0.9f, 0.5f);
            else GUI.color = new Color(1f, 0.8f, 0.4f);

            string label = "frame=" + row.Frame + "  " + row.Status;
            if (row.A != null) label += "  A.hash=" + row.A.Hash + " src=" + row.A.Source;
            if (row.B != null) label += "  B.hash=" + row.B.Hash + " src=" + row.B.Source;
            if (GUILayout.Button(label, GUILayout.Height(20)))
            {
                firstDiffIndex = i;
            }
            GUI.color = old;
        }
        EditorGUILayout.EndScrollView();

        CompareRow selectedRow = firstDiffIndex >= 0 && firstDiffIndex < compareRows.Count
            ? compareRows[firstDiffIndex]
            : null;
        if (selectedRow != null)
        {
            EditorGUILayout.LabelField("frame=" + selectedRow.Frame + " 详细数据", EditorStyles.boldLabel);
            detailScroll = EditorGUILayout.BeginScrollView(detailScroll, GUILayout.Height(180));
            EditorGUILayout.LabelField("客户端 A");
            EditorGUILayout.TextArea(selectedRow.A == null ? "(无记录)" : ET.MongoHelper.ToJson(selectedRow.A));
            EditorGUILayout.LabelField("客户端 B");
            EditorGUILayout.TextArea(selectedRow.B == null ? "(无记录)" : ET.MongoHelper.ToJson(selectedRow.B));
            EditorGUILayout.EndScrollView();
        }
    }

    private void LoadEntries()
    {
        TraceInvoke("Flush");
        entries = ReadEntries(logPath, showServerEvents);
        status = "加载 " + entries.Count + " 条记录：" + logPath;
        selected = null;
    }

    private void ExportEntries()
    {
        string savePath = EditorUtility.SaveFilePanel("导出日志", Application.dataPath, "LockStepTrace_Export", "jsonl");
        if (string.IsNullOrEmpty(savePath))
        {
            return;
        }

        List<LockStepTraceViewEntry> filtered = entries.Where(e =>
            (string.IsNullOrEmpty(eventFilter) || e.Event.IndexOf(eventFilter, StringComparison.OrdinalIgnoreCase) >= 0) &&
            (frameFilter < 0 || e.Frame == frameFilter)).ToList();

        File.WriteAllLines(savePath, filtered.Select(e => ET.MongoHelper.ToJson(e)));
        status = "导出 " + filtered.Count + " 条到 " + savePath;
    }

    private void DoCompare()
    {
        List<LockStepTraceViewEntry> listA = ReadEntries(pathA, showServerEvents);
        List<LockStepTraceViewEntry> listB = ReadEntries(pathB, showServerEvents);

        Dictionary<int, LockStepTraceViewEntry> mapA = LastAuthorityApplied(listA);
        Dictionary<int, LockStepTraceViewEntry> mapB = LastAuthorityApplied(listB);

        compareRows.Clear();
        IEnumerable<int> frames = mapA.Keys.Concat(mapB.Keys).Distinct().OrderBy(f => f);
        int diffCount = 0;
        foreach (int frame in frames)
        {
            mapA.TryGetValue(frame, out LockStepTraceViewEntry a);
            mapB.TryGetValue(frame, out LockStepTraceViewEntry b);

            CompareRow row = new() { Frame = frame, A = a, B = b };
            if (a == null || b == null)
            {
                row.Status = a == null ? "A缺失" : "B缺失";
                row.Same = false;
            }
            else if (a.Hash == b.Hash)
            {
                row.Status = "同步";
                row.Same = true;
            }
            else
            {
                row.Status = "不同步";
                row.Same = false;
                diffCount++;
            }
            compareRows.Add(row);
        }

        firstDiffIndex = compareRows.FindIndex(r => r.Status == "不同步");
        status = "A " + listA.Count + " 条 / B " + listB.Count + " 条；权威帧 " + compareRows.Count +
                 " 个，不同步 " + diffCount + " 个；" +
                 (firstDiffIndex >= 0 ? "首个不同步帧：" + compareRows[firstDiffIndex].Frame : "全部同步");
    }

    private static Dictionary<int, LockStepTraceViewEntry> LastAuthorityApplied(List<LockStepTraceViewEntry> list)
    {
        Dictionary<int, LockStepTraceViewEntry> map = new();
        foreach (LockStepTraceViewEntry entry in list)
        {
            if (entry.Event != EvAuthorityApplied)
            {
                continue;
            }
            // 后写覆盖先写：回滚重跑后的记录才是该权威帧的最终状态
            map[entry.Frame] = entry;
        }
        return map;
    }

    private static List<LockStepTraceViewEntry> ReadEntries(string path, bool includeServer)
    {
        List<LockStepTraceViewEntry> result = new();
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
                LockStepTraceViewEntry entry = ET.MongoHelper.FromJson<LockStepTraceViewEntry>(line);
                if (!includeServer && IsServerEntry(entry))
                {
                    continue;
                }
                result.Add(entry);
            }
            catch
            {
                // 跳过损坏行
            }
        }
        return result;
    }

    /// <summary>
    /// 判定是否为服务端记录：
    /// 1. 服务端专属事件（ServerInputBroadcast / InputReceived / HashCheck）；
    /// 2. 共用事件 FrameEnd 且 PredictionFrame == -1（服务端没有预测帧）。
    /// </summary>
    private static bool IsServerEntry(LockStepTraceViewEntry entry)
    {
        if (entry == null)
        {
            return false;
        }

        if (entry.Event == EvServerInputBroadcast || entry.Event == EvInputReceived || entry.Event == EvHashCheck)
        {
            return true;
        }

        if (entry.Event == EvFrameEnd && entry.PredictionFrame == -1)
        {
            return true;
        }

        return false;
    }

    // 通过反射访问 LockStepTrace，避免 Editor 程序集在字段/方法签名上依赖 Unity.Model
    private static Type FindTraceType()
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type type = assembly.GetType("ET.LockStepTrace");
            if (type != null)
            {
                return type;
            }
        }
        return null;
    }

    private static bool TraceEnabled()
    {
        Type type = FindTraceType();
        if (type == null)
        {
            return false;
        }
        PropertyInfo property = type.GetProperty("Enabled", BindingFlags.Public | BindingFlags.Static);
        return property != null && (bool)property.GetValue(null);
    }

    private void TraceInvoke(string methodName, params object[] args)
    {
        Type type = FindTraceType();
        if (type == null)
        {
            status = "未找到 ET.LockStepTrace，请确认 Model 程序集已编译";
            return;
        }
        MethodInfo method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
        if (method == null)
        {
            status = "LockStepTrace 缺少方法：" + methodName;
            return;
        }
        method.Invoke(null, args);
    }
}
