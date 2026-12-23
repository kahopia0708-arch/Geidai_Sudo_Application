using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Common.UI
{
    /// <summary>
    /// フェーズ1: 縦展示向けの表示崩れ・英語表記のランタイム修正（ロジック不改変）。
    /// </summary>
    public static class GeidaiGameUiPhase1
    {
        private static readonly string[] BackEnglish =
        {
            "Return", "return", "BACK", "Back"
        };

        public static void ApplyBackLabels(Transform screenRoot)
        {
            if (screenRoot == null) return;
            foreach (var text in screenRoot.GetComponentsInChildren<Text>(true))
            {
                if (text == null || string.IsNullOrEmpty(text.text)) continue;
                var trimmed = text.text.Trim();
                for (int i = 0; i < BackEnglish.Length; i++)
                {
                    if (trimmed != BackEnglish[i]) continue;
                    text.text = "もどる";
                    break;
                }

                if (trimmed.StartsWith("Return"))
                    text.text = "もどる";
            }
        }

        /// <summary>ゲーム画面下部の装飾帯（色の違うバー）を非表示にする。</summary>
        public static void HideStrayBottomBands(Transform screenRoot, float maxHeightFraction = 0.08f)
        {
            if (screenRoot == null) return;
            var rootRt = screenRoot as RectTransform;
            if (rootRt == null) return;

            foreach (var img in screenRoot.GetComponentsInChildren<Image>(true))
            {
                if (img == null || img == rootRt.GetComponent<Image>()) continue;
                var rt = img.rectTransform;
                if (rt == null) continue;
                if (rt.anchorMin.y > 0.02f) continue;
                if (rt.anchorMax.y > maxHeightFraction) continue;
                if (rt.rect.height > Screen.height * maxHeightFraction * 1.2f) continue;

                bool wide = rt.anchorMin.x < 0.1f && rt.anchorMax.x > 0.9f;
                if (!wide) continue;

                var name = img.gameObject.name.ToLowerInvariant();
                if (name.Contains("button") || name.Contains("slot") || name.Contains("safe")
                    || name.Contains("pitch") || name.Contains("instrument"))
                    continue;

                img.enabled = false;
            }
        }
    }
}