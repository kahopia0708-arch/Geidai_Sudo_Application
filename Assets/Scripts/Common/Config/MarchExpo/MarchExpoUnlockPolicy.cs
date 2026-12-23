namespace Geidai.Common.Config.MarchExpo
{
    /// <summary>三月展示の解放ポリシー（スターター楽器・イベントキー）。</summary>
    public static class MarchExpoUnlockPolicy
    {
        public const string RecordingChallengeKey = "march.recording";
        public const string FreePlayGameKey = "march.freeplay";

        /// <summary>展示開始時から音作りで使える制作音（3種）。</summary>
        public static readonly string[] StarterInstrumentIds =
        {
            "Bell_01",
            "Clochette_01",
            "FuwaFuwa_01"
        };

        public static bool IsStarterInstrument(string soundId)
        {
            if (string.IsNullOrEmpty(soundId)) return false;
            for (int i = 0; i < StarterInstrumentIds.Length; i++)
            {
                if (StarterInstrumentIds[i] == soundId) return true;
            }

            return false;
        }
    }
}