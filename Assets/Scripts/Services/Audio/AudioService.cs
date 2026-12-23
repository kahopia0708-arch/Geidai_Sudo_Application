using System;
using UnityEngine;
using Geidai.Common.Audio;
using Geidai.Common.Create;
using Geidai.Common.Models;
using Geidai.Common.Results;
using Geidai.Common.Utils;

namespace Geidai.Services.Audio
{
    /// <summary>
    /// 録音/再生の共有実装（U4 + U7/U8）。
    /// Create 用にデュアル AudioSource リグを遅延生成する。
    /// </summary>
    public class AudioService : IAudioService
    {
        private const int RecordSeconds = 3;

        private readonly AudioBuffer _buffer = new AudioBuffer();
        private AudioClip _recordingClip;
        private AudioClip _playbackClip;
        private string _device;
        private int _recordingSampleRate = AudioBuffer.SampleRate;

        private GameObject _rig;
        private EffectChain _effectChain;
        private AudioSource _playbackSource;

        private GameObject _layerRig;
        private AudioSource _layerSourceA;
        private AudioSource _layerSourceB;
        private EffectChain _layerEffectA;
        private EffectChain _layerEffectB;

#if UNITY_EDITOR
        private bool _editorSyntheticRecording;
        private float _editorSyntheticRecordStartUnscaled;
#endif

        public string RecordingDeviceName => _device;

        public float GetRecordingLivePeak()
        {
#if UNITY_EDITOR
            return ComputeEditorLivePeak();
#else
            return -1f;
#endif
        }

        private void EnsureRig()
        {
            if (_rig != null && _effectChain != null && _playbackSource != null) return;

            if (_rig == null)
            {
                _rig = new GameObject("Geidai.AudioService.Rig");
                UnityEngine.Object.DontDestroyOnLoad(_rig);
            }
            if (_effectChain == null)
            {
                _effectChain = _rig.GetComponent<EffectChain>();
                if (_effectChain == null) _effectChain = _rig.AddComponent<EffectChain>();
                _effectChain.EnsureComponents();
            }
            _playbackSource = _effectChain.Source;
            ConfigurePlaybackSource(_playbackSource);
        }

        private static void ConfigurePlaybackSource(AudioSource source)
        {
            if (source == null) return;
            source.spatialBlend = 0f;
            source.playOnAwake = false;
            source.loop = false;
            source.mute = false;
        }

        private void EnsureLayerRig()
        {
            if (_layerRig != null && _layerSourceA != null && _layerSourceB != null) return;

            if (_layerRig == null)
            {
                _layerRig = new GameObject("Geidai.AudioService.LayerRig");
                UnityEngine.Object.DontDestroyOnLoad(_layerRig);
            }

            var goA = _layerRig.transform.Find("LayerA");
            if (goA == null)
            {
                var child = new GameObject("LayerA");
                child.transform.SetParent(_layerRig.transform, false);
                goA = child.transform;
            }
            var goB = _layerRig.transform.Find("LayerB");
            if (goB == null)
            {
                var child = new GameObject("LayerB");
                child.transform.SetParent(_layerRig.transform, false);
                goB = child.transform;
            }

            _layerEffectA = EnsureChain(goA);
            _layerEffectA.EnsureComponents();
            _layerSourceA = _layerEffectA.Source;

            _layerEffectB = EnsureChain(goB);
            _layerEffectB.EnsureComponents();
            _layerSourceB = _layerEffectB.Source;
        }

        // GetComponent は未アタッチ時に「偽 null」を返すため ?? では AddComponent に落ちない。
        private static EffectChain EnsureChain(Transform target)
        {
            var chain = target.GetComponent<EffectChain>();
            return chain != null ? chain : target.gameObject.AddComponent<EffectChain>();
        }

