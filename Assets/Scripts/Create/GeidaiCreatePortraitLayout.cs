using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Create
{
    /// <summary>おとづくり画面の縦優先レイアウト（横画面時はスクロールで下端はみ出しを防ぐ）。</summary>
    public static class GeidaiCreatePortraitLayout
    {
        private const float ActionRowYMin = 0.04f;
        private const float ActionRowYMax = 0.12f;
        private const float CardYMinPortrait = 0.14f;
        private const float CardYMaxPortrait = 0.895f;
        private const float CardYMinLandscape = 0.15f;
        private const float CardYMaxLandscape = 0.8f;
        private const float ActionRowYMaxLandscape = 0.11f;

        private static bool IsPortrait => Screen.height >= Screen.width;

        public static void Apply(Transform uiRoot, Button back, Button preview, Button save, Button stop)
        {
            if (uiRoot == null) return;

            GeidaiUiBackButtonChrome.Apply(back);
            LayoutHeader(uiRoot);
            LayoutActionRow(preview, save, stop, IsPortrait ? ActionRowYMax : ActionRowYMaxLandscape);

            var scroll = FindChild(uiRoot, "CreateScroll") as RectTransform;
            if (scroll != null)
            {
                float cardMin = IsPortrait ? CardYMinPortrait : CardYMinLandscape;
                float cardMax = IsPortrait ? CardYMaxPortrait : CardYMaxLandscape;
                scroll.anchorMin = new Vector2(0.04f, cardMin);
                scroll.anchorMax = new Vector2(0.96f, cardMax);
                scroll.anchoredPosition = Vector2.zero;
                scroll.sizeDelta = Vector2.zero;

                FitFormToViewport(scroll);
            }

            Canvas.ForceUpdateCanvases();
        }

        public static void RefitScrollContent(Transform uiRoot)
        {
            var scroll = FindChild(uiRoot, "CreateScroll") as RectTransform;
            if (scroll != null)
                FitFormToViewport(scroll);
        }

        private static void LayoutHeader(Transform uiRoot)
        {
            var title = GeidaiNavScreenTheme.FindTitleText(uiRoot);
            if (title == null) return;

            float yMin = IsPortrait ? 0.9f : 0.84f;
            float yMax = IsPortrait ? 0.97f : 0.92f;
            var titleRt = title.rectTransform;
            titleRt.anchorMin = new Vector2(0.32f, yMin);
            titleRt.anchorMax = new Vector2(0.96f, yMax);
            titleRt.offsetMin = Vector2.zero;
            titleRt.offsetMax = Vector2.zero;
            title.alignment = TextAnchor.MiddleCenter;
        }

        private static void FitFormToViewport(RectTransform scroll)
        {
            var scrollRect = scroll.GetComponent<ScrollRect>();
            if (scrollRect == null || scrollRect.viewport == null) return;

            scrollRect.horizontal = false;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;

            var viewport = scrollRect.viewport;
            EnsureViewportClipping(viewport);

            var form = viewport.Find("Form") as RectTransform;
            if (form == null) return;

            var layout = form.GetComponent<VerticalLayoutGroup>();
            if (layout == null) return;

            PrepareFormLayout(form, layout, compact: !IsPortrait);
            ResetSliderRowLayout(form, expandInPortrait: IsPortrait);
            CompactRecipeList(form, compact: !IsPortrait);

            LayoutRebuilder.ForceRebuildLayoutImmediate(form);
            Canvas.ForceUpdateCanvases();

            float viewportHeight = Mathf.Max(viewport.rect.height, 120f);
            float preferredHeight = LayoutUtility.GetPreferredHeight(form);

            if (TryApplyNoScrollFit(scrollRect, form, layout, viewportHeight, preferredHeight))
                return;

            PrepareFormLayout(form, layout, compact: !IsPortrait);
            ResetSliderRowLayout(form, expandInPortrait: false);
            CompactRecipeList(form, compact: !IsPortrait);
            ApplyScrollableForm(scrollRect, form, layout);
            LayoutRebuilder.ForceRebuildLayoutImmediate(form);
            scrollRect.verticalNormalizedPosition = 1f;
        }

        /// <summary>角丸カードの内側に収め、RectMask2D で矩形クリップする。</summary>
        private static void EnsureViewportClipping(RectTransform viewport)
        {
            if (viewport == null) return;

            const float insetX = 14f;
            const float insetBottom = 22f;
            const float insetTop = 12f;
            viewport.anchorMin = Vector2.zero;
            viewport.anchorMax = Vector2.one;
            viewport.offsetMin = new Vector2(insetX, insetBottom);
            viewport.offsetMax = new Vector2(-insetX, -insetTop);

            var legacyMask = viewport.GetComponent<Mask>();
            if (legacyMask != null)
                Object.DestroyImmediate(legacyMask);

            if (viewport.GetComponent<RectMask2D>() == null)
                viewport.gameObject.AddComponent<RectMask2D>();

            var image = viewport.GetComponent<Image>();
            if (image != null)
            {
                HomeUiImageUtil.ApplySolidFill(image, Color.white);
                image.raycastTarget = true;
            }
        }

        private static bool TryApplyNoScrollFit(
            ScrollRect scrollRect,
            RectTransform form,
            VerticalLayoutGroup layout,
            float viewportHeight,
            float preferredHeight)
        {
            if (!IsPortrait || preferredHeight > viewportHeight * 1.01f)
                return false;

            ApplyNoScrollFill(scrollRect, form, layout, viewportHeight);
            LayoutRebuilder.ForceRebuildLayoutImmediate(form);
            float afterHeight = LayoutUtility.GetPreferredHeight(form);
            if (afterHeight > viewportHeight * 1.01f)
                return false;

            return true;
        }

        private static void PrepareFormLayout(RectTransform form, VerticalLayoutGroup layout, bool compact)
        {
            var fitter = form.GetComponent<ContentSizeFitter>();
            if (fitter != null)
                Object.DestroyImmediate(fitter);

            layout.spacing = compact ? 5f : 8f;
            layout.padding = compact
                ? new RectOffset(20, 20, 10, 14)
                : new RectOffset(24, 24, 16, 20);
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;

            form.anchorMin = new Vector2(0f, 1f);
            form.anchorMax = new Vector2(1f, 1f);
            form.pivot = new Vector2(0.5f, 1f);
            form.anchoredPosition = Vector2.zero;
        }

        private static void ApplyNoScrollFill(ScrollRect scrollRect, RectTransform form, VerticalLayoutGroup layout, float viewportHeight)
        {
            scrollRect.vertical = false;
            form.sizeDelta = new Vector2(0f, viewportHeight);
            layout.childForceExpandHeight = true;
            DistributeSliderRows(form);
            LayoutRebuilder.ForceRebuildLayoutImmediate(form);
            form.anchoredPosition = Vector2.zero;
            scrollRect.verticalNormalizedPosition = 1f;
        }

        private static void ApplyScrollableForm(ScrollRect scrollRect, RectTransform form, VerticalLayoutGroup layout)
        {
            scrollRect.vertical = true;
            layout.childForceExpandHeight = false;

            var fitter = form.GetComponent<ContentSizeFitter>();
            if (fitter == null) fitter = form.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            LayoutRebuilder.ForceRebuildLayoutImmediate(form);
            form.anchoredPosition = Vector2.zero;
            scrollRect.verticalNormalizedPosition = 1f;
        }

        private static void CompactRecipeList(RectTransform form, bool compact)
        {
            var recipeList = form.Find("RecipeList");
            if (recipeList == null) return;

            var le = recipeList.GetComponent<LayoutElement>();
            if (le == null) le = recipeList.gameObject.AddComponent<LayoutElement>();
            le.minHeight = compact ? 56f : 72f;
            le.preferredHeight = compact ? 64f : 80f;
            le.flexibleHeight = 0f;
        }

        private static void ResetSliderRowLayout(RectTransform form, bool expandInPortrait)
        {
            var sliders = form.GetComponentsInChildren<Slider>(true);
            for (int i = 0; i < sliders.Length; i++)
            {
                var row = sliders[i].transform;
                while (row.parent != null && row.parent != form)
                    row = row.parent;
                if (row.parent != form) continue;

                var le = row.GetComponent<LayoutElement>();
                if (le == null) le = row.gameObject.AddComponent<LayoutElement>();
                le.minHeight = expandInPortrait ? 60f : 48f;
                le.preferredHeight = expandInPortrait ? 68f : 52f;
                le.flexibleHeight = 0f;
            }
        }

        private static void DistributeSliderRows(RectTransform form)
        {
            var sliders = form.GetComponentsInChildren<Slider>(true);
            for (int i = 0; i < sliders.Length; i++)
            {
                var row = sliders[i].transform;
                while (row.parent != null && row.parent != form)
                    row = row.parent;
                if (row.parent != form) continue;

                var le = row.GetComponent<LayoutElement>();
                if (le == null) le = row.gameObject.AddComponent<LayoutElement>();
                le.flexibleHeight = 1f;
            }
        }

        private static void LayoutActionRow(Button preview, Button save, Button stop, float yMax)
        {
            var buttons = new[] { preview, save, stop };
            int count = 0;
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i] != null) count++;

            if (count == 0) return;

            float width = 0.92f / count;
            float left = 0.04f;
            int index = 0;
            for (int i = 0; i < buttons.Length; i++)
            {
                var btn = buttons[i];
                if (btn == null) continue;

                var rt = btn.transform as RectTransform;
                if (rt == null) continue;

                float xMin = left + index * width;
                float xMax = xMin + width - 0.02f;
                rt.anchorMin = new Vector2(xMin, ActionRowYMin);
                rt.anchorMax = new Vector2(xMax, yMax);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                GeidaiUiButtonChrome.ApplyPillButton(btn, btn == preview, compact: !IsPortrait);

                index++;
            }
        }

        private static Transform FindChild(Transform root, string name)
        {
            if (root == null) return null;
            var direct = root.Find(name);
            if (direct != null) return direct;
            foreach (Transform child in root)
            {
                if (child.name == name) return child;
                var nested = FindChild(child, name);
                if (nested != null) return nested;
            }

            return null;
        }
    }
}