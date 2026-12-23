using UnityEngine;

namespace Geidai.Common.UI
{
    /// <summary>
    /// 配色・フォント・アイコン/モチーフの一元管理（ScriptableObject / US-TECH-07）。
    /// Sさん がこのアセットを編集して見た目を調整する（コード改修不要のハンドオフ点）。
    /// </summary>
    [CreateAssetMenu(fileName = "UITheme", menuName = "Geidai/UI Theme", order = 0)]
    public class UITheme : ScriptableObject
    {
        [Header("Colors")]
        public Color primaryColor = new Color(1f, 0.831f, 0.278f, 1f);
        public Color secondaryColor = new Color(0.180f, 0.490f, 0.357f, 1f);
        public Color backgroundColor = new Color(0.549f, 0.780f, 0.941f, 1f);
        public Color textColor = new Color(0.169f, 0.165f, 0.298f, 1f);
        public Color warningColor = new Color(0.90f, 0.49f, 0.13f);

        [Header("Home module cards")]
        public Color homeCardRec = new Color(1f, 0.761f, 0.659f, 1f);
        public Color homeCardCreate = new Color(0.851f, 0.816f, 0.961f, 1f);
        public Color homeCardPlay = new Color(1f, 0.831f, 0.278f, 1f);
        public Color homeCardLibrary = new Color(0.749f, 0.910f, 0.784f, 1f);

        [Header("Fonts")]
        public Font defaultFont;

        [Header("Icons / Motifs (カエル / おたまじゃくし / 蓮)")]
        public Sprite frogIcon;
        public Sprite tadpoleIcon;
        public Sprite lotusIcon;
    }
}
