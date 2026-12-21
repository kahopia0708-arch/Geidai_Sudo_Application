using UnityEngine;
using UnityEngine.UI;
using Geidai.Common.Models;
using Geidai.Common.UI;
using Geidai.Common.Utils;
using Geidai.Common.Config;
using Geidai.Common.Config.MarchExpo;
using Geidai.Services;
using Geidai.Services.Navigation;
using Geidai.Foundation.MarchExpo;

namespace Geidai.Foundation
{
    /// <summary>
    /// おとあそび（ゲーム選択）画面。Geidai 配下の新シーン用（FR-HOME-07）。
    /// </summary>
    public class GameSelectScreenController : ScreenRootBase
    {
        [SerializeField] private Button game1Button;
        [SerializeField] private Button game2Button;
        [SerializeField] private Button game3Button;
        [SerializeField] private Button backButton;
        [SerializeField] private ErrorPresenter errorPresenter;
        [SerializeField] private MarchExpoStageHubView marchStageHub;

        private bool _freePickMode;

        private void Awake()
        {
            if (game1Button != null) game1Button.onClick.AddListener(GoGame1);
            if (game2Button != null) game2Button.onClick.AddListener(GoGame2);
            if (game3Button != null) game3Button.onClick.AddListener(GoGame3);
            if (backButton != null) backButton.onClick.AddListener(GoHome);
        }

        private void OnDestroy()
        {
            if (game1Button != null) game1Button.onClick.RemoveListener(GoGame1);
            if (game2Button != null) game2Button.onClick.RemoveListener(GoGame2);
            if (game3Button != null) game3Button.onClick.RemoveListener(GoGame3);
            if (backButton != null) backButton.onClick.RemoveListener(GoHome);
        }

        protected override void OnShow()
        {
            GeidaiNavScreenTheme.Apply(
                UiContentRoot,
                pillButtons: new[] { game1Button, game2Button, game3Button, backButton });
            if (backButton != null)
                GeidaiUiButtonChrome.ApplyPillButton(backButton, primary: false, compact: true);
            EnsureMarchHub();
            EnsureBackButtonVisible();
        }

        private void EnsureBackButtonVisible()
        {
            if (backButton == null) return;
            var exhibition = ExhibitionSettingsProvider.Current;
            var hideBack = exhibition != null
                           && exhibition.IsExhibitionMode
                           && exhibition.ShouldHideGameSelectBackButton;
            backButton.gameObject.SetActive(!hideBack);
            if (!hideBack)
                backButton.transform.SetAsLastSibling();
        }

        private void EnsureMarchHub()
        {
            if (!MarchExpoFlow.IsEnabled)
            {
                SetFreePickMode(true);
                if (marchStageHub != null) marchStageHub.SetVisible(false);
                return;
            }

            if (marchStageHub != null && !MarchExpoStageHubUiFactory.HubButtonsHaveVisibleLabels(marchStageHub))
            {
                Destroy(marchStageHub.gameObject);
                marchStageHub = null;
            }

            if (marchStageHub == null)
            {
                var uiParent = ResolveMarchHubParent();
                if (uiParent == null)
                {
                    SetFreePickMode(true);
                    return;
                }

                marchStageHub = MarchExpoStageHubUiFactory.CreateUnder(uiParent, () => SetFreePickMode(true));
            }

            if (marchStageHub == null)
            {
                SetFreePickMode(true);
                return;
            }

            marchStageHub.Configure(() => SetFreePickMode(true));
            MarchExpoStageHubUiFactory.RefreshTheme(marchStageHub);
            SetFreePickMode(false);
        }

        private RectTransform ResolveMarchHubParent()
        {
            if (safeAreaFitter != null)
            {
                var rt = safeAreaFitter.transform as RectTransform;
                if (rt != null) return rt;
            }

            var canvas = GetComponentInParent<Canvas>();
            return canvas != null ? canvas.transform as RectTransform : null;
        }

        private void SetFreePickMode(bool freePick)
        {
            _freePickMode = freePick;
            if (marchStageHub != null)
                marchStageHub.SetVisible(!freePick);
            ApplyGamePickVisibility();
        }

        private void ApplyGamePickVisibility()
        {
            var showGames = !MarchExpoFlow.IsEnabled || _freePickMode;
            if (game1Button != null) game1Button.gameObject.SetActive(showGames);
            if (game2Button != null) game2Button.gameObject.SetActive(showGames);
            if (game3Button != null) game3Button.gameObject.SetActive(showGames);
        }

        public override void OnBackPressed()
        {
            GoHome();
        }

        private void GoGame1()
        {
            Navigate(SceneId.Game1);
        }

        private void GoGame2()
        {
            Navigate(SceneId.Game2);
        }

        private void GoGame3()
        {
            Navigate(SceneId.Game3);
        }

        private void GoHome()
        {
            Navigate(SceneId.Home);
        }

        private void Navigate(SceneId sceneId)
        {
            var nav = ServiceRegistry.Resolve<INavigationService>();
            if (nav == null)
            {
                SafeLogger.Warn("[GameSelect] navigation service not registered.");
                return;
            }

            var result = nav.GoTo(sceneId);
            if (!result.IsSuccess && errorPresenter != null)
                errorPresenter.ShowFromResult(result);
        }
    }
}