        public Result StartRecording()
        {
            try
            {
                if (Microphone.devices == null || Microphone.devices.Length == 0)
                {
#if UNITY_EDITOR
                    _editorSyntheticRecording = true;
                    _editorSyntheticRecordStartUnscaled = Time.unscaledTime;
                    SafeLogger.Warn(
                        "[Audio] Editor: Microphone.devices is empty — recording a test tone. " +
                        "On macOS, allow Unity Editor under Privacy & Security → Microphone for real capture.");
                    return Result.Ok();
#else
                    return Result.Fail(ResultCode.NotFound, "マイクが みつからないよ");
#endif
                }

#if UNITY_EDITOR
                _editorSyntheticRecording = false;
#endif
                _device = ChooseMicrophoneDevice();
                if (string.IsNullOrEmpty(_device))
                    return Result.Fail(ResultCode.NotFound, "マイクが みつからないよ");

                if (Microphone.IsRecording(_device))
                    Microphone.End(_device);

                _recordingSampleRate = ResolveMicrophoneSampleRate(_device);
                // Editor も実機と同じ 3 秒・非ループ（loop 10 秒だと macOS Editor で無音のまま進む事例あり）
                var loopBuffer = false;
                var recordLengthSec = RecordSeconds;
#if UNITY_EDITOR
                LogEditorMicrophoneDevices(_device, _recordingSampleRate);
#endif

                _recordingClip = Microphone.Start(
                    _device,
                    loopBuffer,
                    recordLengthSec,
                    _recordingSampleRate);
                if (_recordingClip == null)
                    return Result.Fail(ResultCode.IOError, "ろくおんを はじめられなかったよ");

                return Result.Ok();
            }
            catch (Exception e)
            {
                SafeLogger.Error("[Audio] StartRecording failed: " + e.Message);
                return Result.Fail(ResultCode.IOError, "ろくおんを はじめられなかったよ");
            }
        }

        public Result<AudioBuffer> StopRecording()
        {
            try
            {
#if UNITY_EDITOR
                if (_editorSyntheticRecording)
                {
                    _editorSyntheticRecording = false;
                    float elapsed = Mathf.Clamp(
                        Time.unscaledTime - _editorSyntheticRecordStartUnscaled,
                        0.2f,
                        AudioBuffer.DurationSeconds);
                    FillEditorSyntheticTone(_buffer.Samples, elapsed);
                    return Result<AudioBuffer>.Ok(_buffer);
                }
#endif

                if (_recordingClip == null)
                    return Result<AudioBuffer>.Fail(ResultCode.NotFound, "ろくおんデータが ないよ");

                int endFrame = 0;
                if (!string.IsNullOrEmpty(_device) && Microphone.IsRecording(_device))
                    endFrame = Microphone.GetPosition(_device);

                if (endFrame <= 0)
                    endFrame = _recordingClip.samples;

                int framesToStore = AudioBuffer.SampleCount;
                if (_recordingSampleRate != AudioBuffer.SampleRate && _recordingSampleRate > 0)
                {
                    float seconds = AudioBuffer.DurationSeconds;
                    framesToStore = Mathf.RoundToInt(seconds * _recordingSampleRate);
                }

                if (!string.IsNullOrEmpty(_device) && Microphone.IsRecording(_device))
                    Microphone.End(_device);

                int capturedFrames = CopyClipFramesToMonoBuffer(
                    _recordingClip, endFrame, framesToStore, _buffer.Samples);

                if (_recordingSampleRate != AudioBuffer.SampleRate)
                    ResampleInPlace(_buffer.Samples, capturedFrames, AudioBuffer.SampleCount);

#if UNITY_EDITOR
                LogEditorCaptureStats(_recordingClip, endFrame, capturedFrames, ComputePeak(_buffer.Samples));
                ReplaceWithEditorSyntheticIfSilent(_buffer.Samples);
#endif

                return Result<AudioBuffer>.Ok(_buffer);
            }
            catch (Exception e)
            {
                SafeLogger.Error("[Audio] StopRecording failed: " + e.Message);
                return Result<AudioBuffer>.Fail(ResultCode.IOError, "ろくおんを とめられなかったよ");
            }
        }

        public Result Play(AudioBuffer buffer) => PlayInternal(buffer, null, false);

        public Result Play(AudioBuffer buffer, SoundEffectSettingsData settings)
            => PlayInternal(buffer, settings, true);

