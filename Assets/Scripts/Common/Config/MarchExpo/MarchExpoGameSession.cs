using Geidai.Common.Models;

using System;

namespace Geidai.Common.Config.MarchExpo
{
    /// <summary>ゲーム終了時の三月展示フック（各ゲームから呼ぶ）。</summary>
    public static class MarchExpoGameSession
    {
        /// <summary>ポイント加算後（解放連携は Foundation が購読）。</summary>
        public static event Action LeftGame;

        public static SceneId DefaultReturnScene => SceneId.GameSelect;

        public static void NotifyLeavingGameScene()
        {
            if (!MarchExpoFlow.IsEnabled) return;

            MarchExpoProgressStore.RecordUserInput();
            if (MarchExpoRunContext.IsActiveStageRun)
                MarchExpoRunContext.TryCompleteStageRun();
            else
                MarchExpoProgressStore.AddPoints(1);

            MarchExpoProgressStore.TryClaimDailyStub();
            LeftGame?.Invoke();
        }

        /// <summary>互換: 戻り先シーン ID のみ（遷移は <see cref="Geidai.Foundation.GeidaiNavigateBack"/> 推奨）。</summary>
        public static SceneId ResolveReturnScene()
        {
            NotifyLeavingGameScene();
            return DefaultReturnScene;
        }
    }
}