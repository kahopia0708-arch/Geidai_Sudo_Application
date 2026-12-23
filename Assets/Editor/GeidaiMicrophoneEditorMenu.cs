using UnityEditor;
using UnityEngine;

namespace Geidai.EditorTools
{
    /// <summary>Editor で録音デバイスを選び、Console に一覧を出す。</summary>
    public static class GeidaiMicrophoneEditorMenu
    {
        private const string PrefKey = "Geidai.Editor.MicDeviceIndex";

        [MenuItem("Geidai/Audio/Log macOS Mic Permission (Editor)", false, 199)]
        public static void LogMacPermission()
        {
            bool auth = Application.HasUserAuthorization(UserAuthorization.Microphone);
            Debug.Log(
                "[Geidai] HasUserAuthorization(Microphone)=" + auth +
                " — macOS の設定と一致しないことがあります（Unity ON でも false）。");
            Debug.Log("[Geidai] Editor executable: " + System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName);
            Debug.Log(
                "[Geidai] 録音が無音のとき Terminal:\n" +
                "  tccutil reset Microphone com.unity3d.UnityEditor5.x\n" +
                "  tccutil reset Microphone com.unity3d.unityhub\n" +
                "のあと Unity を終了→再起動し、録音で macOS の許可ダイアログを出してください。");
        }

        [MenuItem("Geidai/Audio/List Microphones", false, 200)]
        public static void ListMicrophones()
        {
            var devices = Microphone.devices;
            if (devices == null || devices.Length == 0)
            {
                Debug.LogWarning("[Geidai] Microphone.devices is empty. Check macOS Privacy → Microphone for Unity Editor.");
                return;
            }

            int current = PlayerPrefs.GetInt(PrefKey, -1);
            for (int i = 0; i < devices.Length; i++)
            {
                Microphone.GetDeviceCaps(devices[i], out int minHz, out int maxHz);
                string mark = i == current ? " ← selected" : string.Empty;
                Debug.Log($"[Geidai] Mic[{i}] \"{devices[i]}\" ({minHz}-{maxHz} Hz){mark}");
            }

            Debug.Log("[Geidai] To select: Geidai → Audio → Use Microphone N. Clear: Geidai → Audio → Clear Microphone Selection.");
        }

        [MenuItem("Geidai/Audio/Clear Microphone Selection", false, 201)]
        public static void ClearSelection()
        {
            PlayerPrefs.DeleteKey(PrefKey);
            PlayerPrefs.Save();
            Debug.Log("[Geidai] Microphone selection cleared (auto / built-in preferred).");
        }

        [MenuItem("Geidai/Audio/Use Microphone 0", false, 210)]
        public static void Use0() => Select(0);

        [MenuItem("Geidai/Audio/Use Microphone 1", false, 211)]
        public static void Use1() => Select(1);

        [MenuItem("Geidai/Audio/Use Microphone 2", false, 212)]
        public static void Use2() => Select(2);

        [MenuItem("Geidai/Audio/Use Microphone 3", false, 213)]
        public static void Use3() => Select(3);

        private static void Select(int index)
        {
            var devices = Microphone.devices;
            if (devices == null || index >= devices.Length)
            {
                Debug.LogWarning("[Geidai] Microphone index " + index + " is not available. Run List Microphones first.");
                return;
            }

            PlayerPrefs.SetInt(PrefKey, index);
            PlayerPrefs.Save();
            Debug.Log("[Geidai] Selected mic[" + index + "]: \"" + devices[index] + "\"");
        }
    }
}