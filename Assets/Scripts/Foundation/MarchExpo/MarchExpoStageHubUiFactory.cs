using System;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation.MarchExpo
{
    /// <summary>シーン未配線時にステージハブ UI をランタイム生成する。</summary>
    public static class MarchExpoStageHubUiFactory
    {
        public static MarchExpoStageHubView CreateUnder(Transform parent, Action onFreePick)
        {
            var canvas = parent.GetComponentInParent<Canvas>();
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var root = new GameObject("MarchExpoStageHub", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(parent, false);
            var rootRt = root.GetComponent<RectTransform>();
            rootRt.anchorMin = new Vector2(0.05f, 0.15f);
            rootRt.anchorMax = new Vector2(0.95f, 0.92f);
            rootRt.offsetMin = rootRt.offsetMax = Vector2.zero;
            var bg = root.GetComponent<Image>();
            bg.color = new Color(1f, 0.97f, 0.9f, 0.96f);

            var status = CreateText(root.transform, font, "Status", 22, TextAnchor.UpperCenter,
                new Vector2(0.05f, 0.55f), new Vector2(0.95f, 0.95f));
            var points = CreateText(root.transform, font, "Points", 18, TextAnchor.UpperRight,
                new Vector2(0.55f, 0.42f), new Vector2(0.95f, 0.54f));

            var play = CreateButton(root.transform, font, "この ステージで あそぶ", 24,
                new Vector2(0.1f, 0.32f), new Vector2(0.9f, 0.46f), new Color(0.35f, 0.65f, 0.95f));
            var tier1 = CreateButton(root.transform, font, "はじめて（1から）", 18,
                new Vector2(0.1f, 0.22f), new Vector2(0.9f, 0.3f), new Color(0.55f, 0.85f, 0.55f));
            var tier25 = CreateButton(root.transform, font, "ちゅうきゅう（25から）", 18,
                new Vector2(0.1f, 0.14f), new Vector2(0.9f, 0.21f), new Color(0.85f, 0.75f, 0.45f));
            var tier65 = CreateButton(root.transform, font, "じょうきゅう（65から）", 18,
                new Vector2(0.1f, 0.06f), new Vector2(0.9f, 0.13f), new Color(0.85f, 0.55f, 0.55f));
            var free = CreateButton(root.transform, font, "ゲームを えらんで あそぶ", 18,
                new Vector2(0.1f, 0f), new Vector2(0.9f, 0.05f), new Color(0.75f, 0.75f, 0.8f));

            var view = root.AddComponent<MarchExpoStageHubView>();
            view.InjectForRuntime(root, status, points, play, tier1, tier25, tier65, free);
            view.Configure(onFreePick);
            return view;
        }

        private static Text CreateText(Transform parent, Font font, string name, int size, TextAnchor anchor,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = Color.black;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Button CreateButton(Transform parent, Font font, string label, int size,
            Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            var textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = textRt.offsetMax = Vector2.zero;
            var text = textGo.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.black;
            text.text = label;

            return go.GetComponent<Button>();
        }
    }
}