        private Result PlayInternal(AudioBuffer buffer, SoundEffectSettingsData settings, bool applyEffects)
        {
            try
            {
                if (buffer == null || buffer.Samples == null)
                    return Result.Fail(ResultCode.ValidationError, "さいせいする おとが ないよ");

                EnsureRig();
                if (_playbackSource == null)
                    return Result.Fail(ResultCode.Unknown, "さいせいの じゅんびが できてないよ");

                StopLayersQuiet();

                if (applyEffects)
                {
                    if (settings != null)
                        _effectChain.Apply(settings, true, true, true, true, true);
                    else
                        _effectChain.Apply(new SoundEffectSettingsData(), false, false, false, false, false);
                }

                if (_playbackClip == null || _playbackClip.samples != buffer.Samples.Length)
                    _playbackClip = AudioClip.Create("audio_playback", buffer.Samples.Length, AudioBuffer.Channels, AudioBuffer.SampleRate, false);

                _playbackClip.SetData(buffer.Samples, 0);
                _playbackSource.clip = _playbackClip;
                ConfigurePlaybackSource(_playbackSource);
                _playbackSource.volume = 1f;
                _playbackSource.Play();
                if (!_playbackSource.isPlaying)
                    return Result.Fail(ResultCode.IOError, "さいせいを はじめられなかったよ");
                return Result.Ok();
            }
            catch (Exception e)
            {
                SafeLogger.Error("[Audio] Play failed: " + e.Message);
                return Result.Fail(ResultCode.IOError, "さいせいできなかったよ");
            }
        }

        public Result ApplyEffects(SoundEffectSettingsData settings, bool allOn, bool pitchOn, bool noiseOn, bool timbreOn, bool reverbOn)
        {
            try
            {
                if (settings == null)
                    return Result.Fail(ResultCode.ValidationError, "せっていが ないよ");

                EnsureRig();
                _effectChain.Apply(settings, allOn, pitchOn, noiseOn, timbreOn, reverbOn);
                return Result.Ok();
            }
            catch (Exception e)
            {
                SafeLogger.Error("[Audio] ApplyEffects failed: " + e.Message);
                return Result.Fail(ResultCode.Unknown, "こうかを はんえいできなかったよ");
            }
        }

        public Result Stop()
        {
            try
            {
                if (_playbackSource != null && _playbackSource.isPlaying)
                    _playbackSource.Stop();
                StopLayersQuiet();
                return Result.Ok();
            }
            catch (Exception e)
            {
                SafeLogger.Error("[Audio] Stop failed: " + e.Message);
                return Result.Fail(ResultCode.Unknown, "とめられなかったよ");
            }
        }

        public bool IsPlaying
        {
            get
            {
                if (_playbackSource != null && _playbackSource.isPlaying) return true;
                if (_layerSourceA != null && _layerSourceA.isPlaying) return true;
                if (_layerSourceB != null && _layerSourceB.isPlaying) return true;
                return false;
            }
        }

        public AudioSource GetPlaybackSource()
        {
            EnsureRig();
            return _playbackSource;
        }

        public Result PlayCuratedClip(AudioClip clip)
        {
            try
            {
                if (clip == null)
                    return Result.Fail(ResultCode.ValidationError, "おとが ないよ");

                EnsureRig();
                StopLayersQuiet();
                _effectChain.Apply(new SoundEffectSettingsData(), false, false, false, false, false);
                _playbackSource.clip = clip;
                _playbackSource.volume = 1f;
                _playbackSource.Play();
                return Result.Ok();
            }
            catch (Exception e)
            {
                SafeLogger.Error("[Audio] PlayCuratedClip failed: " + e.Message);
                return Result.Fail(ResultCode.IOError, "さいせいできなかったよ");
            }
        }

        public Result PlayLayers(AudioClip clipA, SoundRecipeLayer layerA, AudioClip clipB, SoundRecipeLayer layerB)
        {
            try
            {
                bool hasA = clipA != null && layerA != null && !string.IsNullOrEmpty(layerA.curatedSoundId);
                bool hasB = clipB != null && layerB != null && !string.IsNullOrEmpty(layerB.curatedSoundId);
                if (!hasA && !hasB)
                    return Result.Fail(ResultCode.ValidationError, "おとを えらんでね");

                EnsureLayerRig();
                if (_playbackSource != null && _playbackSource.isPlaying)
                    _playbackSource.Stop();

                if (hasA)
                    StartOrUpdateLayer(_layerSourceA, _layerEffectA, clipA, layerA);
                else
                    StopLayer(_layerSourceA);
                if (hasB)
                    StartOrUpdateLayer(_layerSourceB, _layerEffectB, clipB, layerB);
                else
                    StopLayer(_layerSourceB);

                return Result.Ok();
            }
            catch (Exception e)
            {
                SafeLogger.Error("[Audio] PlayLayers failed: " + e.Message);
                return Result.Fail(ResultCode.IOError, "さいせいできなかったよ");
            }
        }

