using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Game2
{
    /// <summary>②神経衰弱画面のレイアウト定数。</summary>
    public static class Game2ScreenLayout
    {
        public const float BackButtonWidth = 200f;
        public const float BackButtonHeight = 72f;
        public const float BackButtonMarginLeft = 24f;
        public const float BackButtonMarginTop = 24f;

        public const float PresetButtonSize = 200f;
        public const float PresetBarSpacing = 16f;
        public const int PresetGridColumns = 3;

        public static void ApplyBackButton(RectTransform backButton)
        {
            GeidaiUiBackButtonChrome.Apply(backButton != null ? backButton.GetComponent<Button>() : null);
        }

        public static void ApplyTitle(RectTransform title, Text titleText = null)
        {
            if (titleText == null && title != null)
                titleText = title.GetComponent<Text>();
            if (titleText == null) return;

            bool portrait = Screen.height >= Screen.width;
            float yMin = portrait ? 0.9f : 0.84f;
            float yMax = portrait ? 0.97f : 0.92f;
            title.anchorMin = new Vector2(0.32f, yMin);
            title.anchorMax = new Vector2(0.96f, yMax);
            title.offsetMin = Vector2.zero;
            title.offsetMax = Vector2.zero;
            titleText.alignment = TextAnchor.MiddleCenter;
            GeidaiUiTextChrome.ApplyScreenTitle(titleText);
            titleText.horizontalOverflow = HorizontalWrapMode.Overflow;
            titleText.verticalOverflow = VerticalWrapMode.Truncate;
            titleText.resizeTextForBestFit = true;
            titleText.resizeTextMaxSize = HomeUiTheme.ScreenTitleLarge;
            titleText.resizeTextMinSize = 34;
        }

        public static void ApplyChangePairCountButton(RectTransform button)
        {
            if (button == null) return;
            bool portrait = Screen.height >= Screen.width;
            if (portrait)
            {
                button.anchorMin = new Vector2(0.56f, 0.815f);
                button.anchorMax = new Vector2(0.96f, 0.885f);
            }
            else
            {
                button.anchorMin = new Vector2(0.64f, 0.76f);
                button.anchorMax = new Vector2(0.96f, 0.82f);
            }
            button.offsetMin = Vector2.zero;
            button.offsetMax = Vector2.zero;
            button.SetAsLastSibling();

            var pill = button.GetComponent<Button>();
            if (pill != null)
                GeidaiUiButtonChrome.ApplyPillButton(pill, primary: false, compact: true);
        }

        /// <summary>プレイ中のトランプ置き場（タイトル下〜下端いっぱい）。</summary>
        public static void ApplyCardGridForPlay(RectTransform cardGrid)
        {
            if (cardGrid == null) return;
            float bottom = 0.04f;
            float top = 0.88f;
            if (Geidai.Common.UI.GeidaiUiLayout.IsPortraitTallScreen)
            {
                bottom = 0.08f;
                top = 0.77f;
            }
            else if (Screen.height >= Screen.width)
            {
                top = 0.78f;
            }

            cardGrid.anchorMin = new Vector2(0.02f, bottom);
            cardGrid.anchorMax = new Vector2(0.98f, top);
            cardGrid.offsetMin = Vector2.zero;
            cardGrid.offsetMax = Vector2.zero;
        }
    }
}
