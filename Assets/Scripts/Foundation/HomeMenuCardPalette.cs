using UnityEngine;

namespace Geidai.Foundation
{
    /// <summary>ホーム 2×2 カードのモジュール別タイル色。</summary>
    public static class HomeMenuCardPalette
    {
        public static Color FillFor(ModuleId moduleId)
        {
            switch (moduleId)
            {
                case ModuleId.Rec:
                    return HomeUiTheme.HomeCardRec;
                case ModuleId.Create:
                    return HomeUiTheme.HomeCardCreate;
                case ModuleId.GameSelect:
                    return HomeUiTheme.HomeCardPlay;
                case ModuleId.Library:
                    return HomeUiTheme.HomeCardLibrary;
                case ModuleId.Collection:
                    return HomeUiTheme.HomeCardPlay;
                default:
                    return HomeUiTheme.HomeCardDefault;
            }
        }
    }
}