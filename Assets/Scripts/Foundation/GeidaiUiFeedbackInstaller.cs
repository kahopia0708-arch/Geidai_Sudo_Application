using Geidai.Services;
using Geidai.Services.Navigation;
using UnityEngine;

namespace Geidai.Foundation
{
    /// <summary>起動時に UI フィードバック（タップ音・遷移フェード）を常駐登録する。</summary>
    public static class GeidaiUiFeedbackInstaller
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            if (ServiceRegistry.IsRegistered<ISceneTransitionService>())
                return;

            var root = new GameObject("GeidaiUiFeedback");
            Object.DontDestroyOnLoad(root);

            var audio = root.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 0f;
            audio.priority = 0;
            audio.bypassEffects = true;
            audio.bypassListenerEffects = true;
            GeidaiUiSfx.Install(audio);

            var transition = root.AddComponent<GeidaiSceneTransitionService>();
            ServiceRegistry.Register<ISceneTransitionService>(transition);
        }
    }
}