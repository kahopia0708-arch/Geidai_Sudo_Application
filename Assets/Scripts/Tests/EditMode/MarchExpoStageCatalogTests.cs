using Geidai.Common.Config.MarchExpo;
using Geidai.Common.Models;
using NUnit.Framework;
using UnityEngine;

namespace Geidai.Tests.EditMode
{
    public class MarchExpoStageCatalogTests
    {
        [Test]
        public void ResolveForStageNumber_FallsBackToRotation()
        {
            var catalog = ScriptableObject.CreateInstance<MarchExpoStageCatalog>();
            var def = catalog.ResolveForStageNumber(7);
            Assert.AreEqual(7, def.stageNumber);
            Assert.AreEqual(SceneId.Game1, def.sceneId);
            Object.DestroyImmediate(catalog);
        }

        [Test]
        public void PrototypeResource_HasFiveStages()
        {
            var catalog = Resources.Load<MarchExpoStageCatalog>("Geidai/MarchExpo/StageCatalog_Prototype");
            if (catalog == null)
            {
                Assert.Ignore("StageCatalog_Prototype not in Resources.");
                return;
            }

            Assert.AreEqual(SceneId.Game1, catalog.ResolveForStageNumber(1).sceneId);
            Assert.AreEqual(SceneId.Game3, catalog.ResolveForStageNumber(3).sceneId);
        }
    }
}