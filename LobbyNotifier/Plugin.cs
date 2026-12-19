using System.Collections.Generic;
using System.IO;
using BepInEx;
using LobbyNotifier.Audio;
using LobbyNotifier.Networking;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LobbyNotifier;

[BepInPlugin(PluginInfo.Id, PluginInfo.Name, PluginInfo.Version)]
public sealed class Plugin : BaseUnityPlugin
{
    private readonly List<(string Text, double Until)> messages = new();
    private AlertPolicy policy = new();
    private RoomEvents events;
    private bool started;
    private Configuration settings;
    private AlertSound join, leave;
    private double quietUntil;
    private GUIStyle style;

    private void Awake()
    {
        settings = new Configuration(Config);
        events = new RoomEvents(Notify);
        join = new AlertSound(gameObject, settings.Join, true);
        leave = new AlertSound(gameObject, settings.Leave, false);
    }

    private void Start()
    {
        started = true;
        Subscribe();
        string folder = Path.GetDirectoryName(Info.Location);
        StartCoroutine(join.Load(folder, Logger));
        StartCoroutine(leave.Load(folder, Logger));
        Logger.LogInfo("LobbyNotifier ready.");
    }

    private void OnEnable()
    {
        if (started) Subscribe();
    }

    private void Subscribe()
    {
        PhotonNetwork.AddCallbackTarget(events);
        SceneManager.activeSceneChanged += SceneChanged;
    }

    private void OnDisable()
    {
        if (!started) return;
        SceneManager.activeSceneChanged -= SceneChanged;
        PhotonNetwork.RemoveCallbackTarget(events);
        messages.Clear();
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
        join?.Dispose();
        leave?.Dispose();
    }

    private void SceneChanged(Scene previous, Scene current)
    {
        messages.Clear();
        policy = new AlertPolicy();
        quietUntil = Time.realtimeSinceStartupAsDouble + settings.Grace.Value;
    }

    private void Notify(Player player, bool entered)
    {
        var cue = entered ? settings.Join : settings.Leave;
        if (!settings.Enabled.Value || !cue.Enabled.Value || player == null || !PhotonNetwork.InRoom) return;
        double now = Time.realtimeSinceStartupAsDouble;
        bool lobby = RunManager.instance && (SemiFunc.RunIsLobbyMenu() || SemiFunc.RunIsLobby());
        bool loading = now < quietUntil || (!lobby && LevelGenerator.Instance && !SemiFunc.LevelGenDone());
        if (!AlertPolicy.Accept(player.IsLocal, PhotonNetwork.IsMasterClient, settings.HostOnly.Value,
            settings.Suppress.Value, loading)) return;

        if (settings.Show.Value)
        {
            if (messages.Count >= 4) messages.RemoveAt(0);
            messages.Add((AlertPolicy.Label(player.NickName, entered), now + settings.Duration.Value));
        }
        if (cue.Volume.Value > 0 && policy.CanPlay(entered, now, settings.Cooldown.Value))
            (entered ? join : leave).Play();
    }

    private void OnGUI()
    {
        if (messages.Count == 0 || Event.current.type != EventType.Repaint) return;
        if (!settings.Enabled.Value || !settings.Show.Value || !PhotonNetwork.InRoom)
        {
            messages.Clear();
            return;
        }
        style ??= new GUIStyle(GUI.skin.box) { richText = false, alignment = TextAnchor.MiddleCenter,
            clipping = TextClipping.Clip, wordWrap = false };
        style.fontSize = Mathf.Clamp(Screen.height / 54, 14, 32);
        float width = Mathf.Min(Screen.width - 24, style.fontSize * 26);
        float height = style.fontSize * 2;
        double now = Time.realtimeSinceStartupAsDouble;
        for (int i = messages.Count - 1; i >= 0; i--)
            if (now >= messages[i].Until) messages.RemoveAt(i);
        for (int i = 0; i < messages.Count; i++)
            GUI.Label(new Rect(Screen.width - width - 12, 12 + i * (height + 4), width, height), messages[i].Text, style);
    }
}
