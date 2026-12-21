using Geidai.Common.Config;
using Geidai.Common.Models;
using Geidai.Foundation;
using NUnit.Framework;
using UnityEngine;

namespace Geidai.Tests.EditMode
{
    public class GeidaiExhibitionSettingsTests
    {
        [Test]
        public void IsSceneBlocked_WhenInactive_ReturnsFalse()
        {
            var settings = ScriptableObject.CreateInstance<GeidaiExhibitionSettings>();
            Assert.IsFalse(settings.IsSceneBlocked(SceneId.Rec));
            Object.DestroyImmediate(settings);
        }

        [Test]
        public void ExhibitionHomeMenu_HasTwoVisibleItems()
        {
            var menu = Resources.Load<HomeMenuConfig>("Geidai/HomeMenuConfig_Exhibition");
            if (menu == null)
            {
                Assert.Ignore("HomeMenuConfig_Exhibition not in Resources.");
                return;
            }

            var visible = menu.VisibleSorted();
            Assert.AreEqual(2, visible.Count);
            Assert.AreEqual(ModuleId.GameSelect, visible[0].moduleId);
            Assert.AreEqual(ModuleId.Library, visible[1].moduleId);
        }

        [Test]
        public void MarchHomeMenu_HasFourVisibleItems()
        {
            var menu = Resources.Load<HomeMenuConfig>("Geidai/HomeMenuConfig_March2027");
            if (menu == null)
            {
                Assert.Ignore("HomeMenuConfig_March2027 not in Resources.");
                return;
            }

            var visible = menu.VisibleSorted();
            Assert.AreEqual(4, visible.Count);
            Assert.AreEqual(ModuleId.Rec, visible[0].moduleId);
            Assert.AreEqual(ModuleId.Create, visible[1].moduleId);
            Assert.AreEqual(ModuleId.GameSelect, visible[2].moduleId);
            Assert.AreEqual(ModuleId.Library, visible[3].moduleId);
        }

        [Test]
        public void DefaultExhibitionSettings_EnablesMarchFlow()
        {
            var settings = Resources.Load<GeidaiExhibitionSettings>("Geidai/ExhibitionSettings");
            if (settings == null)
            {
                Assert.Ignore("ExhibitionSettings not in Resources.");
                return;
            }

            Assert.IsTrue(settings.EnableMarchExpoFlow);
            Assert.IsFalse(settings.IsSceneBlocked(SceneId.Rec));
            Assert.IsFalse(settings.IsSceneBlocked(SceneId.Create));
            Assert.IsTrue(settings.IsSceneBlocked(SceneId.Collection));
        }
    }
}
