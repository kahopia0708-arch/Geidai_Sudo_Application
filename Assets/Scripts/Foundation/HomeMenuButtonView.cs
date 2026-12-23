using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>
    /// ホームメニュー1行（白角丸・左アイコン・右ラベル）の見た目バインディング。
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class HomeMenuButtonView : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private Text labelText;
        [SerializeField] private GameObject iconRoot;

        public Button Button => _button != null ? _button : (_button = GetComponent<Button>());

        private Button _button;
        private Image _background;

        private void Awake()
        {
            _background = GetComponent<Image>();
            RefreshTypography();
        }

        public void ApplyChrome(Sprite pillSprite)
        {
            ApplyCardFill(Color.white, pillSprite);
        }

        public void ApplyModuleCard(ModuleId moduleId, Sprite pillSprite)
        {
            ApplyCardFill(HomeMenuCardPalette.FillFor(moduleId), pillSprite);
            ApplyPortraitCardLayout();
        }

        public void Apply(string label, Sprite icon)
        {
            RefreshTypography();
            if (labelText != null)
                labelText.text = label ?? string.Empty;

            bool hasIcon = icon != null;
            if (iconRoot != null) iconRoot.SetActive(hasIcon);
            if (iconImage != null)
            {
                iconImage.sprite = icon;
                iconImage.enabled = hasIcon;
            }
        }

        private void ApplyCardFill(Color fill, Sprite pillSprite)
        {
            HomeUiImageUtil.ApplyBackground(_background ?? GetComponent<Image>(), pillSprite, fill);
            GeidaiUiButtonChrome.ApplyMenuRowButton(Button);
        }

        /// <summary>縦画面 2×2 カード用（アイコン中央上・ラベル下）。</summary>
        public void ApplyPortraitCardLayout()
        {
            if (iconRoot != null)
            {
                var iconRt = iconRoot.GetComponent<RectTransform>();
                if (iconRt != null)
                {
                    iconRt.anchorMin = new Vector2(0.5f, 0.58f);
                    iconRt.anchorMax = new Vector2(0.5f, 0.58f);
                    iconRt.pivot = new Vector2(0.5f, 0.5f);
                    iconRt.sizeDelta = new Vector2(92f, 92f);
                    iconRt.anchoredPosition = Vector2.zero;
                }
            }

            if (labelText == null) return;

            var labelRt = labelText.rectTransform;
            labelRt.anchorMin = new Vector2(0.06f, 0.1f);
            labelRt.anchorMax = new Vector2(0.94f, 0.45f);
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
            labelText.alignment = TextAnchor.MiddleCenter;
            labelText.horizontalOverflow = HorizontalWrapMode.Wrap;
            labelText.verticalOverflow = VerticalWrapMode.Truncate;
            labelText.resizeTextForBestFit = true;
            labelText.resizeTextMinSize = 28;
            labelText.resizeTextMaxSize = HomeUiTheme.MenuButtonLabel;
            RefreshTypography();
        }

        private void RefreshTypography()
        {
            if (labelText != null)
                GeidaiUiTextChrome.ApplyMenuButtonLabel(labelText);
        }
    }
}
