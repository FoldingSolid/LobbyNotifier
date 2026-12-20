# LobbyNotifier

Hear R.E.P.O.’s popup opening sound when someone joins and its closing sound when someone leaves. Turn on player names for a short notification in the upper-right corner.

## Installation

Install BepInExPack and LobbyNotifier with a mod manager, or put LobbyNotifier.dll in its own folder under BepInEx/plugins. Restart the game. No additional audio files are required.

Only the host needs the plugin for host alerts. Guests who want their own alerts can install it and set HostOnly to false. Other players receive no extra network messages. Remove other join sound mods if you hear duplicate alerts.

## Configuration

Launch once to create `BepInEx/config/FoldingSolid.LobbyNotifier.cfg`. Restart after editing the file.

| Section | Setting | Default | Effect |
| --- | --- | --- | --- |
| General | Enabled | true | Master switch |
| General | HostOnly | true | Notify only while you are the Photon master client |
| General | CooldownSeconds | 0.35 | Limit repeated sounds separately for joins and leaves. Set to 0 for every event. |
| General | SuppressDuringTransitions | true | Skip alerts during detected level generation and the scene change grace period |
| General | SceneGraceSeconds | 1 | Quiet time after the active scene changes |
| Display | ShowNames | false | Display up to four recent arrivals and departures |
| Display | DurationSeconds | 3 | Time each name stays visible |
| Join or Leave | Enabled | true | Enable both sound and text for this event |
| Join or Leave | Volume | 0.8 | Set to 0 for text only, or up to 1 for full volume |
| Join or Leave | Pitch | 1 | Adjust pitch and playback speed from 0.1 to 3 |
| Join or Leave | GameSound | PopupOpen / PopupClose | Choose PopupOpen, PopupClose, Confirm, Deny, Tick, Hover, Action or Chime |
| Join or Leave | AudioFile | blank | Choose a local audio file or use automatic discovery |

## Custom sounds

Place Join.ogg and Leave.ogg beside LobbyNotifier.dll. WAV and MP3 also work. For each event the plugin looks for the event name first, then JoinAlert or LeaveAlert, trying OGG, WAV and MP3 in that order. To use a different filename, set AudioFile in the relevant section to a relative path beside the DLL or an absolute local path. A custom file overrides GameSound for that event only. If the file is missing or fails to load, the selected game sound plays. If the menu sound is unavailable, the plugin uses its generated chime. Choose Chime to use that tone directly. To restore game sounds, clear AudioFile and move any automatically detected files out of the plugin folder. Restart after changing audio files.

## Multiplayer

The plugin listens for Photon room membership changes. These can occur before an avatar appears. A leave notification does not distinguish a disconnect from a deliberate exit. Repeated sounds within the cooldown are skipped, but names can still appear. Transition suppression discards events, so turn it off if you want to hear arrivals during loading.

LateJoinPlus can handle mid-round joins independently. LobbyNotifier does not patch its code or require it. Live multiplayer compatibility still needs verification.

## Building on Windows

Use the .NET 11 SDK, R.E.P.O. managed assemblies and BepInEx 5. Double-click `Build.bat` or run `.\Build.ps1` from PowerShell to build and run the tests. The script defaults to Steam's standard install and Gale's Default profile. Pass -ManagedDir and -BepCore to override those directories. Use `.\Build.bat -Offline` for local restore.

The DLL is written to `LobbyNotifier/bin/Release/netstandard2.1/`. Place a 256 × 256 `icon.png` beside `Build.bat` to generate the ZIP in the repository root. Custom sounds, game assemblies and test files are excluded.

### Multiplayer test checklist

1. Host a lobby with a second player. Check the popup opening sound on arrival and closing sound on departure.
2. Enable ShowNames and verify both names and timing. Set Leave volume to 0 and verify text still appears.
3. With LateJoinPlus, join after level generation and repeat after disconnecting. Check that level changes alone do not produce extra notifications.
4. Join as a guest and have another player connect. Compare HostOnly on and off.
5. Try a custom WAV and then an invalid path. Verify the fallback sound after restarting.

## Background

Inspired by [Omniscye’s Join Notifier](https://thunderstore.io/c/repo/p/Omniscye/Join_Notifier/). LobbyNotifier uses its own Photon callback implementation and reads menu sounds from the running game. No game audio is bundled.
