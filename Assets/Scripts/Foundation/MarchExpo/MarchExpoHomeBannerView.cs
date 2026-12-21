using Geidai.Common.Config.MarchExpo;
using Geidai.Common.Models;
using Geidai.Services;
using Geidai.Services.Navigation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation.MarchExpo
{
    /// <summary>三月展示用の簡易ホーム：ステージ／ポイント表示とおとあそびへのショートカット。</summary>
    public sealed class MarchExpoHomeBannerView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text statusText;
        [SerializeField] private Text pointsText;
        [SerializeField] private Button playGamesButton;

        private bool _wired;

        internal void InjectForRuntime(GameObject rootGo, Text status, Text points, Button playGames)
        {
            root = rootGo;
            statusText = status;
            pointsText = points;
            playGamesButton = playGames;
            _wired = false;
        }

        public void SetVisible(bool visible)
        {
            if (root != null) root.SetActive(visible);
            if (visible) Refresh();
        }

        public void Refresh()
        {
            if (!MarchExpoFlow.IsEnabled)
            {
                SetVisible(false);
                return;
            }

            var stage = MarchExpoProgressStore.CurrentStage;
            var catalog = MarchExpoStageCatalogLoader.Current;
            var def = catalog != null
                ? catalog.ResolveForStageNumber(stage)
                : default;
            var label = string.IsNullOrEmpty(def.shortLabel) ? def.sceneId.ToString() : def.shortLabel;

            if (statusText != null)
                statusText.text = $"ステージ {stage}　つぎは「{label}」";

            if (pointsText != null)
                pointsText.text = $"ポイント {MarchExpoProgressStore.Points}";
        }

        private void EnsureWired()
        {
            if (_wired) return;
            _wired = true;
            if (playGamesButton != null)
                playGamesButton.onClick.AddListener(GoToGameSelect);
        }

        private void OnEnable()
        {
            EnsureWired();
            Refresh();
        }

        private static void GoToGameSelect()
        {
            MarchExpoProgressStore.RecordUserInput();
            var nav = ServiceRegistry.Resolve<INavigationService>();
            nav?.GoTo(SceneId.GameSelect);
        }
    }
}