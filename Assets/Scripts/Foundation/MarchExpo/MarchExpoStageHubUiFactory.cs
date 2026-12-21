using System;
using System.Collections.Generic;
using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation.MarchExpo
{
    /// <summary>シーン未配線時にステージハブ UI をランタイム生成する。</summary>
    public static class MarchExpoStageHubUiFactory
    {
        private static readonly Dictionary<string, string> ButtonLabels = new Dictionary<string, string>
        {
            { "PlayStage", "この ステージで あそぶ" },
            { "Tier1", "はじめて（1から）" },
            { "Tier25", "ちゅうきゅう（25から）" },
            { "Tier65", "じょうきゅう（65から）" },
            { "FreePick", "ゲームを えらんで あそぶ" }
        };

        public static MarchExpoStageHubView CreateUnder(RectTransform parent, Action onFreePick)
        {
            if (parent == null) return null;

            var root = new GameObject("MarchExpoStageHub", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(parent, false);
            root.transform.SetAsLastSibling();
            var rootRt = root.GetComponent<RectTransform>();
            rootRt.anchorMin = new Vector2(0.04f, 0.14f);
            rootRt.anchorMax = new Vector2(0.96f, 0.72f);
            rootRt.offsetMin = rootRt.offsetMax = Vector2.zero;
            MarchExpoUiStyles.ApplyPanelBackground(root.GetComponent<Image>());

            var status = MarchExpoUiStyles.CreateText(root.transform, "Status", HomeUiTheme.Body,
                TextAnchor.UpperCenter, new Vector2(0.05f, 0.78f), new Vector2(0.95f, 0.98f));
            var points = MarchExpoUiStyles.CreateText(root.transform, "Points", HomeUiTheme.FieldLabel,
                TextAnchor.UpperRight, new Vector2(0.5f, 0.66f), new Vector2(0.95f, 0.78f));

            var play = MarchExpoUiStyles.CreateButton(root.transform, "PlayStage", ButtonLabels["PlayStage"],
                HomeUiTheme.HubButtonLabel, new Vector2(0.06f, 0.54f), new Vector2(0.94f, 0.66f), true);
            var tier1 = MarchExpoUiStyles.CreateButton(root.transform, "Tier1", ButtonLabels["Tier1"],
                HomeUiTheme.HubButtonLabel, new Vector2(0.06f, 0.41f), new Vector2(0.94f, 0.52f));
            var tier25 = MarchExpoUiStyles.CreateButton(root.transform, "Tier25", ButtonLabels["Tier25"],
                HomeUiTheme.HubButtonLabel, new Vector2(0.06f, 0.28f), new Vector2(0.94f, 0.39f));
            var tier65 = MarchExpoUiStyles.CreateButton(root.transform, "Tier65", ButtonLabels["Tier65"],
                HomeUiTheme.HubButtonLabel, new Vector2(0.06f, 0.15f), new Vector2(0.94f, 0.26f));
            var free = MarchExpoUiStyles.CreateButton(root.transform, "FreePick", ButtonLabels["FreePick"],
                HomeUiTheme.HubButtonLabel, new Vector2(0.06f, 0.02f), new Vector2(0.94f, 0.13f));

            var view = root.AddComponent<MarchExpoStageHubView>();
            view.InjectForRuntime(root, status, points, play, tier1, tier25, tier65, free);
            view.Configure(onFreePick);
            RefreshTheme(view);
            return view;
        }

        public static bool HubButtonsHaveVisibleLabels(MarchExpoStageHubView view)
        {
            if (view == null) return false;
            foreach (var button in view.GetComponentsInChildren<Button>(true))
            {
                if (!ButtonLabels.ContainsKey(button.gameObject.name)) continue;
                var label = button.GetComponentInChildren<Text>(true);
                if (label == null || string.IsNullOrWhiteSpace(label.text)) return false;
            }

            return true;
        }

        /// <summary>既存ハブのボタン文字切れ・フォント更新（Play 中に再入場したとき）。</summary>
        public static void RefreshTheme(MarchExpoStageHubView view)
        {
            if (view == null) return;
            foreach (var text in view.GetComponentsInChildren<Text>(true))
            {
                if (text.transform.GetComponentInParent<Button>(true) != null) continue;
                if (text.fontSize >= HomeUiTheme.Body)
                    GeidaiUiTextChrome.ApplyBodyOnPanel(text);
                else
                    GeidaiUiTextChrome.ApplyFieldLabel(text);
            }

            foreach (var button in view.GetComponentsInChildren<Button>(true))
            {
                bool primary = button.gameObject.name == "PlayStage";
                if (ButtonLabels.TryGetValue(button.gameObject.name, out var caption))
                {
                    var label = button.GetComponentInChildren<Text>(true);
                    if (label != null) label.text = caption;
                }

                GeidaiUiButtonChrome.ApplyPillButton(button, primary, compact: true);
            }
        }
    }
}