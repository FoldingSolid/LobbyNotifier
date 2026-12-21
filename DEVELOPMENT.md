# LobbyNotifier development

## Building on Windows

Use the .NET 11 SDK, R.E.P.O. managed assemblies and BepInEx 5. Double-click `Build.bat` or run `.\Build.ps1` from PowerShell to build and run the tests. The script defaults to Steam's standard install and Gale's Default profile. Pass -ManagedDir and -BepCore to override those directories. Use `.\Build.bat -Offline` for local restore.

The DLL is written to `LobbyNotifier/bin/Release/netstandard2.1/`. Place a 256 × 256 `icon.png` beside `Build.bat` to generate the ZIP in the repository root. Custom sounds, game assemblies and test files are excluded.

## Multiplayer test checklist

1. Host a lobby with a second player. Check the popup opening sound on arrival and closing sound on departure.
2. Enable ShowNames and verify both names and timing. Set Leave volume to 0 and verify text still appears.
3. With LateJoinPlus, join after level generation and repeat after disconnecting. Check that level changes alone do not produce extra notifications.
4. Join as a guest and have another player connect. Compare HostOnly on and off.
5. Try a custom WAV and then an invalid path. Verify the fallback sound after restarting.
