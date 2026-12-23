using Geidai.Game3;
using NUnit.Framework;
using UnityEngine;

namespace Geidai.Tests.EditMode
{
    public class GeidaiGame3PlayHudTests
    {
        [Test]
        public void Apply_Portrait_PitchRow_IsOnScreen()
        {
            var hud = new GameObject("Hud").AddComponent<RectTransform>();
            var panelGo = new GameObject("GamePanel");
            var panel = panelGo.AddComponent<RectTransform>();
            panel.SetParent(hud, false);
            panel.anchorMin = Vector2.zero;
            panel.anchorMax = Vector2.one;
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;

            var containerGo = new GameObject("PitchItemContainer");
            var container = containerGo.AddComponent<RectTransform>();
            container.SetParent(panel, false);
            container.anchorMin = new Vector2(0f, 0f);
            container.anchorMax = new Vector2(1f, 0f);
            container.anchoredPosition = new Vector2(0f, -370f);

            GeidaiGame3PlayHud.Apply(hud, panel);

            Assert.GreaterOrEqual(container.anchorMin.y, 0.04f);
            Assert.GreaterOrEqual(container.anchorMax.y, 0.2f);
            Assert.Less(container.anchoredPosition.y, 0.01f);

            Object.DestroyImmediate(hud.gameObject);
        }
    }
}