using Geidai.Common.Config.MarchExpo;
using Geidai.Common.Models;
using Geidai.Common.Results;
using Geidai.Common.UI;
using Geidai.Services.Navigation;

namespace Geidai.Foundation
{
    /// <summary>ナビ履歴の一つ前へ。失敗時はフォールバックシーンへ。</summary>
    public static class GeidaiNavigateBack
    {
        public static Result TryBack(INavigationService nav, SceneId fallbackScene)
        {
            if (nav == null)
                return Result.Fail(ResultCode.NotFound, "navigation service missing");

            var back = nav.GoBack();
            if (back.IsSuccess) return back;
            return nav.GoTo(fallbackScene);
        }

        public static void TryBackOrShowError(
            INavigationService nav,
            SceneId fallbackScene,
            ErrorPresenter errorPresenter = null)
        {
            var result = TryBack(nav, fallbackScene);
            if (!result.IsSuccess && errorPresenter != null)
                errorPresenter.ShowFromResult(result);
        }

        /// <summary>ゲーム画面を抜けるとき（三月ポイント等）＋履歴で戻る。</summary>
        public static void LeaveGameScene(
            INavigationService nav,
            ErrorPresenter errorPresenter = null)
        {
            MarchExpoGameSession.NotifyLeavingGameScene();

            var back = nav != null ? nav.GoBack() : Result.Fail(ResultCode.NotFound, "navigation service missing");
            if (back.IsSuccess) return;

            if (GameSelectReturnContext.ShouldRestoreFreePickOnGameSelect && nav != null)
            {
                var toSelect = nav.GoTo(SceneId.GameSelect);
                if (!toSelect.IsSuccess && errorPresenter != null)
                    errorPresenter.ShowFromResult(toSelect);
                return;
            }

            TryBackOrShowError(nav, MarchExpoGameSession.DefaultReturnScene, errorPresenter);
        }
    }
}