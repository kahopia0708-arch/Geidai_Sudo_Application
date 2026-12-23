using Geidai.Common.Models;
using UnityEngine;

namespace Geidai.Common.Config
{
    /// <summary>
    /// 11月展示など、機能を絞ったビルド用設定（Resources/Geidai/ExhibitionSettings）。
    /// 開発時は isExhibitionMode=false のまま。
    /// </summary>
    [CreateAssetMenu(fileName = "ExhibitionSettings", menuName = "Geidai/Exhibition Settings", order = 20)]
    public class GeidaiExhibitionSettings : ScriptableObject
    {
        [Tooltip("ON のとき展示用導線・ナビ制限を有効にする。")]
        [SerializeField] private bool isExhibitionMode;

        [Tooltip("メイン画面（Boot）の「はじめる」を出さず、自動でルーティングする。")]
        [SerializeField] private bool skipBootScreen;

        [Tooltip("未登録でも Home へ（展示 iPad 用。Register をスキップ）。")]
        [SerializeField] private bool allowHomeWithoutProfile;

        [Tooltip("Resources 内の HomeMenuConfig（例: Geidai/HomeMenuConfig_Exhibition）。空ならシーン既定。")]
        [SerializeField] private string homeMenuConfigResourcesPath = "Geidai/HomeMenuConfig_Exhibition";

        [Tooltip("展示中はゲーム選択の「もどる」を非表示。")]
        [SerializeField] private bool hideGameSelectBackButton = true;

        [Tooltip("GoTo 拒否するシーン（録音・音作り等）。")]
        [SerializeField] private SceneId[] blockedScenes =
        {
            SceneId.Rec,
            SceneId.Create,
            SceneId.Collection,
            SceneId.Theme
        };

        [Header("三月展示（ステージ進行）叩き台")]
        [Tooltip("ON のときステージ進行・5分アイドルリセット・レベル開始(1/25/65)を有効にする。")]
        [SerializeField] private bool enableMarchExpoFlow;

        [Tooltip("操作がないとき、ステージ1へ戻すまでの秒数（既定5分）。")]
        [SerializeField] private float marchIdleResetSeconds = 300f;

        [Tooltip("Resources の MarchExpoStageCatalog（例: Geidai/MarchExpo/StageCatalog_Prototype）。")]
        [SerializeField] private string marchStageCatalogResourcesPath = "Geidai/MarchExpo/StageCatalog_Prototype";

        [Tooltip("三月展示のポイント／録音チャレンジ解除ルール（例: Geidai/MarchExpo/UnlockRules_March2027）。")]
        [SerializeField] private string marchUnlockRulesResourcesPath = "Geidai/MarchExpo/UnlockRules_March2027";

        [Tooltip("おとずかんを一部のみ見せる（件数上限）。")]
        [SerializeField] private bool libraryPartialMode;

        [SerializeField] private int libraryPartialMaxItems = 12;

        public bool IsExhibitionMode => isExhibitionMode;
        public bool SkipBootScreen => skipBootScreen;
        public bool AllowHomeWithoutProfile => allowHomeWithoutProfile;
        public string HomeMenuConfigResourcesPath => homeMenuConfigResourcesPath ?? string.Empty;
        public bool HideGameSelectBackButton => hideGameSelectBackButton;

        /// <summary>
        /// 三月展示などホームから何度も入る導線では「もどる」を出す（11月のゲーム専用展示は非表示のまま）。
        /// </summary>
        public bool ShouldHideGameSelectBackButton =>
            hideGameSelectBackButton && !enableMarchExpoFlow;
        public SceneId[] BlockedScenes => blockedScenes;
        public bool EnableMarchExpoFlow => enableMarchExpoFlow;
        public float MarchIdleResetSeconds => marchIdleResetSeconds > 0f ? marchIdleResetSeconds : 300f;
        public string MarchStageCatalogResourcesPath => marchStageCatalogResourcesPath ?? string.Empty;
        public string MarchUnlockRulesResourcesPath => marchUnlockRulesResourcesPath ?? string.Empty;
        public bool LibraryPartialMode => libraryPartialMode;
        public int LibraryPartialMaxItems => libraryPartialMaxItems > 0 ? libraryPartialMaxItems : 12;

        public bool IsSceneBlocked(SceneId sceneId)
        {
            if (!isExhibitionMode || blockedScenes == null || blockedScenes.Length == 0)
                return false;
            for (int i = 0; i < blockedScenes.Length; i++)
            {
                if (blockedScenes[i] == sceneId) return true;
            }

            return false;
        }
    }
}
