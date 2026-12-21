using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation.MarchExpo
{
    /// <summary>ホームに三月展示用ステータス帯を生成する。</summary>
    public static class MarchExpoHomeBannerUiFactory
    {
        public static MarchExpoHomeBannerView CreateUnder(RectTransform parent)
        {
            if (parent == null) return null;

            var root = new GameObject("MarchExpoHomeBanner", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(parent, false);
            root.transform.SetAsFirstSibling();
            var rootRt = root.GetComponent<RectTransform>();
            rootRt.anchorMin = new Vector2(0.04f, 0.84f);
            rootRt.anchorMax = new Vector2(0.96f, 0.96f);
            rootRt.offsetMin = rootRt.offsetMax = Vector2.zero;
            MarchExpoUiStyles.ApplyPanelBackground(root.GetComponent<Image>());

            var status = MarchExpoUiStyles.CreateText(root.transform, "Status", HomeUiTheme.FieldLabel,
                TextAnchor.MiddleLeft, new Vector2(0.03f, 0.38f), new Vector2(0.62f, 0.95f));
            var points = MarchExpoUiStyles.CreateText(root.transform, "Points", HomeUiTheme.FieldLabel,
                TextAnchor.MiddleRight, new Vector2(0.62f, 0.38f), new Vector2(0.97f, 0.95f));

            var play = MarchExpoUiStyles.CreateButton(root.transform, "PlayGames", "おとあそび",
                HomeUiTheme.ActionButtonLabel, new Vector2(0.03f, 0.05f), new Vector2(0.97f, 0.36f), true);

            var view = root.AddComponent<MarchExpoHomeBannerView>();
            view.InjectForRuntime(root, status, points, play);
            return view;
        }
    }
}