using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Common.UI
{
    /// <summary>
    /// 実行時・PlayMode テスト向けの UI レイアウト検査。
    /// 企画書の全文一致はせず、タップサイズ・文字サイズ・重なり・期待ラベルを機械検証する。
    /// </summary>
    public static class GeidaiUiLayoutValidator
    {
        public struct Issue
        {
            public string Path;
            public string Message;

            public Issue(string path, string message)
            {
                Path = path;
                Message = message;
            }

            public override string ToString() => string.IsNullOrEmpty(Path) ? Message : $"{Path}: {Message}";
        }

        public const float MinTapEdgePixels = 64f;

        public static List<Issue> ValidateButtonLabels(
            Transform root,
            IReadOnlyList<(string relativePath, string expectedContains)> buttons)
        {
            var issues = new List<Issue>();
            if (root == null || buttons == null) return issues;

            for (int i = 0; i < buttons.Count; i++)
            {
                var (path, expected) = buttons[i];
                var tr = string.IsNullOrEmpty(path) ? root : root.Find(path);
                if (tr == null)
                {
                    issues.Add(new Issue(path, "ボタンが見つかりません。"));
                    continue;
                }

                var text = tr.GetComponentInChildren<Text>(true);
                if (text == null || !text.gameObject.activeInHierarchy)
                {
                    issues.Add(new Issue(path, "ラベル Text がありません。"));
                    continue;
                }

                if (text.fontSize < 14)
                    issues.Add(new Issue(path, $"文字サイズが小さすぎます ({text.fontSize})。"));

                if (string.IsNullOrEmpty(text.text) || !text.text.Contains(expected))
                    issues.Add(new Issue(path, $"ラベル期待「{expected}」実際「{text.text}」。"));
            }

            return issues;
        }

        public static List<Issue> ValidateMinTapSize(RectTransform rect, Camera camera, string path = null)
        {
            var issues = new List<Issue>();
            if (rect == null) return issues;

            var screen = RectTransformHitTest.GetScreenRect(rect, camera);
            if (screen.width < MinTapEdgePixels || screen.height < MinTapEdgePixels)
            {
                issues.Add(new Issue(
                    path ?? rect.name,
                    $"タップ領域が {MinTapEdgePixels}px 未満 ({screen.width:F0}×{screen.height:F0})。"));
            }

            return issues;
        }

        public static List<Issue> ValidateNoSignificantOverlap(
            RectTransform a,
            RectTransform b,
            Camera camera,
            float minOverlapAreaPixels = 400f,
            string pairName = null)
        {
            var issues = new List<Issue>();
            if (a == null || b == null) return issues;

            if (RectTransformHitTest.Overlaps(a, b, camera, minOverlapAreaPixels))
            {
                issues.Add(new Issue(
                    pairName ?? $"{a.name}+{b.name}",
                    $"要素が重なっています (overlap ≥ {minOverlapAreaPixels}px²)。"));
            }

            return issues;
        }

        public static string FormatIssues(IReadOnlyList<Issue> issues)
        {
            if (issues == null || issues.Count == 0) return string.Empty;
            var lines = new List<string>(issues.Count);
            for (int i = 0; i < issues.Count; i++)
                lines.Add(issues[i].ToString());
            return string.Join("\n", lines);
        }
    }
}