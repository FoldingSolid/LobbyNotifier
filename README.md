# LobbyNotifier

Hear R.E.P.O.’s popup opening sound when someone joins and its closing sound when someone leaves. Enable `ShowNames` for brief notifications in the upper-right corner. Names use the health and stamina font when the HUD is available and the lobby or chat font otherwise. Yellow “joined” and red “left” labels stay visible even when a long name is shortened.

## Installation

Install BepInExPack and LobbyNotifier with a mod manager, or put LobbyNotifier.dll in its own folder under BepInEx/plugins. Restart the game. No additional audio files are required.

Only the host needs the plugin for host alerts. Guests who want their own alerts can install it and set HostOnly to false. Other players receive no extra network messages. Remove other join sound mods if you hear duplicate alerts.

## Configuration

Launch once to create `BepInEx/config/FoldingSolid.LobbyNotifier.cfg`. Restart after editing the file.

| Section       | Setting                   | Default                | Effect                                                                           |
| ------------- | ------------------------- | ---------------------- | -------------------------------------------------------------------------------- |
| General       | Enabled                   | true                   | Master switch                                                                    |
| General       | HostOnly                  | true                   | Notify only while you are the Photon master client                               |
| General       | CooldownSeconds           | 0.35                   | Limit repeated sounds separately for joins and leaves. Set to 0 for every event. |
| General       | SuppressDuringTransitions | true                   | Skip alerts during detected level generation and the scene change grace period   |
| General       | SceneGraceSeconds         | 1                      | Quiet time after the active scene changes                                        |
| Display       | ShowNames                 | false                  | Display up to four recent arrivals and departures                                |
| Display       | DurationSeconds           | 3                      | Time each name stays visible                                                     |
| Join or Leave | Enabled                   | true                   | Enable both sound and text for this event                                        |
| Join or Leave | Volume                    | 0.8                    | Set to 0 for text only, or up to 1 for full volume                               |
| Join or Leave | Pitch                     | 1                      | Adjust pitch and playback speed from 0.1 to 3                                    |
| Join or Leave | GameSound                 | PopupOpen / PopupClose | Choose PopupOpen, PopupClose, Confirm, Deny, Tick, Hover, Action or Chime        |
| Join or Leave | AudioFile                 | blank                  | Choose a local audio file or use automatic discovery                             |

## Custom sounds

Place Join.ogg and Leave.ogg beside LobbyNotifier.dll. WAV and MP3 also work. For each event the plugin looks for the event name first, then JoinAlert or LeaveAlert, trying OGG, WAV and MP3 in that order. To use a different filename, set AudioFile in the relevant section to a relative path beside the DLL or an absolute local path. A custom file overrides GameSound for that event only. If the file is missing or fails to load, the selected game sound plays. If the menu sound is unavailable, the plugin uses its generated chime. Choose Chime to use that tone directly. To restore game sounds, clear AudioFile and move any automatically detected files out of the plugin folder. Restart after changing audio files.

## Multiplayer

The plugin listens for Photon room membership changes. These can occur before an avatar appears. A leave notification does not distinguish a disconnect from a deliberate exit. Repeated sounds within the cooldown are skipped, but names can still appear. Transition suppression discards events, so turn it off if you want to hear arrivals during loading.

LateJoinPlus can handle mid-round joins independently. LobbyNotifier does not patch its code or require it. Live multiplayer compatibility still needs verification.
