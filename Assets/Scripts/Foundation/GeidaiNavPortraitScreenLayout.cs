using Geidai.Common.Models;
using Geidai.Common.UI;
using Geidai.Services;
using Geidai.Services.Navigation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>ゲーム以外のナビ画面（登録・コレクション・お題等）の縦優先ヘッダー。</summary>
    public static class GeidaiNavPortraitScreenLayout
    {
        public static void Apply(
            Transform uiRoot,
            SceneId sceneId,
            Button backButton = null,
            Text titleText = null)
        {
            var nav = ServiceRegistry.Resolve<INavigationService>();
            nav?.SyncCurrentScene(sceneId);

            GeidaiNavScreenTheme.ApplyCameraBackground();
            if (uiRoot is RectTransform rt)
                GeidaiUiLayout.EnsureCanvasBackdrop(rt, HomeUiTheme.Background);

            if (backButton == null && uiRoot != null)
                backButton = GeidaiGamePortraitHud.ResolveBackButton(uiRoot);
            GeidaiUiBackButtonChrome.Apply(backButton);

            if (titleText == null && uiRoot != null)
                titleText = GeidaiNavScreenTheme.FindTitleText(uiRoot);
            LayoutHeaderTitle(titleText);

            GeidaiGameUiPhase1.ApplyBackLabels(uiRoot);
        }

        public static void LayoutHeaderTitle(Text titleText)
        {
            if (titleText == null) return;
            bool portrait = Screen.height >= Screen.width;
            float yMin = portrait ? 0.9f : 0.84f;
            float yMax = portrait ? 0.97f : 0.92f;
            var rt = titleText.rectTransform;
            rt.anchorMin = new Vector2(0.32f, yMin);
            rt.anchorMax = new Vector2(0.96f, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            titleText.alignment = TextAnchor.MiddleCenter;
            GeidaiUiTextChrome.ApplyScreenTitle(titleText);
        }
    }
}