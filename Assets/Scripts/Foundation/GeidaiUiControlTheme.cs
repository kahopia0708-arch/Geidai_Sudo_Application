using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>スライダー・トグル・ドロップダウンをホーム基調色に揃える。</summary>
    public static class GeidaiUiControlTheme
    {
        public static void ApplySlider(Slider slider)
        {
            if (slider == null) return;

            var sliderRt = slider.transform as RectTransform;
            if (sliderRt != null && sliderRt.rect.height < 40f)
                sliderRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 56f);

            var le = slider.GetComponent<LayoutElement>();
            if (le == null) le = slider.gameObject.AddComponent<LayoutElement>();
            le.minHeight = 56f;
            le.preferredHeight = 56f;

            var backgroundRt = slider.transform.Find("Background") as RectTransform;
            if (backgroundRt != null)
            {
                backgroundRt.anchorMin = new Vector2(0f, 0.35f);
                backgroundRt.anchorMax = new Vector2(1f, 0.65f);
                backgroundRt.offsetMin = Vector2.zero;
                backgroundRt.offsetMax = Vector2.zero;
            }

            var background = slider.transform.Find("Background")?.GetComponent<Image>();
            if (background != null)
            {
                HomeUiImageUtil.ApplySolidFill(background,
                    new Color(HomeUiTheme.MenuText.r, HomeUiTheme.MenuText.g, HomeUiTheme.MenuText.b, 0.12f));
            }

            if (slider.fillRect != null)
            {
                var fillRt = slider.fillRect;
                fillRt.anchorMin = new Vector2(0f, 0.35f);
                fillRt.anchorMax = new Vector2(1f, 0.65f);
                fillRt.offsetMin = Vector2.zero;
                fillRt.offsetMax = Vector2.zero;

                var fill = fillRt.GetComponent<Image>();
                if (fill != null) fill.color = HomeUiTheme.PrimaryActionFill;
            }

            if (slider.handleRect != null)
            {
                var handleRt = slider.handleRect;
                handleRt.sizeDelta = new Vector2(36f, 36f);
                var handle = handleRt.GetComponent<Image>();
                if (handle != null)
                {
                    HomeUiImageUtil.ApplyPillFill(handle, HomeUiTheme.PanelFill);
                    handle.color = Color.white;
                }
            }
        }

        public static void ApplyToggle(Toggle toggle)
        {
            if (toggle == null) return;
            var bg = toggle.transform.Find("Background")?.GetComponent<Image>();
            if (bg != null) HomeUiImageUtil.ApplySolidFill(bg, HomeUiTheme.PanelFill);

            var check = toggle.graphic as Image;
            if (check != null) check.color = HomeUiTheme.PrimaryActionFill;

            var label = toggle.GetComponentInChildren<Text>(true);
            if (label != null)
                GeidaiUiTextChrome.ApplyBodyOnPanel(label);
        }

        public static void ApplyDropdown(Dropdown dropdown)
        {
            if (dropdown == null) return;
            var image = dropdown.GetComponent<Image>();
            if (image != null) HomeUiImageUtil.ApplyInputFill(image);

            if (dropdown.captionText != null)
                GeidaiUiTextChrome.ApplyInputValue(dropdown.captionText);

            if (dropdown.itemText != null)
                GeidaiUiTextChrome.ApplyBodyOnPanel(dropdown.itemText);

            if (dropdown.template != null)
            {
                var templateImage = dropdown.template.GetComponent<Image>();
                if (templateImage != null)
                    HomeUiImageUtil.ApplySolidFill(templateImage, HomeUiTheme.PanelFill);

                foreach (var img in dropdown.template.GetComponentsInChildren<Image>(true))
                {
                    if (img.gameObject.name.Contains("Checkmark"))
                        img.color = HomeUiTheme.PrimaryActionFill;
                    else if (img.gameObject.name.Contains("Item Background"))
                        HomeUiImageUtil.ApplySolidFill(img, HomeUiTheme.PanelFill);
                }
            }
        }

        public static void ApplyAllUnder(Transform root)
        {
            if (root == null) return;
            foreach (var slider in root.GetComponentsInChildren<Slider>(true))
                ApplySlider(slider);
            foreach (var toggle in root.GetComponentsInChildren<Toggle>(true))
                ApplyToggle(toggle);
            foreach (var dropdown in root.GetComponentsInChildren<Dropdown>(true))
                ApplyDropdown(dropdown);
        }
    }
}