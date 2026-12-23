using System;
using System.Collections;
using Geidai.Services;
using Geidai.Services.Navigation;
using UnityEngine;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>全画面フェードの簡易シーン遷移。</summary>
    public sealed class GeidaiSceneTransitionService : MonoBehaviour, ISceneTransitionService
    {
        private const float FadeOutSeconds = 0.2f;
        private const float FadeInSeconds = 0.22f;
        private const float HoldBlackSeconds = 0.04f;

        private Image _overlay;
        private GraphicRaycaster _raycaster;
        private bool _busy;

        public bool IsReady => _overlay != null && !_busy;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            BuildOverlay();
        }

        public void RunWithTransition(Action transitionAction)
        {
            if (transitionAction == null) return;
            if (!IsReady)
            {
                transitionAction();
                return;
            }

            StartCoroutine(RunRoutine(transitionAction));
        }

        private IEnumerator RunRoutine(Action transitionAction)
        {
            _busy = true;
            SetInputBlocking(true);
            GeidaiUiSfx.PlayNavigate();
            yield return FadeTo(1f, FadeOutSeconds);
            yield return new WaitForSecondsRealtime(HoldBlackSeconds);
            transitionAction();
            yield return null;
            yield return FadeTo(0f, FadeInSeconds);
            SetInputBlocking(false);
            _busy = false;
        }

        private IEnumerator FadeTo(float alpha, float duration)
        {
            if (_overlay == null) yield break;
            float start = _overlay.color.a;
            float t = 0f;
            duration = Mathf.Max(0.01f, duration);
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float a = Mathf.Lerp(start, alpha, t / duration);
                SetOverlayAlpha(a);
                yield return null;
            }

            SetOverlayAlpha(alpha);
        }

        private void BuildOverlay()
        {
            var canvasGo = new GameObject("TransitionCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            canvasGo.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

            var imageGo = new GameObject("Fade", typeof(RectTransform), typeof(Image));
            imageGo.transform.SetParent(canvasGo.transform, false);
            var rt = imageGo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            _overlay = imageGo.GetComponent<Image>();
            _overlay.raycastTarget = false;
            _overlay.color = new Color(HomeUiTheme.Background.r, HomeUiTheme.Background.g, HomeUiTheme.Background.b, 0f);
            _raycaster = canvasGo.GetComponent<GraphicRaycaster>();
            _raycaster.enabled = false;
        }

        private void SetOverlayAlpha(float alpha)
        {
            if (_overlay == null) return;
            var c = _overlay.color;
            c.a = Mathf.Clamp01(alpha);
            _overlay.color = c;
        }

        /// <summary>フェード中のみ入力を止める（透明でも raycast が効く Unity UI の仕様対策）。</summary>
        private void SetInputBlocking(bool block)
        {
            if (_raycaster != null)
                _raycaster.enabled = block;
            if (_overlay != null)
                _overlay.raycastTarget = block;
        }
    }
}