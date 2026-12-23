using System;

namespace Geidai.Services.Navigation
{
    /// <summary>シーン読み込み前後の簡易フェード（実装は Foundation 側）。</summary>
    public interface ISceneTransitionService
    {
        bool IsReady { get; }

        /// <summary>フェードアウト → action（通常は LoadScene）→ フェードイン。</summary>
        void RunWithTransition(Action transitionAction);
    }
}