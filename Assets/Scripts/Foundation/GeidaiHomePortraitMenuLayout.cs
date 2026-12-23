using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>ホームメニューを縦長画面向け 2×2 グリッドに整える（フェーズ2・ホーム先行）。</summary>
    public static class GeidaiHomePortraitMenuLayout
    {
        public static void ConfigureMenuRegion(RectTransform menuContainer, bool reserveTopForMarchBanner)
        {
            if (menuContainer == null) return;

            float top = reserveTopForMarchBanner ? 0.78f : 0.86f;
            menuContainer.anchorMin = new Vector2(0.06f, 0.08f);
            menuContainer.anchorMax = new Vector2(0.94f, top);
            menuContainer.offsetMin = Vector2.zero;
            menuContainer.offsetMax = Vector2.zero;
        }

        public static void ApplyGrid(RectTransform menuContainer, int itemCount)
        {
            if (menuContainer == null || itemCount <= 0) return;

            // LayoutGroup は同一 GameObject に1つだけ。Destroy はフレーム末まで残るため、
            // 同フレームで Grid を足すと AddComponent が失敗して null になることがある。
            var vertical = menuContainer.GetComponent<VerticalLayoutGroup>();
            if (vertical != null)
                Object.DestroyImmediate(vertical);

            var contentFitter = menuContainer.GetComponent<ContentSizeFitter>();
            if (contentFitter != null)
                Object.DestroyImmediate(contentFitter);

            var grid = menuContainer.GetComponent<GridLayoutGroup>();
            if (grid == null)
                grid = menuContainer.gameObject.AddComponent<GridLayoutGroup>();

            if (grid == null)
            {
                Debug.LogError("[Home] GridLayoutGroup を追加できませんでした。");
                return;
            }

            const int columns = 2;
            int rows = Mathf.Max(1, Mathf.CeilToInt(itemCount / (float)columns));

            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = columns;
            grid.childAlignment = TextAnchor.MiddleCenter;
            grid.padding = new RectOffset(8, 8, 8, 8);
            grid.spacing = new Vector2(16f, 16f);

            Canvas.ForceUpdateCanvases();
            float width = menuContainer.rect.width;
            float height = menuContainer.rect.height;
            if (width < 80f) width = 600f;
            if (height < 80f) height = 700f;

            float padX = grid.padding.left + grid.padding.right;
            float padY = grid.padding.top + grid.padding.bottom;
            float cellW = (width - padX - grid.spacing.x * (columns - 1)) / columns;
            float cellH = (height - padY - grid.spacing.y * (rows - 1)) / rows;
            cellW = Mathf.Clamp(cellW, 140f, 420f);
            cellH = Mathf.Clamp(cellH, 120f, Mathf.Min(320f, cellW * 1.05f));

            grid.cellSize = new Vector2(cellW, cellH);

            for (int i = 0; i < menuContainer.childCount; i++)
            {
                var child = menuContainer.GetChild(i) as RectTransform;
                if (child == null) continue;
                var layout = child.GetComponent<LayoutElement>();
                if (layout != null)
                {
                    if (Application.isPlaying) Object.Destroy(layout);
                    else Object.DestroyImmediate(layout);
                }

                child.anchorMin = new Vector2(0.5f, 0.5f);
                child.anchorMax = new Vector2(0.5f, 0.5f);
                child.sizeDelta = grid.cellSize;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(menuContainer);
        }
    }
}