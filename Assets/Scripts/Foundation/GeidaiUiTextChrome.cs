using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>統一タイポ装飾（行送り・縁取り・ソフトシャドウ）。</summary>
    public static class GeidaiUiTextChrome
    {
        public static void ApplyScreenTitle(Text text)
        {
            if (text == null) return;
            UiFontResolver.ApplyTo(text, HomeUiTheme.ScreenTitleLarge);
            text.color = HomeUiTheme.TitleOnBackground;
            text.fontStyle = FontStyle.Bold;
            text.lineSpacing = HomeUiTheme.LineSpacingTitle;
            text.alignByGeometry = true;
            EnsureOutline(text, HomeUiTheme.OutlineOnLightBackground, HomeUiTheme.OutlineDistanceTitle);
            EnsureShadow(text, new Color(0f, 0f, 0f, 0.32f), new Vector2(2f, -2f));
        }

        public static void ApplyBodyOnBackground(Text text)
        {
            if (text == null) return;
            UiFontResolver.ApplyTo(text, HomeUiTheme.Body);
            text.color = HomeUiTheme.FieldLabelOnBackground;
            text.fontStyle = FontStyle.Bold;
            text.lineSpacing = HomeUiTheme.LineSpacingBody;
            text.alignByGeometry = true;
            EnsureOutline(text, HomeUiTheme.OutlineOnLightBackground, HomeUiTheme.OutlineDistanceBody);
            RemoveShadow(text);
        }

        public static void ApplyBodyOnPanel(Text text)
        {
            if (text == null) return;
            UiFontResolver.ApplyTo(text, HomeUiTheme.Body);
            text.color = HomeUiTheme.MenuText;
            text.fontStyle = FontStyle.Bold;
            text.lineSpacing = HomeUiTheme.LineSpacingBody;
            text.alignByGeometry = true;
            RemoveOutline(text);
            RemoveShadow(text);
        }

        public static void ApplyFieldLabel(Text text)
        {
            if (text == null) return;
            UiFontResolver.ApplyTo(text, HomeUiTheme.FieldLabel);
            text.color = HomeUiTheme.MenuText;
            text.fontStyle = FontStyle.Bold;
            text.lineSpacing = HomeUiTheme.LineSpacingBody;
            RemoveOutline(text);
        }

        /// <summary>パネル内セクション見出し（つかうおと／こうか 等）。</summary>
        public static void ApplySectionHeading(Text text)
        {
            if (text == null) return;
            UiFontResolver.ApplyTo(text, HomeUiTheme.PanelTitle);
            text.color = HomeUiTheme.PrimaryActionFill;
            text.fontStyle = FontStyle.Bold;
            text.lineSpacing = HomeUiTheme.LineSpacingTight;
            text.alignByGeometry = true;
            RemoveShadow(text);
            RemoveOutline(text);
        }

        public static void ApplyMenuButtonLabel(Text text)
        {
            if (text == null) return;
            UiFontResolver.ApplyToButtonLabel(text, HomeUiTheme.MenuButtonLabel);
            text.color = HomeUiTheme.MenuText;
            text.fontStyle = FontStyle.Bold;
            text.lineSpacing = HomeUiTheme.LineSpacingTight;
            text.alignByGeometry = true;
            RemoveOutline(text);
        }

        public static void ApplyActionButtonLabel(Text text, bool onPrimaryFill, int fontSize = 0)
        {
            if (text == null) return;
            int size = fontSize > 0 ? fontSize : HomeUiTheme.ActionButtonLabel;
            UiFontResolver.ApplyToButtonLabel(text, size);
            text.color = onPrimaryFill ? HomeUiTheme.TitleOnBackground : HomeUiTheme.MenuText;
            text.fontStyle = FontStyle.Bold;
            text.lineSpacing = HomeUiTheme.LineSpacingTight;
            text.alignByGeometry = false;
            text.raycastTarget = false;
            if (onPrimaryFill)
            {
                EnsureOutline(text, HomeUiTheme.OutlineOnPrimaryFill, HomeUiTheme.OutlineDistanceButton);
                EnsureShadow(text, new Color(0f, 0f, 0f, 0.22f), new Vector2(1f, -1f));
            }
            else
            {
                RemoveOutline(text);
                RemoveShadow(text);
            }

            text.SetAllDirty();
        }

        public static void ApplyInputValue(Text text)
        {
            if (text == null) return;
            UiFontResolver.ApplyTo(text, HomeUiTheme.Body);
            text.color = HomeUiTheme.MenuText;
            text.lineSpacing = HomeUiTheme.LineSpacingBody;
            RemoveOutline(text);
        }

        public static void ApplyPlaceholder(Text text)
        {
            if (text == null) return;
            UiFontResolver.ApplyTo(text, HomeUiTheme.Placeholder);
            text.color = HomeUiTheme.PlaceholderText;
            RemoveOutline(text);
        }

        private static void EnsureOutline(Text text, Color color, Vector2 distance)
        {
            if (text == null) return;
            var outline = text.GetComponent<Outline>();
            if (outline == null) outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = distance;
            outline.useGraphicAlpha = true;
        }

        private static void RemoveOutline(Text text)
        {
            if (text == null) return;
            var outline = text.GetComponent<Outline>();
            if (outline == null) return;
            if (Application.isPlaying) Object.Destroy(outline);
            else Object.DestroyImmediate(outline);
        }

        private static void EnsureShadow(Text text, Color color, Vector2 distance)
        {
            if (text == null) return;
            var shadow = text.GetComponent<Shadow>();
            if (shadow == null) shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = distance;
            shadow.useGraphicAlpha = true;
        }

        private static void RemoveShadow(Text text)
        {
            if (text == null) return;
            var shadow = text.GetComponent<Shadow>();
            if (shadow != null)
            {
                if (Application.isPlaying) Object.Destroy(shadow);
                else Object.DestroyImmediate(shadow);
            }
        }
    }
}