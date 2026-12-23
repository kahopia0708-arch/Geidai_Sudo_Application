using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Library
{
    /// <summary>音図鑑の縦画面向けレイアウト調整（フェーズ1）。</summary>
    public static class GeidaiLibraryUiPhase1
    {
        public static void ApplyPortraitListLayout(CuratedSoundListView listView, ScrollRect scroll)
        {
            if (listView == null || scroll == null || scroll.viewport == null) return;

            var viewport = scroll.viewport;
            float width = viewport.rect.width;
            if (width < 100f) width = 600f;

            int columns = 3;
            const float padding = 32f;
            const float spacing = 12f;
            float cellW = (width - padding - spacing * (columns - 1)) / columns;
            cellW = Mathf.Clamp(cellW, 140f, 220f);
            float cellH = cellW * 1.15f;

            listView.SetGridCellSize(new Vector2(cellW, cellH), columns);
        }

        public static void ApplyDetailPanelPortrait(RectTransform detailRect)
        {
            if (detailRect == null) return;
            detailRect.anchorMin = new Vector2(0.05f, 0.06f);
            detailRect.anchorMax = new Vector2(0.95f, 0.36f);
            detailRect.offsetMin = Vector2.zero;
            detailRect.offsetMax = Vector2.zero;
        }

        public static void ApplyListRegionPortrait(RectTransform listHost)
        {
            if (listHost == null) return;
            listHost.anchorMin = new Vector2(0.04f, 0.38f);
            listHost.anchorMax = new Vector2(0.96f, 0.72f);
            listHost.offsetMin = Vector2.zero;
            listHost.offsetMax = Vector2.zero;
        }
    }
}