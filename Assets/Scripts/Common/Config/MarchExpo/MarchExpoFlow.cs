namespace Geidai.Common.Config.MarchExpo
{
    /// <summary>三月展示フロー（ステージ進行）が有効か。</summary>
    public static class MarchExpoFlow
    {
        public static bool IsEnabled
        {
            get
            {
                var settings = ExhibitionSettingsProvider.Current;
                return settings != null
                       && settings.IsExhibitionMode
                       && settings.EnableMarchExpoFlow;
            }
        }
    }
}