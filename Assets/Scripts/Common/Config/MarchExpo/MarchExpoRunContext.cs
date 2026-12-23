using Geidai.Common.Models;

namespace Geidai.Common.Config.MarchExpo
{
    /// <summary>ステージから起動したゲーム実行の一時状態。</summary>
    public static class MarchExpoRunContext
    {
        public static bool IsActiveStageRun { get; private set; }
        public static int RunningStageNumber { get; private set; }

        public static void BeginStageRun(int stageNumber, SceneId _)
        {
            IsActiveStageRun = true;
            RunningStageNumber = stageNumber;
            MarchExpoProgressStore.RecordUserInput();
        }

        public static void Clear()
        {
            IsActiveStageRun = false;
            RunningStageNumber = 0;
        }

        public static bool TryCompleteStageRun()
        {
            if (!IsActiveStageRun) return false;
            MarchExpoProgressStore.AdvanceAfterStageRun();
            MarchExpoProgressStore.AddPoints(1);
            Clear();
            return true;
        }
    }
}