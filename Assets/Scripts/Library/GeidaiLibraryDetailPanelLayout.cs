using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Library
{
    /// <summary>詳細パネル内のヒーロー・本文・きくボタンを重ならないよう配置する。</summary>
    public static class GeidaiLibraryDetailPanelLayout
    {
        private static bool IsPortrait => Screen.height >= Screen.width;

        public static void Apply(
            RectTransform hero,
            Text hint,
            Text title,
            Text description,
            Text meta,
            Button playButton)
        {
            if (IsPortrait)
                ApplyPortrait(hero, hint, title, description, meta, playButton);
            else
                ApplyLandscape(hero, hint, title, description, meta, playButton);

            StyleTexts(hint, title, description, meta);
            StylePlayButton(playButton);
        }

        private static void ApplyPortrait(
            RectTransform hero,
            Text hint,
            Text title,
            Text description,
            Text meta,
            Button playButton)
        {
            SetAnchors(hero, 0.04f, 0.14f, 0.34f, 0.92f);
            SetAnchors(hint, 0.36f, 0.76f, 0.96f, 0.92f);
            SetAnchors(title, 0.36f, 0.6f, 0.96f, 0.76f);
            SetAnchors(description, 0.36f, 0.36f, 0.96f, 0.6f);
            SetAnchors(meta, 0.36f, 0.14f, 0.58f, 0.34f);
            SetAnchors(playButton, 0.6f, 0.14f, 0.96f, 0.34f);
        }

        private static void ApplyLandscape(
            RectTransform hero,
            Text hint,
            Text title,
            Text description,
            Text meta,
            Button playButton)
        {
            SetAnchors(hero, 0.03f, 0.1f, 0.28f, 0.9f);
            SetAnchors(hint, 0.3f, 0.72f, 0.72f, 0.9f);
            SetAnchors(title, 0.3f, 0.54f, 0.72f, 0.72f);
            SetAnchors(description, 0.3f, 0.28f, 0.72f, 0.54f);
            SetAnchors(meta, 0.3f, 0.1f, 0.72f, 0.26f);
            SetAnchors(playButton, 0.74f, 0.12f, 0.96f, 0.88f);
        }

        private static void SetAnchors(Component target, float xMin, float yMin, float xMax, float yMax)
        {
            if (target == null) return;
            var rt = target.transform as RectTransform;
            if (rt == null) return;
            rt.anchorMin = new Vector2(xMin, yMin);
            rt.anchorMax = new Vector2(xMax, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
        }

        private static void StyleTexts(Text hint, Text title, Text description, Text meta)
        {
            ApplyWrapped(hint, 22, TextAnchor.UpperLeft);
            ApplyWrapped(title, IsPortrait ? 36 : 30, TextAnchor.UpperLeft);
            ApplyWrapped(description, IsPortrait ? 28 : 24, TextAnchor.UpperLeft);
            ApplyWrapped(meta, 22, TextAnchor.UpperLeft);
        }

        private static void ApplyWrapped(Text text, int fontSize, TextAnchor alignment)
        {
            if (text == null) return;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = Mathf.Max(16, fontSize - 8);
            text.resizeTextMaxSize = fontSize;
        }

        private static void StylePlayButton(Button playButton)
        {
            if (playButton == null) return;
            GeidaiUiButtonChrome.ApplyPillButton(playButton, primary: false, compact: true);
            var label = playButton.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                label.alignment = TextAnchor.MiddleCenter;
                GeidaiUiTextChrome.ApplyActionButtonLabel(label, onPrimaryFill: false, HomeUiTheme.HubButtonLabel);
            }
        }
    }
}