using System;
using System.Collections;
using Geidai.Common.Utils;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace Geidai.Rec
{
    /// <summary>
    /// マイク権限の確認/要求を集約する（nfr-design §3 / SECURITY-15）。
    /// プラットフォーム分岐（iOS/Android/デバイス有無）を内包し、外部へは
    /// <see cref="MicPermissionStatus"/> のみを返す。常時録音はしない（録音時のみ使用）。
    /// <para>
    /// iOS 注意: 権限未許可のあいだ <c>Microphone.devices</c> は空になりやすい。
    /// デバイス有無判定は <b>許可後</b> に行う（未許可を NoDevice と誤判定しない）。
    /// </para>
    /// </summary>
    public static class MicPermissionGate
    {
        /// <summary>現在の権限状態を確認する（要求はしない）。</summary>
        public static MicPermissionStatus Check()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
                return MicPermissionStatus.Denied;
            return HasMicrophoneDevice() ? MicPermissionStatus.Granted : MicPermissionStatus.NoDevice;
#elif UNITY_IOS && !UNITY_EDITOR
            // 未要求/拒否時はデバイス列挙が空でも Denied（NoDevice ではない）。
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
                return MicPermissionStatus.Denied;
            return HasMicrophoneDevice() ? MicPermissionStatus.Granted : MicPermissionStatus.NoDevice;
#else
#if UNITY_EDITOR
            // macOS Editor は HasUserAuthorization がシステム設定と一致しないことが多い（許可 ON でも false）。
            return HasMicrophoneDevice() ? MicPermissionStatus.Granted : MicPermissionStatus.Granted;
#else
            if (MacOsMicrophoneAuthorizationRequired() && !HasMacOsMicrophoneUserAuthorization())
                return HasMicrophoneDevice() ? MicPermissionStatus.Denied : MicPermissionStatus.NoDevice;
            return HasMicrophoneDevice() ? MicPermissionStatus.Granted : MicPermissionStatus.NoDevice;
#endif
#endif
        }

#if UNITY_EDITOR
        /// <summary>実マイクが無いとき Editor だけテスト音で録音する。</summary>
        public static bool WillUseEditorSyntheticCapture =>
            !HasMicrophoneDevice();
#endif

        /// <summary>
        /// 権限を要求して結果を返すコルーチン（呼び出し側 MonoBehaviour が StartCoroutine する）。
        /// iOS/Android は先に権限ダイアログを出し、許可後にデバイス有無を確認する。
        /// </summary>
        public static IEnumerator RequestRoutine(Action<MicPermissionStatus> onResult)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
            {
                bool done = false;
                MicPermissionStatus resolved = MicPermissionStatus.Denied;
                var callbacks = new PermissionCallbacks();
                callbacks.PermissionGranted += _ => { resolved = MicPermissionStatus.Granted; done = true; };
                callbacks.PermissionDenied += _ => { resolved = MicPermissionStatus.Denied; done = true; };
#pragma warning disable CS0618 // 旧 API。拒否確定のフォールバックとして残す。
                callbacks.PermissionDeniedAndDontAskAgain += _ => { resolved = MicPermissionStatus.Denied; done = true; };
#pragma warning restore CS0618
                Permission.RequestUserPermission(Permission.Microphone, callbacks);
                while (!done) yield return null;

                if (resolved != MicPermissionStatus.Granted)
                {
                    onResult?.Invoke(MicPermissionStatus.Denied);
                    yield break;
                }
            }

            onResult?.Invoke(HasMicrophoneDevice() ? MicPermissionStatus.Granted : MicPermissionStatus.NoDevice);
#elif UNITY_IOS && !UNITY_EDITOR
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
                yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);

            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            {
                onResult?.Invoke(MicPermissionStatus.Denied);
                yield break;
            }

            // 許可直後にデバイス列挙が遅延することがあるため短く待つ。
            for (int i = 0; i < 10 && !HasMicrophoneDevice(); i++)
                yield return null;

            onResult?.Invoke(HasMicrophoneDevice() ? MicPermissionStatus.Granted : MicPermissionStatus.NoDevice);
#else
            yield return RequestDesktopOrEditorMicAccess();
            onResult?.Invoke(ResolveDesktopOrEditorStatus());
            yield break;
#endif
        }

        private static IEnumerator RequestDesktopOrEditorMicAccess()
        {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
            if (!HasMacOsMicrophoneUserAuthorization())
            {
                SafeLogger.Log(
                    "[Rec] macOS: RequestUserAuthorization(Microphone) を呼びます。" +
                    "設定に Unity が既にあると OS の許可ダイアログは出ません（Geidai → Audio → Reset macOS Microphone Permission…）。");
                yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
            }

            if (!HasMacOsMicrophoneUserAuthorization())
            {
#if UNITY_EDITOR
                SafeLogger.Warn(
                    "[Rec] macOS Editor: Application.HasUserAuthorization(Microphone)=false ですが、" +
                    "この API はシステム設定とずれることがあります。設定で Unity が ON なら録音を続行します。" +
                    "無音なら " + EditorSilentCaptureHint);
#else
                SafeLogger.Warn(
                    "[Rec] macOS: マイク auth=False — システム設定でアプリのマイクを許可してください。");
#endif
            }
#endif
            for (int i = 0; i < 60 && !HasMicrophoneDevice(); i++)
                yield return null;
        }

        private static MicPermissionStatus ResolveDesktopOrEditorStatus()
        {
#if UNITY_EDITOR
            return HasMicrophoneDevice() ? MicPermissionStatus.Granted : MicPermissionStatus.Granted;
#else
            if (MacOsMicrophoneAuthorizationRequired()
                && HasMicrophoneDevice()
                && !HasMacOsMicrophoneUserAuthorization())
                return MicPermissionStatus.Denied;

            return HasMicrophoneDevice() ? MicPermissionStatus.Granted : MicPermissionStatus.NoDevice;
#endif
        }

        private static bool HasMicrophoneDevice()
        {
            return Microphone.devices != null && Microphone.devices.Length > 0;
        }

        private static bool MacOsMicrophoneAuthorizationRequired()
        {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
            return true;
#else
            return false;
#endif
        }

        private static bool HasMacOsMicrophoneUserAuthorization()
        {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
            return Application.HasUserAuthorization(UserAuthorization.Microphone);
#else
            return true;
#endif
        }

        /// <summary>システム設定 ON なのに録音できないときの案内（Editor / 実機共通）。</summary>
        public static string EditorSilentCaptureHint =>
            "Geidai → Audio → Copy Launch Command を Terminal で実行（Hub 迂回）→ 録音。" +
            "一覧に Unity が無いときは初回録音で追加。Mac ビルドの「おと」.app でテストも可。";

#if UNITY_EDITOR_OSX
        /// <summary>Unity API のマイク許可フラグ（システム設定と一致しないことがある）。</summary>
        public static bool MacEditorMicAuthApiReportsDenied =>
            !Application.HasUserAuthorization(UserAuthorization.Microphone);
#endif
    }
}
