using Geidai.Common.Models;
using Geidai.Common.UI;
using Geidai.Foundation;
using Geidai.Services;
using Geidai.Services.Audio;
using Geidai.Services.Navigation;
using Geidai.Common.Config.MarchExpo;
using Geidai.Services.Storage;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace Geidai.Game3
{
    /// <summary>
    /// ③音ならべの統括。
    /// </summary>
    public class Game3Controller : ScreenRootBase
    {
        [Header("設定")]
        [SerializeField] private Game3Config config;

        [Header("Screen UI")]
        [SerializeField] private GameObject difficultySelectPanel;
        [SerializeField] private GameObject gamePanel;

        [SerializeField] private int difficultyIndex = 1;
        private IStorageService _storage;
        private IPitchVariationService _pitch;
        private Game3PitchPlayer _catalogPitchPlayer;
        private INavigationService _nav;

        private AudioBuffer _baseBuffer;
        private AudioClip _baseClip;

        private PitchOrderQuestion _currentQuestion;
        private int _questionIndex = 0;

        private bool _isPlayingHint;

        [Header("Cloud UI")]
        [SerializeField]
        private RectTransform cloudArea;
        [SerializeField]
        private List<RectTransform> cloudSlots = new List<RectTransform>();
        [SerializeField]
        private Vector2 cloudStartPosition = new Vector2(-150f, -150f);
        [SerializeField]
        private Vector2 cloudEndPosition = new Vector2(150f, 150f);

        [Header("Home Slots")]
        [SerializeField]
        private List<RectTransform> homeSlots = new List<RectTransform>();

        [Header("PitchItem UI")]
        [SerializeField]
        private List<PitchItemView> pitchItems = new List<PitchItemView>();
        private Sprite _baseImage;

        [Header("Hint UI")]
        [SerializeField] private WizardHintEdgeVisual wizardHintEdge;

        [Header("Hint Playback")]
        [SerializeField, Min(0.1f)] private float hintMaxNoteSeconds = 1.5f;
        [SerializeField, Min(0f)] private float hintReleaseSeconds = 0.15f;
        [SerializeField, Min(0f)] private float hintGapSeconds = 0.08f;

        [Header("Result UI")]
        [SerializeField] private Text resultText;

        [SerializeField] private float resultDisplaySeconds = 0.8f;

        [SerializeField] private float clearDisplaySeconds = 1.2f;
        private bool _isResolvingAnswer;
        private Vector2Int _lastLayoutSize;

        [SerializeField] private WizardReactionEffect wizardReaction;

        protected override void OnShow()
        {
            EnsureWired();
            EnsureInstrumentShadows();
            GeidaiGamePortraitHud.ApplyScreenChrome(UiContentRoot);
            ApplyDifficultyHud();

            difficultySelectPanel.SetActive(true);
            gamePanel.SetActive(false);
            _lastLayoutSize = new Vector2Int(Screen.width, Screen.height);
        }

        private void ApplyDifficultyHud()
        {
            GeidaiGame3PlayHud.HidePlayBack(UiContentRoot);
            if (difficultySelectPanel == null) return;
            GeidaiGame3DifficultyUi.Apply(difficultySelectPanel.transform);
        }

        private void ApplyPlayHud()
        {
            if (gamePanel == null) return;
            GeidaiGame3PlayHud.Apply(UiContentRoot, gamePanel.transform);
        }

        protected override void Update()
        {
            base.Update();
            var size = new Vector2Int(Screen.width, Screen.height);
            if (size == _lastLayoutSize) return;
            _lastLayoutSize = size;

            if (difficultySelectPanel != null && difficultySelectPanel.activeSelf)
                ApplyDifficultyHud();
            else if (gamePanel != null && gamePanel.activeSelf)
                ApplyPlayHud();
        }

        private void EnsureInstrumentShadows()
        {
            var displaySettings = InstrumentDisplaySettings.LoadRuntime();
            if (pitchItems == null) return;
            for (int i = 0; i < pitchItems.Count; i++)
            {
                var item = pitchItems[i];
                if (item == null) continue;
                InstrumentFloorShadow.Ensure(item.transform as RectTransform, displaySettings);
            }
        }

        private void EnsureWired()
        {
            _storage = ServiceRegistry.Resolve<IStorageService>();
            _nav = ServiceRegistry.Resolve<INavigationService>();
            _pitch = Game3Bootstrap.EnsurePitchVariationService();
            _catalogPitchPlayer ??= new Game3PitchPlayer();
        }
        public void SelectDifficulty(int index)
        {
            difficultyIndex = index;

            difficultySelectPanel.SetActive(false);
            gamePanel.SetActive(true);
            ApplyPlayHud();

            StartGame();
        }
        public void StartGame()
        {
            if (config == null)
            {
                //Debug.LogError("Game3: Game3Configが設定されていません");
                return;
            }

            if (!TryLoadBaseSound())
            {
                //Debug.LogWarning("Game3: 使用できる音素材がありません");
                return;
            }

            bool baseReady = _baseClip != null
                ? _catalogPitchPlayer.SetBase(_baseClip)
                : _pitch != null && _pitch.SetBase(_baseBuffer).IsSuccess;

            if (!baseReady)
            {
                //Debug.LogWarning("Game3: 基準音の設定に失敗しました");
                return;
            }

            //Debug.Log("Game3: 基準音の準備ができました");

            // ゲーム開始時は1問目
            _questionIndex = 0;

            StartQuestion();
        }
        private void StartQuestion()
        {
            int questionCount =
                config.GetQuestionCount(difficultyIndex);

            // 全問終了
            if (_questionIndex >= questionCount)
            {
                Debug.Log("Game3: 全問クリア！");
                return;
            }

            int choiceCount =
                config.GetChoiceCount(difficultyIndex);

            int centsStep =
                config.GetCentsStep(
                    difficultyIndex,
                    _questionIndex
                );

            ConfigureCloudSlots(choiceCount);

            _currentQuestion =
                PitchOrderQuestionBuilder.Build(
                    choiceCount,
                    centsStep,
                    System.Environment.TickCount
                );

      /*  Debug.Log(
                $"Game3 Question: " +
                $"Question={_questionIndex + 1}/{questionCount}, " +
                $"ChoiceCount={choiceCount}, " +
                $"CentsStep={centsStep}, " +
                $"InitialOrder=[{string.Join(", ", _currentQuestion.InitialOrder)}]"
            );*/

            PresentQuestion();
        }
        private void ConfigureCloudSlots(int count)
        {
            count = Mathf.Clamp(count, 2, 4);

            // 使用する雲だけ表示
            for (int i = 0; i < cloudSlots.Count; i++)
            {
                if (cloudSlots[i] != null)
                {
                    cloudSlots[i].gameObject.SetActive(i < count);
                }
            }

            // 左下 → 右上に均等配置
            for (int i = 0; i < count; i++)
            {
                if (cloudSlots[i] == null)
                    continue;

                float t = (float)i / (count - 1);

                cloudSlots[i].anchoredPosition =
                    Vector2.Lerp(
                        cloudStartPosition,
                        cloudEndPosition,
                        t
                    );
            }
        }
        private bool TryGetCurrentCloudOrder(out List<int> order)
        {
            order = new List<int>();

            for (int i = 0; i < cloudSlots.Count; i++)
            {
                RectTransform slotRect = cloudSlots[i];

                if (slotRect == null ||
                    !slotRect.gameObject.activeInHierarchy)
                {
                    continue;
                }

                CloudSlotView slot =
                    slotRect.GetComponent<CloudSlotView>();

                if (slot == null)
                {
                    Debug.LogWarning(
                        $"Game3: {slotRect.name} に CloudSlotView がありません"
                    );

                    return false;
                }

                // まだ何も置かれていない雲がある
                if (slot.Occupant == null)
                {
                    return false;
                }

                order.Add(slot.Occupant.Cents);
            }

            return order.Count >= 2;
        }
        public void CheckCurrentOrder()
        {
            if (_currentQuestion == null)
                return;

            // 全ての雲が埋まるまでは判定しない
            if (!TryGetCurrentCloudOrder(
                out List<int> currentOrder))
            {
                return;
            }

            bool correct =
                PitchOrderJudge.IsAscending(currentOrder);

            if (correct)
            {
               
                StartCoroutine(  HandleCorrectAnswer()   );
            }
            else
            {
               
                StartCoroutine( HandleWrongAnswer()  );
            }
        }
        private void ReturnAllPitchItemsHome()
        {
            foreach (PitchItemView item in pitchItems)
            {
                if (item == null ||
                    !item.gameObject.activeInHierarchy)
                {
                    continue;
                }

                PitchItemDragHandler dragHandler =
                    item.GetComponent<PitchItemDragHandler>();

                if (dragHandler != null)
                {
                    dragHandler.FallAndSendHome();
                }
            }
        }
        private bool TryLoadBaseSound()
        {
            _baseImage = null;
            _baseClip = null;
            _baseBuffer = null;
            // 1. 音図鑑から、ピッチ変更可能な音を探す
            if (config != null && config.CuratedCatalog != null)
            {
                var items = config.CuratedCatalog.ValidItems();

                var candidates = new List<Geidai.Common.Library.CuratedSoundDefinition>();

                foreach (var item in items)
                {
                    if (item == null)
                        continue;

                    // 音程を扱える素材だけ使う
                    if (!item.allowPitchShift)
                        continue;

                    if (!item.HasBasePitch)
                        continue;

                    if (item.clipRef == null)
                        continue;
                    if (item.imageRef == null)
                        continue;

                    candidates.Add(item);
                }

                if (candidates.Count > 0)
                {
                    var selected =
                        candidates[UnityEngine.Random.Range(0, candidates.Count)];

                    // Game3 は図鑑の元 AudioClip を直接再生する。
                    // 48,000 Hz の素材を AudioBuffer(44,100 Hz) に変換しない。
                    _baseClip = selected.clipRef;
                    _baseImage = selected.imageRef;
                    return true;
                }
            }

            // 2. 音図鑑に使える音が無ければユーザー録音
            if (_storage != null)
            {
                var listResult = _storage.ListSounds();

                if (listResult.IsSuccess &&
                    listResult.Value != null &&
                    listResult.Value.Count > 0)
                {
                    foreach (var item in listResult.Value)
                    {
                        if (item.meta == null ||
                            string.IsNullOrEmpty(item.meta.id))
                        {
                            continue;
                        }

                        var bufferResult =
                            _storage.LoadSoundBuffer(item.meta.id);

                        if (bufferResult.IsSuccess &&
                            bufferResult.Value != null)
                        {
                            _baseBuffer = bufferResult.Value;

                            return true;
                        }
                    }
                }
            }

            return false;
        }
        public void PlayAnswerHint()
        {
            if (_currentQuestion == null)
                return;

            if (_isResolvingAnswer || _isPlayingHint)
                return;

            StartCoroutine(PlayAnswerHintCoroutine());
        }

        private IEnumerator PlayAnswerHintCoroutine()
        {
            _isPlayingHint = true;

            // ヒント開始：輪郭を実線にする
            if (wizardHintEdge != null)
            {
                wizardHintEdge.SetPlaying(true);
            }

            // 正解の音程を低い順に並べる
            List<int> answer =
                new List<int>(_currentQuestion.InitialOrder);

            answer.Sort();

            foreach (int cents in answer)
            {
                if (_baseClip != null && _catalogPitchPlayer != null)
                {
                    yield return PlayCatalogHintPitch(cents);
                }
                else
                {
                    PlayBasePitch(cents);
                    yield return new WaitForSecondsRealtime(
                        Mathf.Max(0.1f, hintMaxNoteSeconds));
                }
            }

            StopBasePitch();

            // ヒント終了：ぼやけた輪郭に戻す
            if (wizardHintEdge != null)
            {
                wizardHintEdge.SetPlaying(false);
            }

            _isPlayingHint = false;
        }
        public void PreviewPitch(int cents)
        {
            if (_isPlayingHint || _isResolvingAnswer)
                return;

            PlayBasePitch(cents);
        }

        private IEnumerator PlayCatalogHintPitch(int cents)
        {
            float naturalDuration =
                _catalogPitchPlayer.GetPlaybackDurationSeconds(cents);
            float maxDuration = Mathf.Max(0.1f, hintMaxNoteSeconds);
            float playDuration = Mathf.Min(naturalDuration, maxDuration);
            bool requiresEarlyStop = naturalDuration > maxDuration;
            float releaseDuration = requiresEarlyStop
                ? Mathf.Min(Mathf.Max(0f, hintReleaseSeconds), playDuration)
                : 0f;
            float sustainDuration = Mathf.Max(0f, playDuration - releaseDuration);

            _catalogPitchPlayer.SetVolume(1f);
            if (!_catalogPitchPlayer.Play(cents))
                yield break;

            if (sustainDuration > 0f)
                yield return new WaitForSecondsRealtime(sustainDuration);

            if (releaseDuration > 0f)
            {
                float elapsed = 0f;
                while (elapsed < releaseDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / releaseDuration);
                    _catalogPitchPlayer.SetVolume(1f - Mathf.SmoothStep(0f, 1f, t));
                    yield return null;
                }
            }

            _catalogPitchPlayer.Stop();

            float gap = Mathf.Max(0f, hintGapSeconds);
            if (gap > 0f)
                yield return new WaitForSecondsRealtime(gap);
        }

        private void PlayBasePitch(int cents)
        {
            if (_baseClip != null)
            {
                _catalogPitchPlayer?.Play(cents);
                return;
            }

            _pitch?.Play(cents);
        }

        private void StopBasePitch()
        {
            _catalogPitchPlayer?.Stop();
            _pitch?.Stop();
        }

        private void PresentQuestion()
        {
            if (_currentQuestion == null)
                return;

            int count = _currentQuestion.InitialOrder.Count;

            // 使用するHomeSlotのみ表示
            for (int i = 0; i < homeSlots.Count; i++)
            {
                if (homeSlots[i] != null)
                {
                    homeSlots[i].gameObject.SetActive(i < count);
                }
            }

            // 楽器の設定
            for (int i = 0; i < pitchItems.Count; i++)
            {
                var view = pitchItems[i];

                if (view == null)
                    continue;

                if (i < count)
                {
                    view.gameObject.SetActive(true);

                    view.Setup(
                        this,
                        _currentQuestion.InitialOrder[i],
                        _baseImage
                    );
                }
                else
                {
                    view.gameObject.SetActive(false);
                }
            }

            // レイアウト更新
            Canvas.ForceUpdateCanvases();

            // 前回追加した初期位置記録がある場合
            foreach (var item in pitchItems)
            {
                if (item == null || !item.gameObject.activeInHierarchy)
                    continue;

                var drag = item.GetComponent<PitchItemDragHandler>();

                if (drag != null)
                    drag.CaptureHomePosition();
            }
        }

        private IEnumerator HandleCorrectAnswer()
        {
            _isResolvingAnswer = true;

           

            ShowResult("正解！");

            wizardReaction?.PlayCorrect();

            yield return new WaitForSecondsRealtime(
                resultDisplaySeconds
            );

            // カードを下段へ戻す
            ResetPitchItemsForNextQuestion();

            // 次の問題番号へ
            _questionIndex++;

            int questionCount =
                config.GetQuestionCount(difficultyIndex);

            // -----------------------------
            // 全問終了
            // -----------------------------
            if (_questionIndex >= questionCount)
            {
                //Debug.Log("Game3: 全問クリア！");

                ShowResult("全問クリア！");

                yield return new WaitForSecondsRealtime(
                    clearDisplaySeconds
                );

                HideResult();

                // ゲーム状態をリセット
                _currentQuestion = null;
                _questionIndex = 0;

                // ゲーム画面を閉じる
                if (gamePanel != null)
                {
                    gamePanel.SetActive(false);
                }

                // 難易度選択画面へ戻る
                if (difficultySelectPanel != null)
                {
                    difficultySelectPanel.SetActive(true);
                }

                _isResolvingAnswer = false;

                
                yield break;
            }

            // -----------------------------
            // まだ次の問題がある
            // -----------------------------
            HideResult();

            StartQuestion();

            _isResolvingAnswer = false;
        }
        private IEnumerator HandleWrongAnswer()
        {
            _isResolvingAnswer = true;

            
            ShowResult("不正解");

            wizardReaction?.PlayWrong();

            // 今作った「真下に落ちる」アニメーション
            ReturnAllPitchItemsHome();

            yield return new WaitForSecondsRealtime(
                resultDisplaySeconds
            );

            HideResult();

            _isResolvingAnswer = false;
        }
        private void ShowResult(string message)
        {
            if (resultText == null)
                return;

            resultText.text = message;
            resultText.gameObject.SetActive(true);
        }

        private void HideResult()
        {
            if (resultText == null)
                return;

            resultText.gameObject.SetActive(false);
        }
        private void ResetPitchItemsForNextQuestion()
        {
            foreach (PitchItemView item in pitchItems)
            {
                if (item == null)
                    continue;

                PitchItemDragHandler drag =
                    item.GetComponent<PitchItemDragHandler>();

                if (drag != null)
                {
                    drag.SendHome();
                }
            }
        }

        public void BackToDifficultySelection()
        {
            // 正誤表示などの処理を止める
            StopAllCoroutines();

            wizardReaction?.Clear();


            _isResolvingAnswer = false;
            _isPlayingHint = false;
            HideResult();
            if (wizardHintEdge != null)
            {
                wizardHintEdge.SetPlaying(false);
            }
            // 再生中の音を止める
            StopBasePitch();

            // PitchItemを全部元の下段へ戻す
            foreach (PitchItemView item in pitchItems)
            {
                if (item == null)
                    continue;

                PitchItemDragHandler dragHandler =
                    item.GetComponent<PitchItemDragHandler>();

                if (dragHandler != null)
                {
                    dragHandler.SendHome();
                }
            }

            // 現在の問題をリセット
            _currentQuestion = null;
            _questionIndex = 0;

            // ゲーム画面 → 難易度選択画面
            if (gamePanel != null)
            {
                gamePanel.SetActive(false);
            }

            if (difficultySelectPanel != null)
            {
                difficultySelectPanel.SetActive(true);
            }

            ApplyDifficultyHud();
        }
        public override void OnBackPressed()
        {
            // ゲーム中なら、まず難易度選択へ戻る
            if (gamePanel != null && gamePanel.activeSelf)
            {
                BackToDifficultySelection();
                return;
            }

            // 難易度選択画面なら、ゲーム選択画面へ戻る
            StopBasePitch();

            if (_nav == null)
            {
                _nav = ServiceRegistry.Resolve<INavigationService>();
            }

            GeidaiNavigateBack.LeaveGameScene(_nav);
        }

        private void OnDestroy()
        {
            _catalogPitchPlayer?.Dispose();
            _catalogPitchPlayer = null;
        }
    }
}