        public Result<byte[]> RenderRecipeToWav(AudioClip clipA, SoundRecipeLayer layerA, AudioClip clipB, SoundRecipeLayer layerB)
        {
            try
            {
                bool hasA = clipA != null && layerA != null && !string.IsNullOrEmpty(layerA.curatedSoundId);
                bool hasB = clipB != null && layerB != null && !string.IsNullOrEmpty(layerB.curatedSoundId);
                if (!hasA && !hasB)
                    return Result<byte[]>.Fail(ResultCode.ValidationError, "おとを えらんでね");

                float[] mixed = MixOffline(
                    hasA ? clipA : null, hasA ? RecipeValidator.Clamp(new SoundRecipe { layerA = layerA }).layerA : null,
                    hasB ? clipB : null, hasB ? RecipeValidator.Clamp(new SoundRecipe { layerB = layerB }).layerB : null);

                if (mixed == null || mixed.Length == 0)
                    return Result<byte[]>.Fail(ResultCode.ValidationError, "おとが ないよ");

                byte[] wav = WavCodec.Encode(mixed, AudioBuffer.SampleRate, 1);
                return Result<byte[]>.Ok(wav);
            }
            catch (Exception e)
            {
                SafeLogger.Error("[Audio] RenderRecipeToWav failed: " + e.Message);
                return Result<byte[]>.Fail(ResultCode.IOError, "かきだしに しっぱいしたよ");
            }
        }

        private static void StartOrUpdateLayer(
            AudioSource source,
            EffectChain chain,
            AudioClip clip,
            SoundRecipeLayer layer)
        {
            var clamped = layer.Clone();
            RecipeValidator.ClampLayer(clamped);
            var settings = ToSettings(clamped);
            bool shouldStart = source.clip != clip || !source.isPlaying;
            chain.Apply(settings, true, true, true, true, true);
            source.clip = clip;
            source.volume = clamped.volume;
            // スライダー調整中に鳴り続けないと変化を聴き比べられないため、プレビューはループ再生。
            source.loop = true;
            if (shouldStart) source.Play();
        }

        private static void StopLayer(AudioSource source)
        {
            if (source != null && source.isPlaying) source.Stop();
        }

        private void StopLayersQuiet()
        {
            if (_layerSourceA != null && _layerSourceA.isPlaying) _layerSourceA.Stop();
            if (_layerSourceB != null && _layerSourceB.isPlaying) _layerSourceB.Stop();
        }

        private static SoundEffectSettingsData ToSettings(SoundRecipeLayer layer)
        {
            return new SoundEffectSettingsData
            {
                pitchSemitones = layer.pitchSemitones,
                reverb = layer.reverb,
                noiseLevel = NoiseLevel.None,
                timbre = MapTimbre(layer.timbre)
            };
        }

        private static TimbreType MapTimbre(RecipeTimbreKind kind)
        {
            switch (kind)
            {
                case RecipeTimbreKind.Robot: return TimbreType.Hard;
                case RecipeTimbreKind.Chorus: return TimbreType.Soft;
                default: return TimbreType.Original;
            }
        }

        /// <summary>
        /// 簡易オフラインミックス: 各クリップを GetData → volume 乗算 → pitch は線形再サンプル近似 → 加算クランプ。
        /// MVP 品質。DSP 精度は後続改善。
        /// </summary>
        private static float[] MixOffline(AudioClip clipA, SoundRecipeLayer layerA, AudioClip clipB, SoundRecipeLayer layerB)
        {
            float[] a = clipA != null ? ExtractMono(clipA, layerA) : null;
            float[] b = clipB != null ? ExtractMono(clipB, layerB) : null;
            int len = Math.Max(a?.Length ?? 0, b?.Length ?? 0);
            if (len == 0) return Array.Empty<float>();

            var mixed = new float[len];
            for (int i = 0; i < len; i++)
            {
                float s = 0f;
                if (a != null && i < a.Length) s += a[i];
                if (b != null && i < b.Length) s += b[i];
                if (s > 1f) s = 1f;
                if (s < -1f) s = -1f;
                mixed[i] = s;
            }
            return mixed;
        }

