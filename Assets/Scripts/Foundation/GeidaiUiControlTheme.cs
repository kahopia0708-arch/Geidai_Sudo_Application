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
            var fill = slider.fillRect != null ? slider.fillRect.GetComponent<Image>() : null;
            if (fill != null) fill.color = HomeUiTheme.PrimaryActionFill;

            var background = slider.transform.Find("Background")?.GetComponent<Image>();
            if (background != null)
            {
                HomeUiImageUtil.ApplySolidFill(background,
                    new Color(HomeUiTheme.Background.r, HomeUiTheme.Background.g, HomeUiTheme.Background.b, 0.28f));
            }

            if (slider.handleRect != null)
            {
                var handle = slider.handleRect.GetComponent<Image>();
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