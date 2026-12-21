using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation.MarchExpo
{
    /// <summary>三月展示のランタイム UI をホーム基調に揃える。</summary>
    public static class MarchExpoUiStyles
    {
        public static void ApplyPanelBackground(Image image)
        {
            if (image == null) return;
            HomeUiImageUtil.ApplyPillFill(image, HomeUiTheme.PanelFill);
            image.color = new Color(1f, 1f, 1f, 0.96f);
        }

        public static Text CreateText(Transform parent, string name, int fontSize, TextAnchor anchor,
            Vector2 anchorMin, Vector2 anchorMax, string text = null)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var label = go.GetComponent<Text>();
            label.alignment = anchor;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            UiFontResolver.ApplyTo(label, fontSize);
            label.color = HomeUiTheme.MenuText;
            label.fontStyle = FontStyle.Bold;
            label.lineSpacing = fontSize >= HomeUiTheme.Body
                ? HomeUiTheme.LineSpacingBody
                : HomeUiTheme.LineSpacingTight;
            label.alignByGeometry = true;
            if (!string.IsNullOrEmpty(text)) label.text = text;
            return label;
        }

        public static Button CreateButton(Transform parent, string name, string labelText, int _fontSize,
            Vector2 anchorMin, Vector2 anchorMax, bool primary = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            var textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = textRt.offsetMax = Vector2.zero;
            var text = textGo.GetComponent<Text>();
            text.text = labelText;
            text.alignment = TextAnchor.MiddleCenter;

            var button = go.GetComponent<Button>();
            GeidaiUiButtonChrome.ApplyPillButton(button, primary, compact: true);
            if (text != null)
            {
                text.text = labelText;
                GeidaiUiTextChrome.ApplyActionButtonLabel(text, primary, HomeUiTheme.HubButtonLabel);
            }

            return button;
        }
    }
}