using System.Collections.Generic;
using Geidai.Common.Models;
using UnityEngine;

namespace Geidai.Common.Config.MarchExpo
{
    [CreateAssetMenu(fileName = "MarchExpoStageCatalog", menuName = "Geidai/March Expo Stage Catalog", order = 21)]
    public class MarchExpoStageCatalog : ScriptableObject
    {
        [SerializeField] private List<MarchExpoStageDefinition> stages = new List<MarchExpoStageDefinition>();

        public IReadOnlyList<MarchExpoStageDefinition> Stages => stages;

        public MarchExpoStageDefinition ResolveForStageNumber(int stageNumber)
        {
            if (stages != null)
            {
                for (int i = 0; i < stages.Count; i++)
                {
                    if (stages[i].stageNumber == stageNumber)
                        return stages[i];
                }
            }

            return BuildRotatingFallback(stageNumber);
        }

        private static MarchExpoStageDefinition BuildRotatingFallback(int stageNumber)
        {
            var index = Mathf.Max(0, stageNumber - 1);
            var scene = (index % 3) switch
            {
                0 => SceneId.Game1,
                1 => SceneId.Game2,
                _ => SceneId.Game3
            };
            var label = scene switch
            {
                SceneId.Game1 => "おとあわせ",
                SceneId.Game2 => "しんけいすいじゃく",
                _ => "おとならべ"
            };
            return new MarchExpoStageDefinition(stageNumber, scene, label);
        }
    }
}