using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>左上「もどる」— ナビ系と同じ白ピル・濃色文字（HomeUiTheme）。</summary>
    public static class GeidaiUiBackButtonChrome
    {
        public static void Apply(Button backButton, string label = "もどる")
        {
            if (backButton == null) return;

            var rt = backButton.transform as RectTransform;
            if (rt != null)
            {
                bool portrait = Screen.height >= Screen.width;
                float yMin = portrait ? 0.9f : 0.84f;
                float yMax = portrait ? 0.97f : 0.92f;
                rt.anchorMin = new Vector2(0.04f, yMin);
                rt.anchorMax = new Vector2(0.3f, yMax);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }

            GeidaiUiButtonChrome.ApplyPillButton(backButton, primary: false, compact: true);

            var text = backButton.GetComponentInChildren<Text>(true);
            if (text != null)
            {
                text.text = label;
                GeidaiUiTextChrome.ApplyActionButtonLabel(text, onPrimaryFill: false, HomeUiTheme.HubButtonLabel);
            }
        }
    }
}