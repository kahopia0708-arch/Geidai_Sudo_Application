using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Geidai.Common.Config;
using Geidai.Common.Models;
using Geidai.Common.Results;
using Geidai.Common.Utils;

namespace Geidai.Services.Navigation
{
    /// <summary>
    /// SceneId → 実シーン名のマップで型安全に遷移する（FR-02）。
    /// Place は列挙に含めない＝導線から除外（BR-15）。
    /// MCP フォローアップで Geidai* シーンへ切り替え（既存ブラウンフィールド名と衝突回避）。
    /// GameSelect は GeidaiGameSelect（2026-08 ホーム UI 整備）。Boot/Main画面 は Build Settings から除外。
    /// </summary>
    public class NavigationService : INavigationService
    {
        private static readonly Dictionary<SceneId, string> SceneMap = new Dictionary<SceneId, string>
        {
            { SceneId.Boot, "Main画面" },
            { SceneId.Home, "GeidaiHome" },
            { SceneId.Register, "GeidaiRegister" },
            { SceneId.Rec, "GeidaiRec" },
            { SceneId.Collection, "GeidaiCollection" },
            { SceneId.Theme, "GeidaiTheme" },
            { SceneId.Game1, "GeidaiGame1" },
            { SceneId.GameSelect, "GeidaiGameSelect" },
            { SceneId.Library, "GeidaiLibrary" },
            { SceneId.Create, "GeidaiCreate" },
            { SceneId.Game3, "GeidaiGame3" },
            { SceneId.Game2, "GeidaiGame2" }
        };

        private readonly Stack<SceneId> _history = new Stack<SceneId>();

        public SceneId? Current { get; private set; }

        public void SyncCurrentScene(SceneId sceneId)
        {
            Current = sceneId;
        }

        public Result GoTo(SceneId sceneId)
        {
            var exhibition = ExhibitionSettingsProvider.Current;
            if (exhibition != null && exhibition.IsSceneBlocked(sceneId))
                return Result.Fail(ResultCode.NotFound, "展示モードではこの画面は利用できません。");

            if (!SceneMap.TryGetValue(sceneId, out var sceneName))
                return Result.Fail(ResultCode.NotFound, $"シーン未定義: {sceneId}");

            try
            {
                EnsureCurrentBeforeNavigate();
                if (Current.HasValue && Current.Value != sceneId)
                    _history.Push(Current.Value);
                SceneManager.LoadScene(sceneName);
                Current = sceneId;
                return Result.Ok();
            }
            catch (Exception e)
            {
                SafeLogger.Error($"[Navigation] load failed ({sceneName}): {e.Message}");
                return Result.Fail(ResultCode.IOError, "画面の切り替えに失敗しました。");
            }
        }

        public Result GoBack()
        {
            if (_history.Count == 0)
                return Result.Fail(ResultCode.NotFound, "戻り先がありません。");

            var previous = _history.Pop();
            if (!SceneMap.TryGetValue(previous, out var sceneName))
                return Result.Fail(ResultCode.NotFound, "戻り先シーンが未定義です。");

            try
            {
                SceneManager.LoadScene(sceneName);
                Current = previous;
                return Result.Ok();
            }
            catch (Exception e)
            {
                SafeLogger.Error($"[Navigation] back failed ({sceneName}): {e.Message}");
                return Result.Fail(ResultCode.IOError, "画面の切り替えに失敗しました。");
            }
        }

        private void EnsureCurrentBeforeNavigate()
        {
            if (Current.HasValue) return;
            var active = ResolveActiveSceneId();
            if (active.HasValue) Current = active;
        }

        private static SceneId? ResolveActiveSceneId()
        {
            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || string.IsNullOrEmpty(scene.name)) return null;

            foreach (var pair in SceneMap)
            {
                if (pair.Value == scene.name) return pair.Key;
            }

            return null;
        }
    }
}
