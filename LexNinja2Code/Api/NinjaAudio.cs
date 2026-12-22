using System.Collections.Generic;
using System.Linq;
using BaseLib.Audio;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes;

namespace LexNinja2.LexNinja2Code.Api;

/// <summary>
/// 统一使用 BaseLib 的 ModAudio 播放原始音频资源。
/// 一次性音效直接交给 ModAudio，挂在 NRun 上随场景释放；循环音乐额外登记播放器，
/// 用于循环重播、按路径停止和淡出。音量完全由 BaseLib ModAudio / 游戏总线管理。
/// </summary>
public static class NinjaAudio
{
    private const ulong SfxCooldownUsec = 20_000;

    private static readonly List<MusicVoice> MusicVoices = [];
    private static readonly Dictionary<string, ModSound> MusicSounds = [];
    private static readonly Dictionary<string, ulong> LastSfxPlayUsec = [];

    private static SceneTree? _tree;
    private static ulong _lastTickUsec;

    private sealed class MusicVoice
    {
        public required string Key { get; init; }
        public required AudioStreamPlayer Player { get; init; }
        public required ulong StreamId { get; init; }
        public float BaseVolumeDb { get; set; }
        public bool Fading { get; set; }
        public float FadeElapsed { get; set; }
        public float FadeDuration { get; set; }
        public float FadeStartFactor { get; set; } = 1f;
        public float FadeFactor { get; set; } = 1f;
        public float AppliedVolumeDb { get; set; } = float.NaN;
    }

    // 基础播放（音量、音调）
    public static void PlaySfx(string path, float volume = 1f, float pitch = 1f)
    {
        if (!NinjaConfig.IsEnableNinjaSfx() || IsInSfxCooldown(path))
        {
            return;
        }

        var player = ModAudio.PlaySound(
            new ModSound(path, ModAudio.SoundType.Sfx),
            volumeMult: volume,
            basePitch: pitch,
            targetNode: NRun.Instance
        );
        if (player == null || player.Stream == null)
        {
            MainFile.Logger.Warn($"NinjaAudio: failed to play '{path}'");
        }
    }

    // 循环播放音乐（可调音量、音调）
    public static void PlayMusicLooped(string path, float volume = 0.5f, float pitch = 1f)
    {
        if (!NinjaConfig.IsEnableNinjaSfx())
        {
            return;
        }

        // ModAudio 一次只保留一首 Music，并会拒绝同名音乐；先释放现有音乐播放器
        foreach (var voice in MusicVoices.ToList())
        {
            Release(voice);
        }

        if (!MusicSounds.TryGetValue(path, out var music))
        {
            music = new ModSound(path, ModAudio.SoundType.Music);
            MusicSounds[path] = music;
        }

        EnableLoop(music.GetOrLoadStream());

        var player = ModAudio.PlaySoundInRun(music, volumeMult: volume, basePitch: pitch);
        if (player == null || player.Stream == null)
        {
            MainFile.Logger.Warn($"NinjaAudio: failed to play music '{path}'");
            return;
        }

        EnsureProcessHook();
        MusicVoices.Add(
            new MusicVoice
            {
                Key = path,
                Player = player,
                StreamId = player.Stream.GetInstanceId(),
                BaseVolumeDb = player.VolumeDb,
            }
        );
    }

    private static bool IsInSfxCooldown(string path)
    {
        var now = Time.GetTicksUsec();
        if (LastSfxPlayUsec.TryGetValue(path, out var last) && now - last < SfxCooldownUsec)
        {
            return true;
        }

        LastSfxPlayUsec[path] = now;
        return false;
    }

    private static void EnableLoop(AudioStream? stream)
    {
        switch (stream)
        {
            case AudioStreamMP3 mp3:
                mp3.Loop = true;
                break;
            case AudioStreamOggVorbis ogg:
                ogg.Loop = true;
                break;
            case AudioStreamWav wav:
                wav.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
                break;
        }
    }

