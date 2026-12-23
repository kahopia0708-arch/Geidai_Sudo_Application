using UnityEngine;

namespace Geidai.Foundation
{
    /// <summary>
    /// ホーム基調 UI の共通カラー・タイポグラフィ（アプリ全体で統一）。
    /// </summary>
    public static class HomeUiTheme
    {
        /// <summary>UI改善指示ターゲット #8CC7F0。</summary>
        public static readonly Color Background = new Color(0.549f, 0.780f, 0.941f, 1f);

        /// <summary>UI改善指示ターゲット #2B2A4C。</summary>
        public static readonly Color MenuText = new Color(0.169f, 0.165f, 0.298f, 1f);
        public static readonly Color FieldLabelOnBackground = new Color(1f, 1f, 1f, 0.92f);
        public static readonly Color TitleOnBackground = Color.white;
        public static readonly Color InputFill = Color.white;
        public static readonly Color PanelFill = Color.white;

        /// <summary>主要アクション #FFD447。</summary>
        public static readonly Color PrimaryActionFill = new Color(1f, 0.831f, 0.278f, 1f);

        /// <summary>もどるボタン #2E7D5B。</summary>
        public static readonly Color BackActionFill = new Color(0.180f, 0.490f, 0.357f, 1f);

        /// <summary>ホームカード分類（ろくおん / づくり / あそび / ずかん）。</summary>
        public static readonly Color HomeCardRec = new Color(1f, 0.761f, 0.659f, 1f);
        public static readonly Color HomeCardCreate = new Color(0.851f, 0.816f, 0.961f, 1f);
        public static readonly Color HomeCardPlay = new Color(1f, 0.831f, 0.278f, 1f);
        public static readonly Color HomeCardLibrary = new Color(0.749f, 0.910f, 0.784f, 1f);
        public static readonly Color HomeCardDefault = Color.white;

        /// <summary>画面上部タイトル（せってい / おとあそび 等）。</summary>
        public const int ScreenTitle = 52;

        /// <summary>メイン画面タイトル（おとづくり・ろくおん 等・一回り大きく）。</summary>
        public const int ScreenTitleLarge = 60;

        /// <summary>ホームメニューボタンラベル。</summary>
        public const int MenuButtonLabel = 54;

        /// <summary>プロフィールパネル見出し。</summary>
        public const int PanelTitle = 44;

        /// <summary>本文・入力値・パネル統計行。</summary>
        public const int Body = 36;

        /// <summary>フィールドラベル・バッジニックネーム。</summary>
        public const int FieldLabel = 32;

        /// <summary>プレースホルダー文字。</summary>
        public const int Placeholder = 30;

        /// <summary>確定／戻る等のアクションボタン。</summary>
        public const int ActionButtonLabel = 38;

        /// <summary>ステージハブ等の狭いピルボタン用。</summary>
        public const int HubButtonLabel = 32;

        public const float LineSpacingTitle = 1.05f;
        public const float LineSpacingBody = 1.12f;
        public const float LineSpacingTight = 1f;

        /// <summary>展示 iPad 向けタッチターゲット（ピルボタン最小高さ）。</summary>
        public const float ButtonMinHeight = 96f;

        public const float ButtonLabelHorizontalInset = 28f;
        public const float ButtonLabelVerticalInset = 10f;
        public const float MenuLabelHorizontalInset = 120f;

        public static readonly Color ButtonDropShadow = new Color(0.12f, 0.18f, 0.28f, 0.24f);
        public static readonly Vector2 ButtonDropShadowDistance = new Vector2(0f, -5f);

        /// <summary>青背景上の白文字・明色文字用の縁取り。</summary>
        public static readonly Color OutlineOnLightBackground = new Color(0.1f, 0.16f, 0.26f, 0.85f);

        /// <summary>青ピル上の白文字用。</summary>
        public static readonly Color OutlineOnPrimaryFill = new Color(0.08f, 0.14f, 0.24f, 0.9f);

        /// <summary>白ピル上の濃い文字用（ごく薄く）。</summary>
        public static readonly Color OutlineOnPanelText = new Color(1f, 1f, 1f, 0.65f);

        public static readonly Vector2 OutlineDistanceTitle = new Vector2(2f, -2f);
        public static readonly Vector2 OutlineDistanceBody = new Vector2(1.5f, -1.5f);
        public static readonly Vector2 OutlineDistanceButton = new Vector2(1.25f, -1.25f);

        public const float ButtonLabelHorizontalInsetCompact = 14f;
        public const float ButtonLabelVerticalInsetCompact = 4f;

        public static Color PlaceholderText =>
            new Color(MenuText.r, MenuText.g, MenuText.b, 0.55f);
    }
}
