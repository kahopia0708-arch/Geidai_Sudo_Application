using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>おとあそび（ゲーム選択）の縦優先レイアウト。自由選択時は3本縦並び、三月ハブは別クラス。</summary>
    public static class GeidaiGameSelectPortraitLayout
    {
        private static bool IsPortrait => Screen.height >= Screen.width;

        public static void Apply(
            Transform uiRoot,
            Button backButton,
            Text titleText,
            Button game1Button,
            Button game2Button,
            Button game3Button)
        {
            GeidaiUiBackButtonChrome.Apply(backButton);
            LayoutTitle(titleText);
            DisableGameMenuAutoLayout(uiRoot);
            LayoutFreePickButtons(game1Button, game2Button, game3Button);
            StyleGameButtons(game1Button, game2Button, game3Button);
        }

        private static void LayoutTitle(Text titleText)
        {
            if (titleText == null) return;
            var rt = titleText.rectTransform;
            float yMin = IsPortrait ? 0.9f : 0.84f;
            float yMax = IsPortrait ? 0.97f : 0.92f;
            rt.anchorMin = new Vector2(0.32f, yMin);
            rt.anchorMax = new Vector2(0.96f, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            titleText.alignment = TextAnchor.MiddleCenter;
            GeidaiUiTextChrome.ApplyScreenTitle(titleText);
        }

        private static void DisableGameMenuAutoLayout(Transform uiRoot)
        {
            if (uiRoot == null) return;
            foreach (var vlg in uiRoot.GetComponentsInChildren<VerticalLayoutGroup>(true))
            {
                if (vlg.gameObject.name != "GameMenuContainer") continue;
                vlg.enabled = false;
                var containerRt = vlg.transform as RectTransform;
                if (containerRt == null) break;

                if (IsPortrait)
                {
                    containerRt.anchorMin = new Vector2(0.06f, 0.14f);
                    containerRt.anchorMax = new Vector2(0.94f, 0.88f);
                }
                else
                {
                    containerRt.anchorMin = new Vector2(0.08f, 0.16f);
                    containerRt.anchorMax = new Vector2(0.92f, 0.8f);
                }

                containerRt.offsetMin = Vector2.zero;
                containerRt.offsetMax = Vector2.zero;
                break;
            }
        }

        private static void LayoutFreePickButtons(Button game1, Button game2, Button game3)
        {
            if (IsPortrait)
            {
                LayoutGameButton(game1, 0.58f, 0.7f);
                LayoutGameButton(game2, 0.44f, 0.56f);
                LayoutGameButton(game3, 0.3f, 0.42f);
            }
            else
            {
                LayoutGameButton(game1, 0.52f, 0.64f);
                LayoutGameButton(game2, 0.37f, 0.49f);
                LayoutGameButton(game3, 0.22f, 0.34f);
            }
        }

        private static void LayoutGameButton(Button button, float yMin, float yMax)
        {
            if (button == null) return;
            var rt = button.transform as RectTransform;
            if (rt == null) return;

            float xPad = IsPortrait ? 0.08f : 0.12f;
            rt.anchorMin = new Vector2(xPad, yMin);
            rt.anchorMax = new Vector2(1f - xPad, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var le = button.GetComponent<LayoutElement>();
            if (le == null) le = button.gameObject.AddComponent<LayoutElement>();
            le.minHeight = 80f;
            le.preferredHeight = 80f;
        }

        private static void StyleGameButtons(Button game1, Button game2, Button game3)
        {
            ApplyPlayCategoryButton(game1);
            ApplyPlayCategoryButton(game2);
            ApplyPlayCategoryButton(game3);
        }

        private static void ApplyPlayCategoryButton(Button button)
        {
            if (button == null) return;
            GeidaiUiButtonChrome.ApplyPillButton(button, primary: false);
            var image = button.GetComponent<Image>();
            if (image != null)
                HomeUiImageUtil.ApplyPillFill(image, HomeUiTheme.HomeCardPlay);
        }
    }
}