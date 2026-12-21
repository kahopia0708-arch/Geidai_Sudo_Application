using Geidai.Common.Models;

namespace Geidai.Common.Config.MarchExpo
{
    /// <summary>ゲーム終了時の三月展示フック（各ゲームから呼ぶ）。</summary>
    public static class MarchExpoGameSession
    {
        public static SceneId DefaultReturnScene => SceneId.GameSelect;

        public static void OnLeavingGameScene()
        {
            if (!MarchExpoFlow.IsEnabled) return;

            MarchExpoProgressStore.RecordUserInput();
            if (MarchExpoRunContext.IsActiveStageRun)
                MarchExpoRunContext.TryCompleteStageRun();
            else
                MarchExpoProgressStore.AddPoints(1);

            MarchExpoProgressStore.TryClaimDailyStub();
        }

        public static SceneId ResolveReturnScene()
        {
            OnLeavingGameScene();
            return DefaultReturnScene;
        }
    }
}