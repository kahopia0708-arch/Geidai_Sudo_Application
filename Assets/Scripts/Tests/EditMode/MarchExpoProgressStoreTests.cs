using Geidai.Common.Config.MarchExpo;
using NUnit.Framework;

namespace Geidai.Tests.EditMode
{
    public class MarchExpoProgressStoreTests
    {
        [SetUp]
        public void SetUp() => MarchExpoProgressStore.ResetForTests();

        [TearDown]
        public void TearDown() => MarchExpoProgressStore.ResetForTests();

        [Test]
        public void SetStartStage_And_Advance_UpdatesCurrentStage()
        {
            MarchExpoProgressStore.SetStartStage(25);
            Assert.AreEqual(25, MarchExpoProgressStore.CurrentStage);
            MarchExpoProgressStore.AdvanceAfterStageRun();
            Assert.AreEqual(26, MarchExpoProgressStore.CurrentStage);
        }

        [Test]
        public void ResetToStageOne_SetsStageOne()
        {
            MarchExpoProgressStore.SetStartStage(65);
            MarchExpoProgressStore.ResetToStageOne();
            Assert.AreEqual(1, MarchExpoProgressStore.CurrentStage);
        }

        [Test]
        public void AddPoints_Increments()
        {
            MarchExpoProgressStore.AddPoints(2);
            MarchExpoProgressStore.AddPoints(3);
            Assert.AreEqual(5, MarchExpoProgressStore.Points);
        }
    }
}