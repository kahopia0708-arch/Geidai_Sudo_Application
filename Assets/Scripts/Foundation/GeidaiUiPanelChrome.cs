using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>白パネル・カードのドロップシャドウと角丸。</summary>
    public static class GeidaiUiPanelChrome
    {
        public static void ApplyCard(Image image, bool strongShadow = false)
        {
            if (image == null) return;
            HomeUiImageUtil.ApplyPillFill(image, HomeUiTheme.PanelFill);
            image.color = Color.white;

            var shadow = image.GetComponent<Shadow>();
            if (shadow == null) shadow = image.gameObject.AddComponent<Shadow>();
            shadow.effectColor = strongShadow
                ? new Color(0.1f, 0.14f, 0.22f, 0.35f)
                : HomeUiTheme.ButtonDropShadow;
            shadow.effectDistance = strongShadow
                ? new Vector2(0f, -8f)
                : HomeUiTheme.ButtonDropShadowDistance;
            shadow.useGraphicAlpha = true;
        }
    }
}