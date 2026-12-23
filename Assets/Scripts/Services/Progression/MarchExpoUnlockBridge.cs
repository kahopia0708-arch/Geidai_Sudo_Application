using Geidai.Common.Config.MarchExpo;
using Geidai.Common.Library;
using Geidai.Common.Utils;

namespace Geidai.Services.Progression
{
    /// <summary>三月展示のポイント・録音と Progression（制作音解放）を連携する。</summary>
    public static class MarchExpoUnlockBridge
    {
        public static void SyncFromMarchProgress(IProgressionService progression)
        {
            if (!MarchExpoFlow.IsEnabled || progression == null) return;

            var catalog = MarchExpoUnlockRulesLoader.Current;
            var rules = catalog != null ? catalog.ValidRules() : null;
            if (rules == null || rules.Count == 0) return;

            progression.Reload();
            var syncResult = progression.ReconcileMarchUnlocks(rules, MarchExpoProgressStore.Points);
            if (!syncResult.IsSuccess)
                SafeLogger.Warn("[MarchExpo] unlock sync: " + syncResult.Message);
        }

        public static void OnGameSessionEnded(IProgressionService progression)
        {
            if (!MarchExpoFlow.IsEnabled || progression == null) return;

            progression.NotifyGameCleared(MarchExpoUnlockPolicy.FreePlayGameKey);
            SyncFromMarchProgress(progression);
        }

        public static void OnRecordingSavedToCollection(IProgressionService progression)
        {
            if (!MarchExpoFlow.IsEnabled || progression == null) return;

            progression.NotifyRecordingChallenge(MarchExpoUnlockPolicy.RecordingChallengeKey);
            MarchExpoProgressStore.AddPoints(1);
            SyncFromMarchProgress(progression);
        }
    }
}