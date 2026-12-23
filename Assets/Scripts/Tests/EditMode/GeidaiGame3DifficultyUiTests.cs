using System.Collections.Generic;
using Geidai.Common.UI;
using Geidai.Game3;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Tests.EditMode
{
    /// <summary>
    /// Game3 難易度 UI の期待仕様をランタイム適用後に検証する（シーンロード不要の合成階層）。
    /// スクリーンショット差分は PlayMode + Unity CLI で別途。
    /// </summary>
    public class GeidaiGame3DifficultyUiTests
    {
        [Test]
        public void Apply_SetsFourJapaneseLabels_AndBackDoesNotOverlapFirstRow()
        {
            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(768, 1024);

            var panel = CreatePanel(canvasGo.transform);
            GeidaiGame3DifficultyUi.Apply(panel);

            var expectations = new List<(string path, string expected)>
            {
                ("EasyButton", "かんたん"),
                ("NormalButton", "ふつう"),
                ("DifficultButton", "むずかしい"),
                ("VeryDifficultButton", "とても"),
                (GeidaiGame3DifficultyUi.BackButtonName, "もどる"),
            };

            var labelIssues = GeidaiUiLayoutValidator.ValidateButtonLabels(panel, expectations);
            Assert.IsEmpty(labelIssues, GeidaiUiLayoutValidator.FormatIssues(labelIssues));

            var back = panel.Find(GeidaiGame3DifficultyUi.BackButtonName) as RectTransform;
            var easy = panel.Find("EasyButton") as RectTransform;
            var overlapIssues = GeidaiUiLayoutValidator.ValidateNoSignificantOverlap(
                back,
                easy,
                canvas.worldCamera,
                minOverlapAreaPixels: 100f,
                pairName: "back+easy");

            Assert.IsEmpty(overlapIssues, GeidaiUiLayoutValidator.FormatIssues(overlapIssues));

            Object.DestroyImmediate(canvasGo);
        }

        private static Transform CreatePanel(Transform parent)
        {
            var panelGo = new GameObject("DifficultySelectPanel", typeof(RectTransform));
            panelGo.transform.SetParent(parent, false);
            var panelRt = panelGo.GetComponent<RectTransform>();
            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;

            CreateButton(panelGo.transform, GeidaiGame3DifficultyUi.BackButtonName, "Return");
            CreateButton(panelGo.transform, "EasyButton", "Easy");
            CreateButton(panelGo.transform, "NormalButton", "Normal");
            CreateButton(panelGo.transform, "DifficultButton", "Difficult");
            CreateButton(panelGo.transform, "VeryDifficultButton", "Very Difficult");

            return panelGo.transform;
        }

        private static void CreateButton(Transform parent, string name, string caption)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(300, 200);

            var labelGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(go.transform, false);
            var label = labelGo.GetComponent<Text>();
            label.text = caption;
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.alignment = TextAnchor.MiddleCenter;
            var labelRt = label.rectTransform;
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
        }
    }
}