        private static float[] ExtractMono(AudioClip clip, SoundRecipeLayer layer)
        {
            int samples = clip.samples * clip.channels;
            var data = new float[samples];
            clip.GetData(data, 0);

            // モノラル化（先頭チャンネル相当）
            float[] mono;
            if (clip.channels <= 1)
            {
                mono = data;
            }
            else
            {
                mono = new float[clip.samples];
                for (int i = 0; i < clip.samples; i++)
                    mono[i] = data[i * clip.channels];
            }

            float vol = layer != null ? RecipeClamp.ClampVolume(layer.volume) : 1f;
            int pitch = layer != null ? RecipeClamp.ClampPitch(layer.pitchSemitones) : 0;
            double ratio = PitchMath.SemitonesToRatio(pitch);

            // ピッチ変更: 出力長 = 入力長 / ratio
            int outLen = Math.Max(1, (int)(mono.Length / ratio));
            var pitched = new float[outLen];
            for (int i = 0; i < outLen; i++)
            {
                double srcIndex = i * ratio;
                int i0 = (int)srcIndex;
                int i1 = Math.Min(i0 + 1, mono.Length - 1);
                double t = srcIndex - i0;
                float sample = (float)((1.0 - t) * mono[Math.Min(i0, mono.Length - 1)] + t * mono[i1]);
                pitched[i] = sample * vol;
            }
            return pitched;
        }

        private static string ChooseMicrophoneDevice()
        {
            var devices = Microphone.devices;
            if (devices == null || devices.Length == 0) return null;

            int preferred = PlayerPrefs.GetInt("Geidai.Editor.MicDeviceIndex", -1);
            if (preferred >= 0 && preferred < devices.Length)
                return devices[preferred];

#if UNITY_EDITOR
            for (int i = 0; i < devices.Length; i++)
            {
                var name = devices[i];
                if (IsLikelyVirtualMic(name)) continue;
                if (name.IndexOf("MacBook", StringComparison.OrdinalIgnoreCase) >= 0
                    || name.IndexOf("Built-in", StringComparison.OrdinalIgnoreCase) >= 0
                    || name.IndexOf("内蔵", StringComparison.Ordinal) >= 0)
                    return name;
            }

            for (int i = 0; i < devices.Length; i++)
            {
                if (!IsLikelyVirtualMic(devices[i]))
                    return devices[i];
            }
#endif
            return devices[0];
        }

