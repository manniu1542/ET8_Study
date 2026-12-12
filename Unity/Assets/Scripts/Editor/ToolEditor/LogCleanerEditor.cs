using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ET
{
    /// <summary>
    /// 清理 Unity 控制台 Open Editor Log / Open Player Log 对应的日志文件，避免日志无限增大。
    /// 菜单入口：ET/Clear Logs
    /// </summary>
    public static class LogCleanerEditor
    {
        private const string MenuRoot = "ET/Clear Logs/";
        private const string AutoClearPrefKey = "ET.LogCleaner.AutoClearOnStartup";
        private const string AutoClearSessionKey = "ET.LogCleaner.AutoClearedThisSession";
        private const long AutoClearThreshold = 20L * 1024 * 1024;

        [MenuItem(MenuRoot + "Clear Editor Log", false, ETMenuItemPriority.LogCleaner)]
        private static void ClearEditorLogMenu()
        {
            ClearPaths("Editor Log", GetEditorLogPaths());
        }

        [MenuItem(MenuRoot + "Clear Player Log", false, ETMenuItemPriority.LogCleaner + 1)]
        private static void ClearPlayerLogMenu()
        {
            ClearPaths("Player Log", GetPlayerLogPaths());
        }

        [MenuItem(MenuRoot + "Clear All Logs", false, ETMenuItemPriority.LogCleaner + 2)]
        private static void ClearAllLogsMenu()
        {
            List<string> paths = new List<string>();
            AddDistinct(paths, GetEditorLogPaths());
            AddDistinct(paths, GetPlayerLogPaths());
            ClearPaths("Editor Log 和 Player Log", paths);
        }

        [MenuItem(MenuRoot + "Auto Clear On Startup", false, ETMenuItemPriority.LogCleaner + 3)]
        private static void ToggleAutoClear()
        {
            bool enabled = !EditorPrefs.GetBool(AutoClearPrefKey, false);
            EditorPrefs.SetBool(AutoClearPrefKey, enabled);
            Debug.Log($"[LogCleaner] 启动时自动清理大于 {FormatSize(AutoClearThreshold)} 的日志已{(enabled ? "开启" : "关闭")}。");
        }

        [MenuItem(MenuRoot + "Auto Clear On Startup", true)]
        private static bool ToggleAutoClearValidate()
        {
            Menu.SetChecked(MenuRoot + "Auto Clear On Startup", EditorPrefs.GetBool(AutoClearPrefKey, false));
            return true;
        }

        [InitializeOnLoadMethod]
        private static void AutoClearOnLoad()
        {
            if (!EditorPrefs.GetBool(AutoClearPrefKey, false))
            {
                return;
            }

            if (SessionState.GetBool(AutoClearSessionKey, false))
            {
                return;
            }

            SessionState.SetBool(AutoClearSessionKey, true);

            List<string> paths = new List<string>();
            AddDistinct(paths, GetEditorLogPaths());
            AddDistinct(paths, GetPlayerLogPaths());

            int cleared = 0;
            StringBuilder details = new StringBuilder();
            foreach (string path in paths)
            {
                long size = GetFileSize(path);
                if (size < AutoClearThreshold)
                {
                    continue;
                }

                if (TryClearFile(path, out string message))
                {
                    cleared++;
                    details.AppendLine(message);
                }
            }

            if (cleared > 0)
            {
                Debug.Log($"[LogCleaner] 启动时自动清理了 {cleared} 个日志文件：\n{details}");
            }
        }

        private static void ClearPaths(string title, List<string> paths)
        {
            List<string> existing = new List<string>();
            long total = 0;
            StringBuilder preview = new StringBuilder();

            foreach (string path in paths)
            {
                if (!File.Exists(path))
                {
                    continue;
                }

                long size = GetFileSize(path);
                total += size;
                existing.Add(path);
                preview.AppendLine($"{FormatSize(size)}  {path}");
            }

            if (existing.Count == 0)
            {
                EditorUtility.DisplayDialog("Clear Logs", $"没有找到 {title} 对应的日志文件。", "OK");
                return;
            }

            string content = $"将删除或清空以下 {title} 日志文件：\n\n{preview}\n总计：{FormatSize(total)}\n\n此操作不可撤销。";
            if (!EditorUtility.DisplayDialog("Clear Logs", content, "Clear", "Cancel"))
            {
                return;
            }

            int cleared = 0;
            StringBuilder details = new StringBuilder();
            foreach (string path in existing)
            {
                if (TryClearFile(path, out string message))
                {
                    cleared++;
                }

                details.AppendLine(message);
            }

            Debug.Log($"[LogCleaner] 清理完成：{cleared}/{existing.Count}\n{details}");
        }

        /// <summary>
        /// 优先删除文件；若文件被 Unity 或其他程序占用，则退化为截断内容。
        /// </summary>
        private static bool TryClearFile(string path, out string message)
        {
            message = string.Empty;
            long size = GetFileSize(path);

            try
            {
                File.Delete(path);
                message = $"已删除 {FormatSize(size)}：{path}";
                return true;
            }
            catch (Exception deleteException)
            {
                try
                {
                    using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.ReadWrite))
                    {
                        stream.SetLength(0);
                        stream.Flush();
                    }

                    message = $"文件被占用，已清空内容 {FormatSize(size)}：{path}";
                    return true;
                }
                catch (Exception truncateException)
                {
                    message = $"清理失败：{path}\n删除错误：{deleteException.Message}\n截断错误：{truncateException.Message}";
                    return false;
                }
            }
        }

        private static List<string> GetEditorLogPaths()
        {
            List<string> paths = new List<string>();
#if UNITY_EDITOR_WIN
            string localAppData = Environment.GetEnvironmentVariable("LOCALAPPDATA");
            if (!string.IsNullOrEmpty(localAppData))
            {
                paths.Add(Path.Combine(localAppData, "Unity", "Editor", "Editor.log"));
            }
#elif UNITY_EDITOR_OSX
            paths.Add(Path.Combine(GetHomeDirectory(), "Library", "Logs", "Unity", "Editor.log"));
#else
            paths.Add(Path.Combine(GetHomeDirectory(), ".config", "unity3d", "Editor.log"));
#endif
            return paths;
        }

        private static List<string> GetPlayerLogPaths()
        {
            List<string> paths = new List<string>();
            string home = GetHomeDirectory();
            string company = (Application.companyName ?? string.Empty).Trim();
            string product = (Application.productName ?? string.Empty).Trim();

            if (!string.IsNullOrEmpty(home) && !string.IsNullOrEmpty(company) && !string.IsNullOrEmpty(product))
            {
#if UNITY_EDITOR_WIN
                paths.Add(Path.Combine(home, "AppData", "LocalLow", company, product, "Player.log"));
#elif UNITY_EDITOR_OSX
                paths.Add(Path.Combine(home, "Library", "Logs", company, product, "Player.log"));
                paths.Add(Path.Combine(home, "Library", "Application Support", company, product, "Player.log"));
#else
                paths.Add(Path.Combine(home, ".config", "unity3d", company, product, "Player.log"));
#endif
            }

            AddDistinct(paths, Path.Combine(Application.persistentDataPath, "Player.log"));
            return paths;
        }

        private static string GetHomeDirectory()
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return string.IsNullOrEmpty(home) ? (Environment.GetEnvironmentVariable("HOME") ?? string.Empty) : home;
        }

        private static long GetFileSize(string path)
        {
            try
            {
                return File.Exists(path) ? new FileInfo(path).Length : 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private static string FormatSize(long bytes)
        {
            if (bytes >= 1024L * 1024 * 1024)
            {
                return $"{bytes / (1024f * 1024 * 1024):F2} GB";
            }

            if (bytes >= 1024L * 1024)
            {
                return $"{bytes / (1024f * 1024):F2} MB";
            }

            if (bytes >= 1024L)
            {
                return $"{bytes / 1024f:F1} KB";
            }

            return $"{bytes} B";
        }

        private static void AddDistinct(List<string> target, IEnumerable<string> source)
        {
            foreach (string path in source)
            {
                AddDistinct(target, path);
            }
        }

        private static void AddDistinct(List<string> target, string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            foreach (string existing in target)
            {
                if (string.Equals(existing, path, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            target.Add(path);
        }
    }
}
