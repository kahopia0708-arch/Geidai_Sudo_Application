using System;
using Geidai.Common.Config.MarchExpo;
using Geidai.Common.Models;
using Geidai.Services;
using Geidai.Services.Navigation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation.MarchExpo
{
    /// <summary>ゲーム選択画面に重ねる「ステージであそぶ」叩き台 UI。</summary>
    public class MarchExpoStageHubView : MonoBehaviour
    {
        private const int TierBeginner = 1;
        private const int TierIntermediate = 25;
        private const int TierAdvanced = 65;

        [SerializeField] private GameObject root;
        [SerializeField] private Text statusText;
        [SerializeField] private Text pointsText;
        [SerializeField] private Button playCurrentStageButton;
        [SerializeField] private Button tierBeginnerButton;
        [SerializeField] private Button tierIntermediateButton;
        [SerializeField] private Button tierAdvancedButton;
        [SerializeField] private Button freePickButton;

        private Action _onFreePick;
        private bool _wired;

        internal void InjectForRuntime(GameObject rootGo, Text status, Text points, Button play,
            Button tierBeginner, Button tierIntermediate, Button tierAdvanced, Button freePick)
        {
            root = rootGo;
            statusText = status;
            pointsText = points;
            playCurrentStageButton = play;
            tierBeginnerButton = tierBeginner;
            tierIntermediateButton = tierIntermediate;
            tierAdvancedButton = tierAdvanced;
            freePickButton = freePick;
            _wired = false;
        }

        public void Configure(Action onFreePick)
        {
            _onFreePick = onFreePick;
            EnsureWired();
            Refresh();
        }

        public void SetVisible(bool visible)
        {
            if (root != null) root.SetActive(visible);
            if (visible) Refresh();
        }

        private void EnsureWired()
        {
            if (_wired) return;
            _wired = true;
            if (playCurrentStageButton != null)
                playCurrentStageButton.onClick.AddListener(PlayCurrentStage);
            if (tierBeginnerButton != null)
                tierBeginnerButton.onClick.AddListener(() => SetTier(TierBeginner));
            if (tierIntermediateButton != null)
                tierIntermediateButton.onClick.AddListener(() => SetTier(TierIntermediate));
            if (tierAdvancedButton != null)
                tierAdvancedButton.onClick.AddListener(() => SetTier(TierAdvanced));
            if (freePickButton != null)
                freePickButton.onClick.AddListener(() => _onFreePick?.Invoke());
        }

        private void Refresh()
        {
            var stage = MarchExpoProgressStore.CurrentStage;
            var catalog = MarchExpoStageCatalogLoader.Current;
            var def = catalog != null
                ? catalog.ResolveForStageNumber(stage)
                : default;
            var label = string.IsNullOrEmpty(def.shortLabel) ? def.sceneId.ToString() : def.shortLabel;

            if (statusText != null)
                statusText.text = $"いまの ステージ: {stage}\nつぎは 「{label}」 だよ！";

            if (pointsText != null)
                pointsText.text = $"ポイント: {MarchExpoProgressStore.Points}";
        }

        private void SetTier(int startStage)
        {
            MarchExpoProgressStore.SetStartStage(startStage);
            Refresh();
        }

        private void PlayCurrentStage()
        {
            var stage = MarchExpoProgressStore.CurrentStage;
            var catalog = MarchExpoStageCatalogLoader.Current;
            var def = catalog != null
                ? catalog.ResolveForStageNumber(stage)
                : new MarchExpoStageDefinition(stage, SceneId.Game1, "おとあわせ");

            MarchExpoRunContext.BeginStageRun(stage, def.sceneId);
            Geidai.Foundation.GameSelectReturnContext.PrepareReturnToStageHub();
            var nav = ServiceRegistry.Resolve<INavigationService>();
            nav?.SyncCurrentScene(SceneId.GameSelect);
            nav?.GoTo(def.sceneId);
        }
    }
}