        private static bool IsLikelyVirtualMic(string name)
        {
            if (string.IsNullOrEmpty(name)) return true;
            return name.IndexOf("Zoom", StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("Teams", StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("Virtual", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static int ResolveMicrophoneSampleRate(string device)
        {
            Microphone.GetDeviceCaps(device, out int minFreq, out int maxFreq);
            if (minFreq <= AudioBuffer.SampleRate && (maxFreq == 0 || maxFreq >= AudioBuffer.SampleRate))
                return AudioBuffer.SampleRate;
            if (maxFreq > 0) return maxFreq;
            if (minFreq > 0) return minFreq;
            return AudioBuffer.SampleRate;
        }

        /// <summary>
        /// Unity の GetData は offset 以降を配列全体長で受け取る必要があるため、クリップ全体を一度読む。
        /// 3秒以内の録音は先頭 [0, endFrame) を優先（ループバッファの末尾切片ミスを避ける）。
        /// </summary>
        private static int CopyClipFramesToMonoBuffer(AudioClip clip, int endFrame, int maxFrames, float[] dest)
        {
            if (clip == null || dest == null) return 0;

            int channels = Mathf.Max(1, clip.channels);
            int clipFrames = clip.samples;
            endFrame = Mathf.Clamp(endFrame, 0, clipFrames);
            if (endFrame <= 0)
            {
                Array.Clear(dest, 0, dest.Length);
                return 0;
            }

            int framesToRead = Mathf.Min(endFrame, maxFrames, dest.Length);
            int startFrame = 0;
            if (endFrame > maxFrames)
            {
                framesToRead = Mathf.Min(maxFrames, dest.Length);
                startFrame = endFrame - framesToRead;
            }

            var interleaved = new float[clipFrames * channels];
            if (!clip.GetData(interleaved, 0))
            {
                Array.Clear(dest, 0, dest.Length);
                return 0;
            }

            for (int i = 0; i < framesToRead; i++)
            {
                int frameIndex = startFrame + i;
                if (frameIndex >= clipFrames) break;
                int baseIdx = frameIndex * channels;
                if (channels == 1)
                {
                    dest[i] = interleaved[baseIdx];
                    continue;
                }

                float sum = 0f;
                for (int c = 0; c < channels; c++)
                    sum += interleaved[baseIdx + c];
                dest[i] = sum / channels;
            }

            for (int i = framesToRead; i < dest.Length; i++)
                dest[i] = 0f;

            return framesToRead;
        }

        private static void ResampleInPlace(float[] samples, int sourceLength, int targetLength)
        {
            if (samples == null || sourceLength <= 0 || targetLength <= 0 || sourceLength == targetLength)
                return;

            var temp = new float[sourceLength];
            Array.Copy(samples, temp, sourceLength);
            for (int i = 0; i < targetLength; i++)
            {
                float srcIndex = (float)i * (sourceLength - 1) / (targetLength - 1);
                int i0 = (int)srcIndex;
                int i1 = Mathf.Min(i0 + 1, sourceLength - 1);
                float t = srcIndex - i0;
                samples[i] = (1f - t) * temp[i0] + t * temp[i1];
            }
        }

#if UNITY_EDITOR
        private static void LogEditorMicrophoneDevices(string selected, int sampleRate)
        {
            var devices = Microphone.devices;
            bool auth = Application.HasUserAuthorization(UserAuthorization.Microphone);
            Microphone.GetDeviceCaps(selected, out int minHz, out int maxHz);
            SafeLogger.Log(
                "[Audio] Editor mic: selected=\"" + selected + "\" rate=" + sampleRate +
                " auth=" + auth +
                " caps=" + minHz + ".." + maxHz +
                " devices=[" + string.Join(", ", devices) + "]");
        }

        private float ComputeEditorLivePeak()
        {
            if (_recordingClip == null || string.IsNullOrEmpty(_device)
                || !Microphone.IsRecording(_device))
                return -1f;

            int pos = Microphone.GetPosition(_device);
            if (pos <= 0) return 0f;

            int channels = Mathf.Max(1, _recordingClip.channels);
            int clipFrames = _recordingClip.samples;
            var interleaved = new float[clipFrames * channels];
            if (!_recordingClip.GetData(interleaved, 0))
                return 0f;

            int framesToScan = Mathf.Min(pos, 8000);
            float peak = 0f;
            for (int i = 0; i < framesToScan; i++)
            {
                int baseIdx = i * channels;
                float v = Mathf.Abs(interleaved[baseIdx]);
                if (v > peak) peak = v;
            }

            return peak;
        }

        private static void LogEditorCaptureStats(AudioClip clip, int endFrame, int capturedFrames, float peak)
        {
            float clipPeak = 0f;
            if (clip != null)
            {
                int ch = Mathf.Max(1, clip.channels);
                var all = new float[clip.samples * ch];
                if (clip.GetData(all, 0))
                    clipPeak = ComputePeak(all);
            }

            SafeLogger.Log(
                "[Audio] Editor capture: endFrame=" + endFrame +
                " capturedFrames=" + capturedFrames +
                " peak=" + peak.ToString("F4") +
                " clipPeakAll=" + clipPeak.ToString("F4") +
                (clip != null
                    ? " clipSamples=" + clip.samples + " clipHz=" + clip.frequency
                    : ""));
        }

        private static void ReplaceWithEditorSyntheticIfSilent(float[] samples)
        {
            if (ComputePeak(samples) >= 0.002f) return;
            bool authApi = Application.HasUserAuthorization(UserAuthorization.Microphone);
            SafeLogger.Warn(
                "[Audio] Editor: captured silence — replacing with test tone (440Hz). authApi=" + authApi +
                ". 設定で Unity が ON でも無音のとき: Geidai → Audio でマイク番号変更、Zoom/Teams 終了、Hub からプロジェクトを開き直し。");
            FillEditorSyntheticTone(samples, AudioBuffer.DurationSeconds);
        }

        private static float ComputePeak(float[] samples)
        {
            if (samples == null || samples.Length == 0) return 0f;
            float peak = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float a = Mathf.Abs(samples[i]);
                if (a > peak) peak = a;
            }
            return peak;
        }

        private static void FillEditorSyntheticTone(float[] samples, float durationSeconds)
        {
            if (samples == null || samples.Length == 0) return;
            const float frequencyHz = 440f;
            const float amplitude = 0.25f;
            int count = Mathf.Min(
                samples.Length,
                Mathf.RoundToInt(durationSeconds * AudioBuffer.SampleRate));
            for (int i = 0; i < samples.Length; i++)
                samples[i] = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)AudioBuffer.SampleRate;
                samples[i] = amplitude * Mathf.Sin(2f * Mathf.PI * frequencyHz * t);
            }
        }
#endif
    }
}
