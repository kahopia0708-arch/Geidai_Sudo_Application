using Geidai.Common.Config.MarchExpo;
using Geidai.Common.Library;
using Geidai.Services;
using Geidai.Services.Audio;
using Geidai.Services.Content;
using Geidai.Services.Progression;

namespace Geidai.Create
{
    /// <summary>Create モジュール初期化（カタログ注入は Library と同様に Content 経由）。</summary>
    public static class CreateBootstrap
    {
        public static void EnsureCatalogs(CuratedSoundCatalog curated, UnlockRulesCatalog rules)
        {
            var content = ServiceRegistry.Resolve<IContentService>();
            if (content == null) return;
            if (curated != null) content.SetCuratedCatalog(curated);
            if (rules != null) content.SetUnlockRules(rules);
            if (!MarchExpoFlow.IsEnabled)
                ServiceRegistry.Resolve<IProgressionService>()?.ApplyInitialUnlocks();
        }

        /// <summary>Rec と同様、シーン単体起動でも再生できるよう共有 Audio を保証する。</summary>
        public static IAudioService EnsureAudioService()
        {
            var audio = ServiceRegistry.Resolve<IAudioService>();
            if (audio == null)
            {
                audio = new AudioService();
                ServiceRegistry.Register<IAudioService>(audio);
            }

            return audio;
        }
    }
}
