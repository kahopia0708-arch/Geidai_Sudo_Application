using System.Collections.Generic;
using Geidai.Common.Library;
using Geidai.Common.Results;

namespace Geidai.Services.Progression
{
    /// <summary>
    /// 進行イベント受付→解除判定→UnlockState 更新（U7 / FR-22/23）。
    /// 通貨・XP・ライフは扱わない。
    /// </summary>
    public interface IProgressionService
    {
        Result NotifyGameCleared(string gameKey);
        Result NotifyRecordingChallenge(string challengeKey);
        /// <summary>三月展示: 達成キー・ポイントに基づき制作音の解放を再計算する。</summary>
        Result ReconcileMarchUnlocks(IReadOnlyList<UnlockRule> marchRules, int totalPoints);
        Result ApplyInitialUnlocks();
        UnlockState CurrentUnlockState { get; }
        /// <summary>ディスクから再読込してキャッシュを更新する。</summary>
        Result Reload();
    }
}
