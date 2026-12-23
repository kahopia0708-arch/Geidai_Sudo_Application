using Geidai.Common.Config;
using Geidai.Common.Models;
using Geidai.Common.Results;
using Geidai.Foundation;
using NUnit.Framework;
using UnityEngine;

namespace Geidai.Tests.EditMode
{
    /// <summary>
    /// GeidaiHome 起動ゲートの分岐テスト（FR-HOME-06）。
    /// </summary>
    public class HomeStartupGateTests
    {
        [SetUp]
        public void SetUp() => ExhibitionSettingsProvider.ResetForTests();

        [TearDown]
        public void TearDown() => ExhibitionSettingsProvider.ResetForTests();

        [Test]
        public void ShouldStayOnHome_WhenProfileExists()
        {
            var load = Result<UserProfile>.Ok(new UserProfile(2010, "かほ"));
            Assert.IsTrue(HomeStartupGate.ShouldStayOnHome(load));
            Assert.AreEqual(SceneId.Home, HomeStartupGate.Evaluate(load).Target);
        }

        [Test]
        public void ShouldRedirectRegister_WhenProfileNotFound_AndNotGuestExhibition()
        {
            var settings = ScriptableObject.CreateInstance<GeidaiExhibitionSettings>();
            ExhibitionSettingsProvider.SetForTests(settings);

            var load = Result<UserProfile>.Fail(ResultCode.NotFound, "not found");
            Assert.IsFalse(HomeStartupGate.ShouldStayOnHome(load));
            Assert.AreEqual(SceneId.Register, HomeStartupGate.Evaluate(load).Target);

            Object.DestroyImmediate(settings);
        }

        [Test]
        public void ShouldStayOnHome_WhenGuestExhibition_AndProfileNotFound()
        {
            var settings = ScriptableObject.CreateInstance<GeidaiExhibitionSettings>();
            SetGuestExhibition(settings);
            ExhibitionSettingsProvider.SetForTests(settings);

            var load = Result<UserProfile>.Fail(ResultCode.NotFound, "not found");
            Assert.IsTrue(HomeStartupGate.ShouldStayOnHome(load));
            Assert.IsFalse(HomeStartupGate.Evaluate(load).ShowFallbackWarning);

            Object.DestroyImmediate(settings);
        }

        [Test]
        public void ShouldRedirectRegisterWithWarning_WhenProfileCorrupted_AndNotGuestExhibition()
        {
            var settings = ScriptableObject.CreateInstance<GeidaiExhibitionSettings>();
            ExhibitionSettingsProvider.SetForTests(settings);

            var load = Result<UserProfile>.Fail(ResultCode.Corrupted, "corrupted");
            var decision = HomeStartupGate.Evaluate(load);
            Assert.AreEqual(SceneId.Register, decision.Target);
            Assert.IsTrue(decision.ShowFallbackWarning);

            Object.DestroyImmediate(settings);
        }

        [Test]
        public void ShouldStayOnHomeWithWarning_WhenGuestExhibition_AndProfileCorrupted()
        {
            var settings = ScriptableObject.CreateInstance<GeidaiExhibitionSettings>();
            SetGuestExhibition(settings);
            ExhibitionSettingsProvider.SetForTests(settings);

            var load = Result<UserProfile>.Fail(ResultCode.Corrupted, "corrupted");
            var decision = HomeStartupGate.Evaluate(load);
            Assert.AreEqual(SceneId.Home, decision.Target);
            Assert.IsTrue(decision.ShowFallbackWarning);

            Object.DestroyImmediate(settings);
        }

        private static void SetGuestExhibition(GeidaiExhibitionSettings settings)
        {
            var type = typeof(GeidaiExhibitionSettings);
            type.GetField("isExhibitionMode",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(settings, true);
            type.GetField("allowHomeWithoutProfile",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(settings, true);
        }
    }
}
