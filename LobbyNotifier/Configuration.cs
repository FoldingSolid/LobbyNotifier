using BepInEx.Configuration;

namespace LobbyNotifier;

internal sealed class Configuration
{
    public readonly ConfigEntry<bool> Enabled, HostOnly, Suppress, Show;
    public readonly ConfigEntry<float> Cooldown, Duration, Grace;
    public readonly Cue Join, Leave;

    public Configuration(ConfigFile file)
    {
        Enabled = file.Bind("General", "Enabled", true, "Enable notifications on this computer.");
        HostOnly = file.Bind("General", "HostOnly", true, "Only notify the Photon master client.");
        Suppress = file.Bind("General", "SuppressDuringTransitions", true, "Ignore room events during level generation and scene changes.");
        Grace = Number(file, "General", "SceneGraceSeconds", 1, 0, 15, "Quiet period following a scene change.");
        Cooldown = Number(file, "General", "CooldownSeconds", 0.35f, 0, 10, "Minimum interval between sounds of the same kind.");
        Show = file.Bind("Display", "ShowNames", false, "Show player names in a local overlay.");
        Duration = Number(file, "Display", "DurationSeconds", 3, 0.5f, 15, "Time to display each notification.");
        Join = new Cue(file, "Join");
        Leave = new Cue(file, "Leave");
    }

    private static ConfigEntry<float> Number(ConfigFile file, string group, string key, float value,
        float min, float max, string description) =>
        file.Bind(group, key, value, new ConfigDescription(description, new AcceptableValueRange<float>(min, max)));

    internal enum GameSound { PopupOpen, PopupClose, Confirm, Deny, Tick, Hover, Action, Chime }

    internal sealed class Cue
    {
        public readonly ConfigEntry<bool> Enabled;
        public readonly ConfigEntry<string> File;
        public readonly ConfigEntry<GameSound> Effect;
        public readonly ConfigEntry<float> Volume, Pitch;

        public Cue(ConfigFile file, string group)
        {
            Enabled = file.Bind(group, "Enabled", true, "Enable this event, including its overlay.");
            Effect = file.Bind(group, "GameSound", group == "Join" ? GameSound.PopupOpen : GameSound.PopupClose,
                "Sound when no custom file loads. Chime selects the generated tone.");
            File = file.Bind(group, "AudioFile", "", $"Custom file overrides GameSound. Leave blank to discover {group} or {group}Alert (.ogg, .wav, .mp3) beside the DLL. Restart after changing.");
            Volume = Number(file, group, "Volume", 0.8f, 0, 1, "Zero mutes this sound.");
            Pitch = Number(file, group, "Pitch", 1, 0.1f, 3, "Playback speed and pitch.");
        }
    }
}
