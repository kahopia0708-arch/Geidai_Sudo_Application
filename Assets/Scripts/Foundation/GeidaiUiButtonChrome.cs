using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>角丸ピル・タッチ高さ・押下フィードバックの共通ボタン仕上げ。</summary>
    public static class GeidaiUiButtonChrome
    {
        public static void ApplyPillButton(Button button, bool primary = false, bool compact = false)
        {
            if (button == null) return;

            var image = button.GetComponent<Image>();
            if (image != null)
            {
                var fill = primary ? HomeUiTheme.PrimaryActionFill : HomeUiTheme.PanelFill;
                HomeUiImageUtil.ApplyPillFill(image, fill);
                EnsureDropShadow(image);
            }

            if (!compact)
                EnsureMinHeight(button);
            else
                RemoveMinHeightConstraint(button);

            ConfigureColorTint(button);
            EnsureClickSound(button);

            var label = button.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                int fontSize = compact ? HomeUiTheme.HubButtonLabel : HomeUiTheme.ActionButtonLabel;
                GeidaiUiTextChrome.ApplyActionButtonLabel(label, primary, fontSize);
                label.transform.SetAsLastSibling();
                if (compact)
                {
                    ApplyLabelInsets(label.rectTransform,
                        HomeUiTheme.ButtonLabelHorizontalInsetCompact,
                        HomeUiTheme.ButtonLabelVerticalInsetCompact);
                }
                else
                {
                    ApplyLabelInsets(label.rectTransform);
                }
            }
        }

        public static void ApplyMenuRowButton(Button button)
        {
            if (button == null) return;
            EnsureClickSound(button);
            var image = button.GetComponent<Image>();
            if (image != null)
                EnsureDropShadow(image);
            EnsureMinHeight(button);
            ConfigureColorTint(button);
            var label = button.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                GeidaiUiTextChrome.ApplyMenuButtonLabel(label);
                ApplyLabelInsets(label.rectTransform, HomeUiTheme.MenuLabelHorizontalInset, 6f);
            }
        }

        private static void EnsureMinHeight(Button button)
        {
            var layout = button.GetComponent<LayoutElement>();
            if (layout == null) layout = button.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = HomeUiTheme.ButtonMinHeight;
            layout.preferredHeight = HomeUiTheme.ButtonMinHeight;
        }

        private static void RemoveMinHeightConstraint(Button button)
        {
            if (button == null) return;
            var layout = button.GetComponent<LayoutElement>();
            if (layout == null) return;
            layout.minHeight = -1f;
            layout.preferredHeight = -1f;
        }

        private static void ApplyLabelInsets(RectTransform labelRt, float horizontal = -1f, float vertical = -1f)
        {
            if (labelRt == null) return;
            float h = horizontal >= 0f ? horizontal : HomeUiTheme.ButtonLabelHorizontalInset;
            float v = vertical >= 0f ? vertical : HomeUiTheme.ButtonLabelVerticalInset;
            labelRt.offsetMin = new Vector2(h, v);
            labelRt.offsetMax = new Vector2(-h, -v);
        }

        private static void EnsureDropShadow(Image image)
        {
            var shadow = image.GetComponent<Shadow>();
            if (shadow == null) shadow = image.gameObject.AddComponent<Shadow>();
            shadow.effectColor = HomeUiTheme.ButtonDropShadow;
            shadow.effectDistance = HomeUiTheme.ButtonDropShadowDistance;
            shadow.useGraphicAlpha = true;
        }

        private static void EnsureClickSound(Button button)
        {
            if (button == null) return;
            if (button.GetComponent<GeidaiUiButtonClickSound>() == null)
                button.gameObject.AddComponent<GeidaiUiButtonClickSound>();
        }

        private static void ConfigureColorTint(Button button)
        {
            button.transition = Selectable.Transition.ColorTint;
            var colors = button.colors;
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.97f, 0.98f, 1f, 1f);
            colors.pressedColor = new Color(0.9f, 0.92f, 0.96f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.82f, 0.84f, 0.88f, 0.55f);
            button.colors = colors;
        }
    }
}