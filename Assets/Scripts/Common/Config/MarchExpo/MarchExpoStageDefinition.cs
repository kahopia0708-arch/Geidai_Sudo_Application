using System;
using Geidai.Common.Models;

namespace Geidai.Common.Config.MarchExpo
{
    [Serializable]
    public struct MarchExpoStageDefinition
    {
        public int stageNumber;
        public SceneId sceneId;
        public string shortLabel;

        public MarchExpoStageDefinition(int stageNumber, SceneId sceneId, string shortLabel)
        {
            this.stageNumber = stageNumber;
            this.sceneId = sceneId;
            this.shortLabel = shortLabel;
        }
    }
}