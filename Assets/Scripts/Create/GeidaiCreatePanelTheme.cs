using Geidai.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Create
{
    /// <summary>音作りスクロール領域をホーム／ゲーム選択と同じカード UI に揃える。</summary>
    public static class GeidaiCreatePanelTheme
    {
        public static void Apply(Transform uiRoot)
        {
            if (uiRoot == null) return;

            var title = GeidaiNavScreenTheme.FindTitleText(uiRoot);
            if (title != null)
            {
                GeidaiUiTextChrome.ApplyScreenTitle(title);
                var titleRt = title.rectTransform;
                if (titleRt != null && titleRt.sizeDelta.y < 96f)
                    titleRt.sizeDelta = new Vector2(titleRt.sizeDelta.x, 96f);
            }

            var scroll = FindChild(uiRoot, "CreateScroll");
            if (scroll != null)
            {
                GeidaiUiPanelChrome.ApplyCard(scroll.GetComponent<Image>(), strongShadow: true);

                // Viewport の Image は Mask 用。alpha=0 にすると子がすべてクリップされるため不透明のままにする。
                var viewportGo = scroll.Find("Viewport");
                if (viewportGo != null)
                {
                    var viewportImage = viewportGo.GetComponent<Image>();
                    if (viewportImage != null)
                    {
                        HomeUiImageUtil.ApplySolidFill(viewportImage, Color.white);
                        var mask = viewportGo.GetComponent<Mask>();
                        if (mask != null) mask.showMaskGraphic = false;
                    }
                }

                var form = scroll.Find("Viewport/Form");
                if (form != null)
                {
                    var layout = form.GetComponent<VerticalLayoutGroup>();
                    if (layout != null)
                    {
                        layout.padding = new RectOffset(32, 32, 28, 36);
                        layout.spacing = 14f;
                    }

                    StyleFormContents(form);

                    var formRt = form as RectTransform;
                    if (formRt != null)
                        LayoutRebuilder.ForceRebuildLayoutImmediate(formRt);
                }
            }

            var recipeList = FindChild(uiRoot, "RecipeList");
            if (recipeList != null)
            {
                var listImage = recipeList.GetComponent<Image>();
                if (listImage != null)
                    GeidaiUiPanelChrome.ApplyCard(listImage, strongShadow: false);
            }

            foreach (var input in uiRoot.GetComponentsInChildren<InputField>(true))
                GeidaiNavScreenTheme.StyleInputField(input);
        }

        private static void StyleFormContents(Transform form)
        {
            foreach (var text in form.GetComponentsInChildren<Text>(true))
            {
                if (text.transform.GetComponentInParent<Button>(true) != null) continue;
                if (IsDropdownTemplateText(text)) continue;

                ReplaceDeveloperOnlyCopy(text);

                if (IsSectionHeading(text))
                    GeidaiUiTextChrome.ApplySectionHeading(text);
                else if (text.fontSize >= HomeUiTheme.Body || text.gameObject.name == "PitchValue")
                    GeidaiUiTextChrome.ApplyBodyOnPanel(text);
                else
                    GeidaiUiTextChrome.ApplyFieldLabel(text);
            }

            foreach (var dropdown in form.GetComponentsInChildren<Dropdown>(true))
                StyleDropdownAsPill(dropdown);

            GeidaiUiControlTheme.ApplyAllUnder(form);
        }

        private static void ReplaceDeveloperOnlyCopy(Text text)
        {
            if (text == null || string.IsNullOrEmpty(text.text)) return;
            if (text.text.Contains("ON=A") || text.text.Contains("OFF=B"))
                text.text = "A と B の どちらを ちょうせいする？";
            if (text.text.Contains("A を ちょうせい") || text.text == "A を ちょうせい")
                text.text = "A を ちょうせいする";
        }

        private static bool IsSectionHeading(Text text)
        {
            if (text == null) return false;
            var n = text.gameObject.name;
            return n.EndsWith("Label") && !n.Contains("Value") && !n.Contains("PitchValue");
        }

        private static bool IsDropdownTemplateText(Text text)
        {
            var dropdown = text.GetComponentInParent<Dropdown>(true);
            if (dropdown == null) return false;
            return dropdown.template != null && text.transform.IsChildOf(dropdown.template);
        }

        private static void StyleDropdownAsPill(Dropdown dropdown)
        {
            if (dropdown == null) return;
            var image = dropdown.GetComponent<Image>();
            if (image != null)
            {
                HomeUiImageUtil.ApplyPillFill(image, HomeUiTheme.PanelFill);
                var le = dropdown.GetComponent<LayoutElement>();
                if (le == null) le = dropdown.gameObject.AddComponent<LayoutElement>();
                le.minHeight = 72f;
                le.preferredHeight = 72f;
            }

            GeidaiUiControlTheme.ApplyDropdown(dropdown);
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