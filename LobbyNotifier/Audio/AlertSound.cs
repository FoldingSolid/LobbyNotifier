using System;
using System.Collections;
using System.IO;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.Networking;
using GameSound = LobbyNotifier.Configuration.GameSound;

namespace LobbyNotifier.Audio;

internal sealed class AlertSound : IDisposable
{
    private readonly AudioSource source;
    private readonly Configuration.Cue cue;
    private readonly string stem;
    private readonly AudioClip fallback;
    private AudioClip custom;

    public AlertSound(GameObject host, Configuration.Cue cue, bool join)
    {
        this.cue = cue;
        stem = join ? "Join" : "Leave";
        source = host.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        var samples = Sounds.Chime(join);
        fallback = AudioClip.Create(stem, samples.Length, 1, Sounds.Rate, false);
        fallback.SetData(samples, 0);
    }

    public IEnumerator Load(string folder, ManualLogSource log)
    {
        UnityWebRequest request;
        try
        {
            var path = Sounds.Find(folder, stem, cue.File.Value);
            if (path == null) yield break;
            var format = Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".ogg" => AudioType.OGGVORBIS,
                ".wav" => AudioType.WAV,
                _ => AudioType.MPEG
            };
            request = UnityWebRequestMultimedia.GetAudioClip(new Uri(path).AbsoluteUri, format);
        }
        catch (Exception error)
        {
            log.LogWarning($"{stem} using {cue.Effect.Value}. {error.Message}");
            yield break;
        }
        using (request)
        {
            yield return request.SendWebRequest();
            try
            {
                if (request.result != UnityWebRequest.Result.Success) throw new IOException(request.error);
                var clip = DownloadHandlerAudioClip.GetContent(request);
                if (!clip || clip.samples == 0 || clip.loadState == AudioDataLoadState.Failed)
                    throw new IOException("Could not decode the clip.");
                custom = clip;
                log.LogInfo($"Loaded custom {stem} sound.");
            }
            catch (Exception error) { log.LogWarning($"{stem} using {cue.Effect.Value}. {error.Message}"); }
        }
    }

    // Borrow the current scene's clip without playing or modifying the menu itself.
    private AudioClip MenuClip()
    {
        var menu = MenuManager.instance;
        if (!menu) return null;
        Sound effect = cue.Effect.Value switch
        {
            GameSound.PopupOpen => menu.soundWindowPopUp,
            GameSound.PopupClose => menu.soundWindowPopUpClose,
            GameSound.Confirm => menu.soundConfirm,
            GameSound.Deny => menu.soundDeny,
            GameSound.Tick => menu.soundTick,
            GameSound.Hover => menu.soundHover,
            GameSound.Action => menu.soundAction,
            _ => null
        };
        if (effect?.Sounds != null)
            foreach (var clip in effect.Sounds)
                if (clip && clip.loadState != AudioDataLoadState.Failed) return clip;
        return null;
    }

    public void Play()
    {
        var clip = custom && custom.loadState != AudioDataLoadState.Failed ? custom : MenuClip();
        var mixer = AudioManager.instance;
        source.outputAudioMixerGroup = mixer ? mixer.SoundMasterGroup : null;
        source.volume = cue.Volume.Value;
        source.pitch = cue.Pitch.Value;
        source.Stop();
        source.PlayOneShot(clip ? clip : fallback);
    }

    public void Dispose()
    {
        if (source)
        {
            source.Stop();
            UnityEngine.Object.Destroy(source);
        }
        if (custom) UnityEngine.Object.Destroy(custom);
        if (fallback) UnityEngine.Object.Destroy(fallback);
    }
}
