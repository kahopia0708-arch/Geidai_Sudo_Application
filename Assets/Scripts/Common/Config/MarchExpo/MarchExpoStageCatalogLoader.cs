using UnityEngine;

namespace Geidai.Common.Config.MarchExpo
{
    public static class MarchExpoStageCatalogLoader
    {
        private static MarchExpoStageCatalog _cached;
        private static string _cachedPath;

        public static MarchExpoStageCatalog Current
        {
            get
            {
                var settings = ExhibitionSettingsProvider.Current;
                var path = settings != null
                    ? settings.MarchStageCatalogResourcesPath
                    : string.Empty;
                if (string.IsNullOrEmpty(path))
                    path = "Geidai/MarchExpo/StageCatalog_Prototype";

                if (_cached != null && _cachedPath == path)
                    return _cached;

                _cachedPath = path;
                _cached = Resources.Load<MarchExpoStageCatalog>(path);
                return _cached;
            }
        }

#if UNITY_INCLUDE_TESTS
        public static void ResetForTests()
        {
            _cached = null;
            _cachedPath = null;
        }
#endif
    }
}