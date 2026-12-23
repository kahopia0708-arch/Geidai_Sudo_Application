namespace Geidai.Foundation
{
    /// <summary>
    /// ゲーム選択へ戻ったとき、ステージハブか3本リスト（自由選択）のどちらを出すか。
    /// シーンをまたぐため静的に保持する。
    /// </summary>
    public static class GameSelectReturnContext
    {
        private static bool _restoreFreePickOnShow;

        /// <summary>「ゲームをえらんであそぶ」→ 3本から起動した。</summary>
        public static void PrepareReturnToFreePickList()
        {
            _restoreFreePickOnShow = true;
        }

        /// <summary>ステージハブ／つづきから等でゲームへ直行した。</summary>
        public static void PrepareReturnToStageHub()
        {
            _restoreFreePickOnShow = false;
        }

        public static bool ShouldRestoreFreePickOnGameSelect => _restoreFreePickOnShow;

        /// <summary>ゲーム選択 OnShow で一度だけ消費。</summary>
        public static bool ConsumeRestoreFreePick()
        {
            if (!_restoreFreePickOnShow) return false;
            _restoreFreePickOnShow = false;
            return true;
        }
    }
}