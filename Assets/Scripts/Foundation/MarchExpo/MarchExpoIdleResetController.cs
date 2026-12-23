using Geidai.Common.Config.MarchExpo;
using UnityEngine;

namespace Geidai.Foundation.MarchExpo
{
    /// <summary>展示中、一定時間操作がないとステージ1へ戻す。</summary>
    public sealed class MarchExpoIdleResetController : MonoBehaviour
    {
        private float _checkInterval = 2f;
        private float _nextCheck;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (!MarchExpoFlow.IsEnabled) return;
            if (FindAnyObjectByType<MarchExpoIdleResetController>() != null) return;

            var go = new GameObject(nameof(MarchExpoIdleResetController));
            DontDestroyOnLoad(go);
            go.AddComponent<MarchExpoIdleResetController>();
        }

        private void Update()
        {
            if (!MarchExpoFlow.IsEnabled) return;

            if (MarchExpoInputActivity.HadUserInputThisFrame())
                MarchExpoProgressStore.RecordUserInput();

            if (Time.unscaledTime < _nextCheck) return;
            _nextCheck = Time.unscaledTime + _checkInterval;

            var settings = Geidai.Common.Config.ExhibitionSettingsProvider.Current;
            var threshold = settings != null ? settings.MarchIdleResetSeconds : 300f;

            if (MarchExpoProgressStore.TryGetIdleElapsedSeconds(out var elapsed) && elapsed >= threshold)
            {
                MarchExpoProgressStore.ResetToStageOne();
                MarchExpoRunContext.Clear();
                MarchExpoProgressStore.RecordUserInput();
                Debug.Log("[MarchExpo] Idle reset → stage 1");
            }
        }
    }
}