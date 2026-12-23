using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>ホーム／おとずかんと同じ基調色・ピルボタンをナビ系画面（録音・音作り・ゲーム選択）へ適用する。</summary>
    public static class GeidaiNavScreenTheme
    {
        public static void Apply(
            Transform screenRoot,
            Text titleText = null,
            Button[] pillButtons = null,
            Button[] primaryButtons = null,
            Text[] bodyTexts = null,
            bool styleAllButtons = true)
        {
            ApplyCameraBackground();

            var bg = FindBackgroundImage(screenRoot);
            if (bg != null)
                HomeUiImageUtil.ApplySolidFill(bg, HomeUiTheme.Background);

            if (titleText == null)
                titleText = FindTitleText(screenRoot);
            if (titleText != null)
                GeidaiUiTextChrome.ApplyScreenTitle(titleText);

            var primarySet = BuildPrimarySet(primaryButtons);
            if (pillButtons != null)
            {
                for (int i = 0; i < pillButtons.Length; i++)
                    GeidaiUiButtonChrome.ApplyPillButton(pillButtons[i], primarySet.Contains(pillButtons[i]));
            }

            if (styleAllButtons && screenRoot != null)
                ApplyAllPillButtons(screenRoot, primarySet, pillButtons);

            if (bodyTexts != null)
            {
                for (int i = 0; i < bodyTexts.Length; i++)
                    GeidaiUiTextChrome.ApplyBodyOnBackground(bodyTexts[i]);
            }

            if (styleAllButtons && screenRoot != null)
                ApplyTypographyToLooseTexts(screenRoot, titleText, bodyTexts);
        }

        public static void ApplyCameraBackground()
        {
            var cam = Camera.main;
            if (cam != null)
                cam.backgroundColor = HomeUiTheme.Background;
        }

        public static void StyleScreenTitle(Text text) => GeidaiUiTextChrome.ApplyScreenTitle(text);

        public static void StyleBodyText(Text text) => GeidaiUiTextChrome.ApplyBodyOnBackground(text);

        public static void StyleInputField(InputField field)
        {
            if (field == null) return;
            var image = field.GetComponent<Image>();
            if (image != null)
                HomeUiImageUtil.ApplyInputFill(image);
            if (field.textComponent != null)
                GeidaiUiTextChrome.ApplyInputValue(field.textComponent);

            if (field.placeholder is Text placeholder)
                GeidaiUiTextChrome.ApplyPlaceholder(placeholder);
        }

        public static void StylePillButton(Button button, bool primary = false) =>
            GeidaiUiButtonChrome.ApplyPillButton(button, primary);

        public static Text FindTitleText(Transform root)
        {
            if (root == null) return null;
            var texts = root.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i] != null && texts[i].gameObject.name == "Title")
                    return texts[i];
            }

            return null;
        }

        public static Image FindBackgroundImage(Transform root)
        {
            if (root == null) return null;
            var images = root.GetComponentsInChildren<Image>(true);
            Image fallback = null;
            for (int i = 0; i < images.Length; i++)
            {
                var img = images[i];
                if (img == null || img.gameObject.name != "Background") continue;
                fallback = img;
                var rt = img.rectTransform;
                if (rt != null && rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one)
                    return img;
            }

            return fallback;
        }

        private static void ApplyAllPillButtons(Transform root, System.Collections.Generic.HashSet<Button> primarySet,
            Button[] alreadyStyled)
        {
            var buttons = root.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                var btn = buttons[i];
                if (btn == null || IsAlreadyStyled(btn, alreadyStyled)) continue;
                if (IsUnderMarchStageHub(btn.transform)) continue;
                if (!btn.GetComponent<Image>()) continue;
                GeidaiUiButtonChrome.ApplyPillButton(btn, primarySet.Contains(btn));
            }
        }

        private static void ApplyTypographyToLooseTexts(Transform root, Text titleText, Text[] bodyTexts)
        {
            var texts = root.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                var t = texts[i];
                if (t == null || t == titleText || IsInList(t, bodyTexts)) continue;
                if (t.transform.GetComponentInParent<Button>(true) != null) continue;
                if (t.transform.GetComponentInParent<InputField>(true) != null) continue;
                if (t.transform.GetComponentInParent<Dropdown>(true) != null) continue;
                if (t.color.a < 0.05f) continue;

                // 未スタイルのラベルはパネル上本文として揃える（効果パネル等）。
                if (t.fontSize >= HomeUiTheme.PanelTitle)
                    GeidaiUiTextChrome.ApplyBodyOnPanel(t);
                else if (t.fontSize >= HomeUiTheme.Body - 4)
                    GeidaiUiTextChrome.ApplyBodyOnPanel(t);
                else
                    GeidaiUiTextChrome.ApplyFieldLabel(t);
            }
        }

        private static bool IsAlreadyStyled(Button btn, Button[] alreadyStyled)
        {
            if (alreadyStyled == null) return false;
            for (int i = 0; i < alreadyStyled.Length; i++)
                if (alreadyStyled[i] == btn) return true;
            return false;
        }

        private static bool IsInList(Text text, Text[] list)
        {
            if (list == null) return false;
            for (int i = 0; i < list.Length; i++)
                if (list[i] == text) return true;
            return false;
        }

        private static bool IsUnderMarchStageHub(Transform t)
        {
            while (t != null)
            {
                if (t.name == "MarchExpoStageHub") return true;
                t = t.parent;
            }

            return false;
        }

        private static System.Collections.Generic.HashSet<Button> BuildPrimarySet(Button[] primaryButtons)
        {
            var set = new System.Collections.Generic.HashSet<Button>();
            if (primaryButtons == null) return set;
            for (int i = 0; i < primaryButtons.Length; i++)
                if (primaryButtons[i] != null) set.Add(primaryButtons[i]);
            return set;
        }
    }
}