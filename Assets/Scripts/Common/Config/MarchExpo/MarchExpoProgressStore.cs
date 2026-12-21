using UnityEngine;

namespace Geidai.Common.Config.MarchExpo
{
    /// <summary>
    /// 三月展示用の進行・ポイント（ゲスト／PlayerPrefs 叩き台）。
    /// </summary>
    public static class MarchExpoProgressStore
    {
        private const string KeyCurrentStage = "geidai.march.current_stage";
        private const string KeyLastInputUnix = "geidai.march.last_input_unix";
        private const string KeyPoints = "geidai.march.points";
        private const string KeyDailyStamp = "geidai.march.daily_stamp";

        public static int CurrentStage
        {
            get => PlayerPrefs.GetInt(KeyCurrentStage, 1);
            set
            {
                PlayerPrefs.SetInt(KeyCurrentStage, Mathf.Max(1, value));
                PlayerPrefs.Save();
            }
        }

        public static int Points
        {
            get => PlayerPrefs.GetInt(KeyPoints, 0);
            private set
            {
                PlayerPrefs.SetInt(KeyPoints, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static void RecordUserInput()
        {
            PlayerPrefs.SetString(KeyLastInputUnix, UnixNow().ToString());
            PlayerPrefs.Save();
        }

        public static bool TryGetIdleElapsedSeconds(out double elapsedSeconds)
        {
            elapsedSeconds = 0d;
            var raw = PlayerPrefs.GetString(KeyLastInputUnix, string.Empty);
            if (string.IsNullOrEmpty(raw) || !long.TryParse(raw, out var lastUnix))
            {
                RecordUserInput();
                return false;
            }

            elapsedSeconds = UnixNow() - lastUnix;
            return true;
        }

        public static void ResetToStageOne()
        {
            CurrentStage = 1;
            RecordUserInput();
        }

        public static void SetStartStage(int stageNumber)
        {
            CurrentStage = Mathf.Max(1, stageNumber);
            RecordUserInput();
        }

        public static void AdvanceAfterStageRun()
        {
            CurrentStage = CurrentStage + 1;
            RecordUserInput();
        }

        public static void AddPoints(int amount)
        {
            if (amount <= 0) return;
            Points = Points + amount;
        }

        /// <summary>初回起動または日付が変わったら true（デイリーお題スタブ）。</summary>
        public static bool TryClaimDailyStub()
        {
            var today = System.DateTime.UtcNow.ToString("yyyy-MM-dd");
            var last = PlayerPrefs.GetString(KeyDailyStamp, string.Empty);
            if (last == today) return false;
            PlayerPrefs.SetString(KeyDailyStamp, today);
            PlayerPrefs.Save();
            AddPoints(1);
            return true;
        }

#if UNITY_INCLUDE_TESTS
        public static void ResetForTests()
        {
            PlayerPrefs.DeleteKey(KeyCurrentStage);
            PlayerPrefs.DeleteKey(KeyLastInputUnix);
            PlayerPrefs.DeleteKey(KeyPoints);
            PlayerPrefs.DeleteKey(KeyDailyStamp);
            PlayerPrefs.Save();
        }
#endif

        private static long UnixNow() => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }
}