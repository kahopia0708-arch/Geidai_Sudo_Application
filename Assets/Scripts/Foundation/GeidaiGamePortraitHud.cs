using Geidai.Common.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>ゲーム画面共通 HUD（フェーズ3）— 背景・もどる・タイトル帯の縦優先配置。</summary>
    public static class GeidaiGamePortraitHud
    {
        private static readonly string[] BackObjectNames =
        {
            "Back",
            "BackButton",
            "BuckToHomeButton",
            "BuckButton"
        };

        public static void ApplyScreenChrome(Transform screenRoot, Button backButton = null, Text titleText = null)
        {
            GeidaiNavScreenTheme.ApplyCameraBackground();
            if (screenRoot is RectTransform screenRt)
                GeidaiUiLayout.EnsureCanvasBackdrop(screenRt, HomeUiTheme.Background);

            if (backButton == null && screenRoot != null)
                backButton = ResolveBackButton(screenRoot);
            GeidaiUiBackButtonChrome.Apply(backButton);

            if (titleText == null && screenRoot != null)
                titleText = GeidaiNavScreenTheme.FindTitleText(screenRoot);
            GeidaiNavPortraitScreenLayout.LayoutHeaderTitle(titleText);

            GeidaiGameUiPhase1.ApplyBackLabels(screenRoot);
            GeidaiGameUiPhase1.HideStrayBottomBands(screenRoot);
        }

        public static void ApplyBackInPanel(Transform panel, string childName, string label = "もどる")
        {
            if (panel == null || string.IsNullOrEmpty(childName)) return;
            var back = panel.Find(childName)?.GetComponent<Button>();
            GeidaiUiBackButtonChrome.Apply(back, label);
        }

        public static Button ResolveBackButton(Transform root)
        {
            if (root == null) return null;
            for (int i = 0; i < BackObjectNames.Length; i++)
            {
                var tr = root.Find(BackObjectNames[i]);
                if (tr == null) continue;
                var btn = tr.GetComponent<Button>();
                if (btn != null) return btn;
            }

            var buttons = root.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                var name = buttons[i].gameObject.name;
                if (name.Contains("Back") || name.Contains("Buck"))
                    return buttons[i];
            }

            return null;
        }

    }
}