    // 立即停止（只作用于 PlayMusic 播放的音乐）
    public static void StopMusic(string path)
    {
        StopMusicInternal(path, 0f);
    }

    // 淡出停止（只作用于 PlayMusic 播放的音乐）
    public static void StopMusic(string path, float fadeDuration)
    {
        StopMusicInternal(path, fadeDuration);
    }

    private static void StopMusicInternal(string path, float fadeDuration)
    {
        if (!NinjaConfig.IsEnableNinjaSfx())
        {
            return;
        }

        foreach (var voice in MusicVoices.Where(v => v.Key == path).ToList())
        {
            if (fadeDuration > 0f && IsVoiceCurrent(voice) && voice.Player.Playing)
            {
                if (!voice.Fading)
                {
                    voice.BaseVolumeDb = voice.Player.VolumeDb;
                }

                voice.Fading = true;
                voice.FadeElapsed = 0f;
                voice.FadeDuration = fadeDuration;
                voice.FadeStartFactor = voice.FadeFactor;
                voice.AppliedVolumeDb = float.NaN;
            }
            else
            {
                Release(voice);
            }
        }
    }

    public static void StopAllMusic(float fadeDuration = 0f)
    {
        if (!NinjaConfig.IsEnableNinjaSfx())
        {
            return;
        }

        foreach (var key in MusicVoices.Select(v => v.Key).Distinct().ToList())
        {
            StopMusicInternal(key, fadeDuration);
        }
    }

    private static void EnsureProcessHook()
    {
        if (_tree != null && GodotObject.IsInstanceValid(_tree))
        {
            return;
        }

        _tree = Engine.GetMainLoop() as SceneTree;
        if (_tree != null)
        {
            _lastTickUsec = Time.GetTicksUsec();
            _tree.ProcessFrame += OnProcessFrame;
        }
    }

    private static void OnProcessFrame()
    {
        var now = Time.GetTicksUsec();
        var delta = _lastTickUsec == 0 ? 0f : (now - _lastTickUsec) / 1_000_000f;
        _lastTickUsec = now;

        if (MusicVoices.Count == 0)
        {
            return;
        }

        foreach (var voice in MusicVoices.ToList())
        {
            if (!IsVoiceCurrent(voice))
            {
                MusicVoices.Remove(voice);
                continue;
            }

            if (voice.Fading)
            {
                voice.FadeElapsed += delta;
                var t =
                    voice.FadeDuration <= 0f
                        ? 1f
                        : Mathf.Clamp(voice.FadeElapsed / voice.FadeDuration, 0f, 1f);
                voice.FadeFactor = voice.FadeStartFactor * (1f - t);
                if (t >= 1f)
                {
                    Release(voice);
                    continue;
                }

                ApplyFadeVolume(voice);
                continue;
            }

            if (!voice.Player.Playing)
            {
                voice.Player.Play();
            }
        }
    }

    private static void ApplyFadeVolume(MusicVoice voice)
    {
        var targetDb = voice.BaseVolumeDb + ToDb(voice.FadeFactor);
        if (Mathf.Abs(targetDb - voice.AppliedVolumeDb) <= 0.01f)
        {
            return;
        }

        voice.Player.VolumeDb = targetDb;
        voice.AppliedVolumeDb = targetDb;
    }

    private static bool IsVoiceCurrent(MusicVoice voice)
    {
        if (!GodotObject.IsInstanceValid(voice.Player) || !voice.Player.IsInsideTree())
        {
            return false;
        }

        var stream = voice.Player.Stream;
        return stream != null && stream.GetInstanceId() == voice.StreamId;
    }

    private static void Release(MusicVoice voice)
    {
        if (IsVoiceCurrent(voice))
        {
            voice.Player.Stop();
            voice.Player.GetParent()?.RemoveChildSafely(voice.Player);
        }
        MusicVoices.Remove(voice);
    }

    private static float ToDb(float volume)
    {
        return volume <= 0f ? -80f : Mathf.LinearToDb(volume);
    }
}
