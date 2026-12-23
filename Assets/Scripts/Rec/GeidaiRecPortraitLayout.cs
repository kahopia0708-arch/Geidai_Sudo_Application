using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Rec
{
    /// <summary>ろくおん画面の縦優先レイアウト（フェーズ3）。録音 CTA を中央に大きく、状態・再生／保存は下段。</summary>
    public static class GeidaiRecPortraitLayout
    {
        private static bool IsPortrait => Screen.height >= Screen.width;

        public static void Apply(
            Transform uiRoot,
            Button backButton,
            Text titleText,
            Text statusText,
            Button recordButton,
            Button playButton,
            Button saveButton)
        {
            GeidaiUiBackButtonChrome.Apply(backButton);
            LayoutTitle(titleText);
            LayoutStatus(statusText);
            LayoutRecordButton(recordButton);
            LayoutSecondaryActions(playButton, saveButton);

            if (recordButton != null)
                StyleRecordCta(recordButton);
            if (playButton != null)
                GeidaiUiButtonChrome.ApplyPillButton(playButton, primary: false);
            if (saveButton != null)
                GeidaiUiButtonChrome.ApplyPillButton(saveButton, primary: false);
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

        private static void LayoutStatus(Text statusText)
        {
            if (statusText == null) return;
            var rt = statusText.rectTransform;
            if (IsPortrait)
            {
                rt.anchorMin = new Vector2(0.06f, 0.81f);
                rt.anchorMax = new Vector2(0.94f, 0.89f);
            }
            else
            {
                rt.anchorMin = new Vector2(0.08f, 0.74f);
                rt.anchorMax = new Vector2(0.92f, 0.82f);
            }

            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            statusText.alignment = TextAnchor.MiddleCenter;
            GeidaiUiTextChrome.ApplyBodyOnBackground(statusText);
        }

        private static void LayoutRecordButton(Button recordButton)
        {
            if (recordButton == null) return;
            var rt = recordButton.transform as RectTransform;
            if (rt == null) return;

            if (IsPortrait)
            {
                rt.anchorMin = new Vector2(0.18f, 0.44f);
                rt.anchorMax = new Vector2(0.82f, 0.64f);
            }
            else
            {
                rt.anchorMin = new Vector2(0.28f, 0.46f);
                rt.anchorMax = new Vector2(0.72f, 0.66f);
            }

            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var le = recordButton.GetComponent<LayoutElement>();
            if (le == null) le = recordButton.gameObject.AddComponent<LayoutElement>();
            le.minHeight = IsPortrait ? 120f : 96f;
            le.preferredHeight = le.minHeight;
        }

        private static void LayoutSecondaryActions(Button playButton, Button saveButton)
        {
            float yMin = IsPortrait ? 0.26f : 0.22f;
            float yMax = IsPortrait ? 0.34f : 0.3f;
            LayoutActionButton(playButton, 0.06f, 0.48f, yMin, yMax);
            LayoutActionButton(saveButton, 0.52f, 0.94f, yMin, yMax);
        }

        private static void LayoutActionButton(Button button, float xMin, float xMax, float yMin, float yMax)
        {
            if (button == null) return;
            var rt = button.transform as RectTransform;
            if (rt == null) return;
            rt.anchorMin = new Vector2(xMin, yMin);
            rt.anchorMax = new Vector2(xMax, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var le = button.GetComponent<LayoutElement>();
            if (le == null) le = button.gameObject.AddComponent<LayoutElement>();
            le.minHeight = 72f;
            le.preferredHeight = 72f;
        }

        private static void StyleRecordCta(Button recordButton)
        {
            GeidaiUiButtonChrome.ApplyPillButton(recordButton, primary: false);
            var image = recordButton.GetComponent<Image>();
            if (image != null)
                HomeUiImageUtil.ApplyPillFill(image, HomeUiTheme.HomeCardRec);
        }
    }
}