#if UNITY_EDITOR_OSX
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Geidai.EditorTools
{
    /// <summary>macOS のマイクプライバシー（TCC）まわりを Editor メニューから開く・リセットする。</summary>
    public static class GeidaiMacMicrophonePrivacyMenu
    {
        private const string EditorBundleId = "com.unity3d.UnityEditor5.x";
        private const string HubBundleId = "com.unity3d.unityhub";

        [MenuItem("Geidai/Audio/Reveal Unity Editor.app in Finder", false, 192)]
        public static void RevealUnityEditorApp()
        {
            string editorBinary = EditorApplication.applicationPath;
            string appBundle = Path.GetDirectoryName(Path.GetDirectoryName(editorBinary));
            if (string.IsNullOrEmpty(appBundle) || !Directory.Exists(appBundle))
            {
                UnityEngine.Debug.LogWarning("[Geidai] Unity.app のパスが取れません: " + editorBinary);
                return;
            }

            EditorUtility.RevealInFinder(appBundle);
            UnityEngine.Debug.Log(
                "[Geidai] Unity Editor.app を Finder で表示しました。" +
                "設定に Unity が無いとき、起動直後の録音で一覧に追加される想定です（下の「Copy Launch Command」も試してください）。");
        }

        /// <summary>Hub 経由だとマイク許可が出ない事例への回避起動コマンド。</summary>
        [MenuItem("Geidai/Audio/Copy Launch Command (open project without Hub)", false, 193)]
        public static void CopyDirectLaunchCommand()
        {
            string unityBinary = EditorApplication.applicationPath;
            string appBundle = Path.GetDirectoryName(Path.GetDirectoryName(unityBinary));
            string projectPath = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

            // Unity.app はフォルダなので zsh で直接実行すると permission denied。open -a か Contents/MacOS/Unity を使う。
            string openLine =
                "open -n -a \"" + appBundle + "\" --args -projectPath \"" + projectPath + "\"";
            string binaryLine = "\"" + unityBinary + "\" -projectPath \"" + projectPath + "\"";

            EditorGUIUtility.systemCopyBuffer = openLine;
            UnityEngine.Debug.Log(
                "[Geidai] クリップボード（推奨）:\n" + openLine +
                "\n\n代替（直接バイナリ）:\n" + binaryLine +
                "\n\n※ Unity.app そのものは実行できません。Hub を終了してから貼り付け → Play → 録音。");
        }

        [MenuItem("Geidai/Audio/Log why mic dialog may not appear", false, 194)]
        public static void LogMicDialogHelp()
        {
            UnityEngine.Debug.Log(
                "[Geidai] macOS マイク許可:\n" +
                "・一覧にアプリが無い = まだ成功した許可フローが無い。初回の実マイク使用でダイアログが出る。\n" +
                "・出ないとき: Unity を終了し「Copy Launch Command」を Terminal で実行（Hub 迂回）。\n" +
                "・それでも無音: File → Build Settings → Mac → Build した「" +
                PlayerSettings.productName +
                "」.app を起動（別 Bundle ID: " +
                PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Standalone) +
                "）で録音テスト。\n" +
                "・展示は iPad 実機が正本。Editor は開発用。");
        }

        [MenuItem("Geidai/Audio/Open macOS Microphone Settings", false, 195)]
        public static void OpenMicrophonePrivacySettings()
        {
            // macOS 13+ (Ventura 以降)
            if (!TryOpen(
                    "x-apple.systempreferences:com.apple.settings.PrivacySecurity.extension?Privacy_Microphone"))
            {
                TryOpen("x-apple.systempreferences:com.apple.preference.security?Privacy_Microphone");
            }

            UnityEngine.Debug.Log(
                "[Geidai] マイク設定を開きました。Unity が一覧に無い場合、Play→録音で追加されるはずです。" +
                "ダイアログが出ないときは「Copy Launch Command」「Log why mic dialog may not appear」を参照。");
        }

        [MenuItem("Geidai/Audio/Reset macOS Microphone Permission…", false, 196)]
        public static void ResetMicrophonePrivacy()
        {
            if (!EditorUtility.DisplayDialog(
                    "マイク許可のリセット（tccutil）",
                    "macOS は「設定に Unity がいる＋ON」のとき、許可ダイアログを二度と出しません。\n\n" +
                    "録音が無音のときは TCC の記録を消して、次の録音でダイアログを出します。\n\n" +
                    "・このあと Unity を完全終了してください\n" +
                    "・設定 → マイクから Unity / Unity Hub が消えたことを確認\n" +
                    "・Unity を Hub から開き直し → Play → 録音",
                    "tccutil を実行",
                    "キャンセル"))
                return;

            bool ok = true;
            ok &= RunTccReset(EditorBundleId);
            ok &= RunTccReset(HubBundleId);

            EditorUtility.DisplayDialog(
                ok ? "tccutil 完了" : "一部失敗",
                ok
                    ? "Unity を終了 → 再起動 → Play で録音してください。\nマイクの許可ダイアログが出る想定です。"
                    : "Console の [Geidai] tccutil 出力を確認してください（管理 Mac では禁止されていることがあります）。",
                "OK");
        }

        private static bool TryOpen(string url)
        {
            try
            {
                Process.Start("open", url);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool RunTccReset(string bundleId)
        {
            try
            {
                using var process = new Process();
                process.StartInfo.FileName = "/usr/bin/tccutil";
                process.StartInfo.Arguments = "reset Microphone " + bundleId;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.UseShellExecute = false;
                process.Start();
                string stdout = process.StandardOutput.ReadToEnd();
                string stderr = process.StandardError.ReadToEnd();
                process.WaitForExit();

                var log = new StringBuilder();
                log.Append("[Geidai] tccutil reset Microphone ").Append(bundleId);
                log.Append(" exit=").Append(process.ExitCode);
                if (!string.IsNullOrEmpty(stdout)) log.Append("\nstdout: ").Append(stdout.Trim());
                if (!string.IsNullOrEmpty(stderr)) log.Append("\nstderr: ").Append(stderr.Trim());

                if (process.ExitCode == 0)
                    UnityEngine.Debug.Log(log.ToString());
                else
                    UnityEngine.Debug.LogWarning(log.ToString());

                return process.ExitCode == 0;
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogWarning("[Geidai] tccutil failed for " + bundleId + ": " + e.Message);
                return false;
            }
        }
    }
}
#endif