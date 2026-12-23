using Geidai.Common.Library;
using UnityEngine;

namespace Geidai.Common.Config.MarchExpo
{
    /// <summary>三月展示用の解除ルール表（Resources）。</summary>
    public static class MarchExpoUnlockRulesLoader
    {
        private const string DefaultPath = "Geidai/MarchExpo/UnlockRules_March2027";

        public static UnlockRulesCatalog Current
        {
            get
            {
                var settings = ExhibitionSettingsProvider.Current;
                var path = settings != null && !string.IsNullOrEmpty(settings.MarchUnlockRulesResourcesPath)
                    ? settings.MarchUnlockRulesResourcesPath
                    : DefaultPath;
                return Resources.Load<UnlockRulesCatalog>(path);
            }
        }
    }
}