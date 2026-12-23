using UnityEngine;

namespace Geidai.Foundation
{
    /// <summary>
    /// UI タップ音・画面遷移 SE。
    /// 楽器ライブラリ音源は使わず、短い合成クリップのみ（ゲーム用音と混ざらない）。
    /// </summary>
    public static class GeidaiUiSfx
    {
        private const int SampleRate = 44100;

        private static AudioSource _source;
        private static AudioClip _click;
        private static AudioClip _navigate;
        private static float _clickVolume = 0.5f;
        private static float _navigateVolume = 0.28f;

        internal static void Install(AudioSource source)
        {
            _source = source;
            _click ??= CreateClickClip();
            _navigate ??= CreateNavigateClip();
        }

        public static void PlayClick()
        {
            PlayOneShot(_click, _clickVolume);
        }

        public static void PlayNavigate()
        {
            PlayOneShot(_navigate, _navigateVolume);
        }

        private static void PlayOneShot(AudioClip clip, float volume)
        {
            if (_source == null || clip == null) return;
            _source.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        private static AudioClip CreateClickClip()
        {
            const float duration = 0.028f;
            int count = Mathf.CeilToInt(SampleRate * duration);
            var data = new float[count];
            for (var i = 0; i < count; i++)
            {
                var t = i / (float)SampleRate;
                var env = Mathf.Exp(-t * 280f);
                var transient = i switch
                {
                    0 => 0.95f,
                    1 => 0.55f,
                    2 => 0.22f,
                    _ => 0f
                };
                var noise = PseudoNoise(i, 17) * 0.62f;
                var snap = Mathf.Sin(2f * Mathf.PI * 3200f * t) * 0.38f;
                var body = Mathf.Sin(2f * Mathf.PI * 1400f * t) * 0.18f * Mathf.Exp(-t * 400f);
                data[i] = (transient + noise + snap + body) * env;
            }

            return CreateClip("GeidaiUiClick", data);
        }

        private static AudioClip CreateNavigateClip()
        {
            const float duration = 0.1f;
            int count = Mathf.CeilToInt(SampleRate * duration);
            var data = new float[count];
            var phase = 0f;
            for (var i = 0; i < count; i++)
            {
                var t = i / (float)SampleRate;
                var env = Mathf.SmoothStep(1f, 0f, t / duration);
                var freq = Mathf.Lerp(160f, 70f, t / duration);
                phase += 2f * Mathf.PI * freq / SampleRate;
                var body = Mathf.Sin(phase) * 0.22f;
                var air = PseudoNoise(i, 41) * 0.12f;
                data[i] = (body + air) * env;
            }

            return CreateClip("GeidaiUiNavigate", data);
        }

        private static float PseudoNoise(int index, int salt)
        {
            var x = Mathf.Sin((index + salt) * 12.9898f) * 43758.5453f;
            return (x - Mathf.Floor(x)) * 2f - 1f;
        }

        private static AudioClip CreateClip(string name, float[] data)
        {
            var clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}