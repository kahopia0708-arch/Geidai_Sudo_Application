using Geidai.Common.UI;
using UnityEditor;
using UnityEngine;

namespace Geidai.EditorTools
{
    /// <summary>UITheme_Default.asset を HomeUiTheme と同じパレットに揃える。</summary>
    public static class GeidaiUiThemeAssetSync
    {
        private const string AssetPath = "Assets/Settings/UITheme_Default.asset";

        [MenuItem("Geidai/UI/Sync UITheme Default From Code Palette")]
        public static void SyncDefaultAsset()
        {
            var theme = AssetDatabase.LoadAssetAtPath<UITheme>(AssetPath);
            if (theme == null)
            {
                Debug.LogError("[Geidai] UITheme not found: " + AssetPath);
                return;
            }

            Undo.RecordObject(theme, "Sync UITheme");
            theme.primaryColor = new Color(1f, 0.831f, 0.278f, 1f);
            theme.secondaryColor = new Color(0.180f, 0.490f, 0.357f, 1f);
            theme.backgroundColor = new Color(0.549f, 0.780f, 0.941f, 1f);
            theme.textColor = new Color(0.169f, 0.165f, 0.298f, 1f);
            theme.homeCardRec = new Color(1f, 0.761f, 0.659f, 1f);
            theme.homeCardCreate = new Color(0.851f, 0.816f, 0.961f, 1f);
            theme.homeCardPlay = new Color(1f, 0.831f, 0.278f, 1f);
            theme.homeCardLibrary = new Color(0.749f, 0.910f, 0.784f, 1f);
            EditorUtility.SetDirty(theme);
            AssetDatabase.SaveAssets();
            Debug.Log("[Geidai] UITheme_Default synced.");
        }
    }
}