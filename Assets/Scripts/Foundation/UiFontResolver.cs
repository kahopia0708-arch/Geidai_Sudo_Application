using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>
    /// 実行時に OS 日本語フォントを解決する（Editor 生成 UI の m_Font 未保存対策）。
    /// </summary>
    public static class UiFontResolver
    {
        /// <summary>動的フォントのグリフを大きめで確保し、表示サイズ変更時のボケ・細さを防ぐ。</summary>
        private const int DynamicFontRasterSize = 96;

        private static readonly string[] JapaneseFontCandidates =
        {
            "Hiragino Sans",
            "Hiragino Maru Gothic ProN",
            "Hiragino Kaku Gothic ProN",
            "Yu Gothic UI",
            "Yu Gothic",
            "Meiryo UI",
            "Meiryo",
            "Noto Sans CJK JP",
            "Apple SD Gothic Neo",
            "Arial Unicode MS",
            "Arial"
        };

        private const string BundledFontResourcesPath = "Geidai/Fonts/NotoSansJP-Bold";

        private static Font _cached;

        public static Font Resolve(int fontSize = 32)
        {
            if (_cached != null) return _cached;

            _cached = Resources.Load<Font>(BundledFontResourcesPath);
            if (_cached != null) return _cached;

            var raster = Mathf.Max(DynamicFontRasterSize, fontSize);
            _cached = Font.CreateDynamicFontFromOSFont(JapaneseFontCandidates, raster);

            if (_cached != null) return _cached;

            _cached = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")
                      ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            return _cached;
        }

        public static void ApplyTo(Text text, int fontSize)
        {
            if (text == null) return;
            text.font = Resolve(fontSize);
            text.fontSize = fontSize;
            text.supportRichText = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
        }

        /// <summary>ピル内ラベル（固定サイズ。BestFit は rect 未確定時に 0 になり空白化しやすいため使わない）。</summary>
        public static void ApplyToButtonLabel(Text text, int fontSize)
        {
            if (text == null) return;
            ApplyTo(text, fontSize);
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.resizeTextForBestFit = false;
            RequestGlyphs(text);
        }

        private static void RequestGlyphs(Text text)
        {
            if (text == null || text.font == null || string.IsNullOrEmpty(text.text)) return;
            text.font.RequestCharactersInTexture(text.text, text.fontSize, text.fontStyle);
        }

        public static void ApplyToChildren(Transform root, int fontSize)
        {
            if (root == null) return;
            foreach (var text in root.GetComponentsInChildren<Text>(true))
                ApplyTo(text, fontSize);
        }
    }
}
