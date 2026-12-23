using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Library
{
    /// <summary>音図鑑の縦優先レイアウト（フェーズ3）。</summary>
    public static class GeidaiLibraryPortraitLayout
    {
        private static bool IsPortrait => Screen.height >= Screen.width;

        public static void Apply(
            Button backButton,
            Text titleText,
            Dropdown categoryDropdown,
            Dropdown timbreDropdown,
            CuratedSoundListView listView,
            LibraryDetailPanel detailPanel)
        {
            GeidaiUiBackButtonChrome.Apply(backButton);
            LayoutTitle(titleText);
            LayoutFilterDropdowns(categoryDropdown, timbreDropdown);
            StyleFilters(categoryDropdown, timbreDropdown);

            var scroll = listView != null ? listView.GetComponentInParent<ScrollRect>() : null;
            if (scroll != null && scroll.viewport != null)
                EnsureListViewportMask(scroll.viewport);

            ApplyRegions(listView, scroll, detailPanel);
            ApplyGrid(listView, scroll);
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

        private static void LayoutFilterDropdowns(Dropdown category, Dropdown timbre)
        {
            float yMin = IsPortrait ? 0.81f : 0.75f;
            float yMax = IsPortrait ? 0.88f : 0.82f;
            LayoutDropdownRow(category, 0.04f, 0.48f, yMin, yMax);
            LayoutDropdownRow(timbre, 0.52f, 0.96f, yMin, yMax);
        }

        private static void LayoutDropdownRow(Dropdown dropdown, float xMin, float xMax, float yMin, float yMax)
        {
            if (dropdown == null) return;
            var rt = dropdown.transform as RectTransform;
            if (rt == null) return;
            rt.anchorMin = new Vector2(xMin, yMin);
            rt.anchorMax = new Vector2(xMax, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var le = dropdown.GetComponent<LayoutElement>();
            if (le == null) le = dropdown.gameObject.AddComponent<LayoutElement>();
            le.minHeight = 56f;
            le.preferredHeight = 56f;
        }

        private static void StyleFilters(Dropdown category, Dropdown timbre)
        {
            GeidaiUiControlTheme.ApplyDropdown(category);
            GeidaiUiControlTheme.ApplyDropdown(timbre);
        }

        private static void ApplyRegions(
            CuratedSoundListView listView,
            ScrollRect scroll,
            LibraryDetailPanel detailPanel)
        {
            if (detailPanel != null)
            {
                var detailRt = detailPanel.transform as RectTransform;
                if (detailRt != null)
                {
                    if (IsPortrait)
                    {
                        detailRt.anchorMin = new Vector2(0.05f, 0.06f);
                        detailRt.anchorMax = new Vector2(0.95f, 0.36f);
                    }
                    else
                    {
                        detailRt.anchorMin = new Vector2(0.05f, 0.06f);
                        detailRt.anchorMax = new Vector2(0.95f, 0.34f);
                    }

                    detailRt.offsetMin = Vector2.zero;
                    detailRt.offsetMax = Vector2.zero;
                }
            }

            var listHost = scroll != null ? scroll.transform as RectTransform : null;
            if (listHost != null)
            {
                if (IsPortrait)
                {
                    listHost.anchorMin = new Vector2(0.04f, 0.39f);
                    listHost.anchorMax = new Vector2(0.96f, 0.8f);
                }
                else
                {
                    listHost.anchorMin = new Vector2(0.04f, 0.34f);
                    listHost.anchorMax = new Vector2(0.96f, 0.73f);
                }

                listHost.offsetMin = Vector2.zero;
                listHost.offsetMax = Vector2.zero;
            }
        }

        private static void ApplyGrid(CuratedSoundListView listView, ScrollRect scroll)
        {
            if (listView == null || scroll == null || scroll.viewport == null) return;

            Canvas.ForceUpdateCanvases();
            float width = scroll.viewport.rect.width;
            if (width < 80f) width = 600f;

            int columns = IsPortrait ? 3 : (width > 700f ? 5 : 4);
            const float spacing = 12f;
            const float pad = 16f;
            float cellW = (width - pad - spacing * (columns - 1)) / columns;
            cellW = Mathf.Clamp(cellW, 100f, 200f);
            float cellH = cellW * 1.12f;

            listView.SetGridCellSize(new Vector2(cellW, cellH), columns);
        }

        private static void EnsureListViewportMask(RectTransform viewport)
        {
            if (viewport == null) return;
            if (viewport.GetComponent<RectMask2D>() == null)
                viewport.gameObject.AddComponent<RectMask2D>();
        }
    }
}