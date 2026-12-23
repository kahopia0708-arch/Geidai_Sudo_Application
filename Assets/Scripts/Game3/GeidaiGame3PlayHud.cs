using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Game3
{
    /// <summary>音ならべプレイ中の HUD（もどる＝難易度へ）。</summary>
    public static class GeidaiGame3PlayHud
    {
        public const string BackToDifficultyButtonName = "BuckButton";

        public static void Apply(Transform hudRoot, Transform gamePanel)
        {
            if (gamePanel == null) return;

            if (gamePanel is RectTransform panelRt)
            {
                panelRt.anchorMin = Vector2.zero;
                panelRt.anchorMax = Vector2.one;
                panelRt.offsetMin = Vector2.zero;
                panelRt.offsetMax = Vector2.zero;
            }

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
    }
}