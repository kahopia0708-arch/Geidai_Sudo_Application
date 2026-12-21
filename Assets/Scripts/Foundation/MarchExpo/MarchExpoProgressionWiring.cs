using Geidai.Common.Config.MarchExpo;
using Geidai.Services;
using Geidai.Services.Progression;
using UnityEngine;

namespace Geidai.Foundation.MarchExpo
{
    /// <summary>三月展示のゲーム終了イベントを Progression 解放へ配線する。</summary>
    public static class MarchExpoProgressionWiring
    {
        private static bool _wired;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureWired()
        {
            if (_wired) return;
            _wired = true;
            MarchExpoGameSession.LeftGame += OnLeftGame;
        }

        private static void OnLeftGame()
        {
            MarchExpoUnlockBridge.OnGameSessionEnded(ServiceRegistry.Resolve<IProgressionService>());
        }
    }
}