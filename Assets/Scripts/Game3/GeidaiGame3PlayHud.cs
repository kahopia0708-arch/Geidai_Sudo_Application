using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Game3
{
    /// <summary>音ならべプレイ中の HUD（もどる＝難易度へ）。</summary>
    public static class GeidaiGame3PlayHud
    {
        public const string BackToDifficultyButtonName = "BuckButton";
        private const string PitchItemContainerName = "PitchItemContainer";

        public static void Apply(Transform hudRoot, Transform gamePanel)
        {
            if (gamePanel == null) return;

            LayoutGamePanel(gamePanel as RectTransform);
            LayoutPitchItemRow(gamePanel);

            var backTr = gamePanel.Find(BackToDifficultyButtonName);
            if (backTr == null) return;

            if (hudRoot != null && backTr.parent != hudRoot)
                backTr.SetParent(hudRoot, false);

            backTr.gameObject.SetActive(gamePanel.gameObject.activeSelf);
            GeidaiUiBackButtonChrome.Apply(backTr.GetComponent<Button>(), "もどる");
            backTr.SetAsLastSibling();
            Canvas.ForceUpdateCanvases();
        }

        public static void HidePlayBack(Transform hudRoot)
        {
            if (hudRoot == null) return;
            var back = hudRoot.Find(BackToDifficultyButtonName);
            if (back != null) back.gameObject.SetActive(false);
        }

        private static void LayoutGamePanel(RectTransform panelRt)
        {
            if (panelRt == null) return;

            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.anchoredPosition = Vector2.zero;

            bool portrait = Screen.height >= Screen.width;
            if (portrait)
            {
                panelRt.offsetMin = Vector2.zero;
                panelRt.offsetMax = Vector2.zero;
            }
            else
            {
                panelRt.offsetMin = Vector2.zero;
                panelRt.offsetMax = Vector2.zero;
                panelRt.sizeDelta = new Vector2(-1206f, -1488f);
            }
        }

        /// <summary>
        /// シーン既定は下端アンカー＋負の Y で、パネルを全画面にすると楽器列が画面外に出る。
        /// </summary>
        private static void LayoutPitchItemRow(Transform gamePanel)
        {
            var container = gamePanel.Find(PitchItemContainerName) as RectTransform;
            if (container == null) return;

            bool portrait = Screen.height >= Screen.width;
            if (portrait)
            {
                container.anchorMin = new Vector2(0.04f, 0.05f);
                container.anchorMax = new Vector2(0.96f, 0.24f);
                container.pivot = new Vector2(0.5f, 0.5f);
                container.anchoredPosition = Vector2.zero;
                container.sizeDelta = Vector2.zero;
            }
            else
            {
                container.anchorMin = new Vector2(0f, 0f);
                container.anchorMax = new Vector2(1f, 0f);
                container.pivot = new Vector2(0.5f, 0.5f);
                container.anchoredPosition = new Vector2(0f, -370f);
                container.sizeDelta = new Vector2(1126f, 180f);
            }
        }
    }
}