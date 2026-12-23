using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Game3
{
    /// <summary>Game3 難易度選択パネルの縦展示向けレイアウト（シーン名 DifficultButton 等に合わせる）。</summary>
    public static class GeidaiGame3DifficultyUi
    {
        public const string BackButtonName = "BuckToHomeButton";

        private static readonly (string buttonName, string label)[] DifficultyButtons =
        {
            ("EasyButton", "かんたん"),
            ("NormalButton", "ふつう"),
            ("DifficultButton", "むずかしい"),
            ("VeryDifficultButton", "とても むずかし"),
        };

        public static void Apply(Transform difficultyPanel)
        {
            if (difficultyPanel == null) return;

            var panelRt = difficultyPanel as RectTransform;
            if (panelRt != null)
            {
                panelRt.anchorMin = Vector2.zero;
                panelRt.anchorMax = Vector2.one;
                panelRt.offsetMin = Vector2.zero;
                panelRt.offsetMax = Vector2.zero;
            }

            LayoutBackButton(difficultyPanel);
            LayoutDifficultyButtons(difficultyPanel);
            StyleDifficultyButtons(difficultyPanel);

            foreach (var text in difficultyPanel.GetComponentsInChildren<Text>(true))
            {
                if (text == null) continue;
                var t = text.text != null ? text.text.Trim() : string.Empty;
                if (t == "Easy" || t == "Normal" || t == "Difficult" || t.StartsWith("Very"))
                {
                    // 英語の残骸は上書き済み。非表示にしない（空ボタンになるため）。
                }
            }

            Canvas.ForceUpdateCanvases();
        }

        private static void LayoutBackButton(Transform panel)
        {
            var back = panel.Find(BackButtonName) as RectTransform;
            if (back == null) return;

            back.anchorMin = new Vector2(0.04f, 0.9f);
            back.anchorMax = new Vector2(0.32f, 0.97f);
            back.offsetMin = Vector2.zero;
            back.offsetMax = Vector2.zero;

            var label = back.GetComponentInChildren<Text>(true);
            if (label != null)
                label.text = "もどる";

            var backButton = back.GetComponent<Button>();
            if (backButton != null)
            {
                var backImage = back.GetComponent<Image>();
                if (backImage != null)
                    HomeUiImageUtil.ApplyPillFill(backImage, HomeUiTheme.BackActionFill);
                GeidaiUiButtonChrome.ApplyPillButton(backButton, primary: true, compact: true);
                var backLabel = back.GetComponentInChildren<Text>(true);
                if (backLabel != null)
                    backLabel.color = Color.white;
            }
        }

        private static void LayoutDifficultyButtons(Transform panel)
        {
            const float left = 0.1f;
            const float right = 0.9f;
            const float rowHeight = 0.13f;
            const float gap = 0.02f;
            float top = 0.78f;

            for (int i = 0; i < DifficultyButtons.Length; i++)
            {
                var tr = panel.Find(DifficultyButtons[i].buttonName) as RectTransform;
                if (tr == null) continue;

                float yMax = top - i * (rowHeight + gap);
                float yMin = yMax - rowHeight;
                tr.anchorMin = new Vector2(left, yMin);
                tr.anchorMax = new Vector2(right, yMax);
                tr.offsetMin = Vector2.zero;
                tr.offsetMax = Vector2.zero;
            }
        }

        private static void StyleDifficultyButtons(Transform panel)
        {
            foreach (var pair in DifficultyButtons)
            {
                var tr = panel.Find(pair.buttonName);
                if (tr == null) continue;

                var label = tr.GetComponentInChildren<Text>(true);
                if (label != null)
                {
                    label.text = pair.label;
                    label.gameObject.SetActive(true);
                    label.horizontalOverflow = HorizontalWrapMode.Wrap;
                    label.verticalOverflow = VerticalWrapMode.Overflow;
                    label.resizeTextForBestFit = false;
                }

                var button = tr.GetComponent<Button>();
                if (button != null)
                    GeidaiUiButtonChrome.ApplyPillButton(button, primary: false, compact: false);
            }
        }
    }
}