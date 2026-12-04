# Architecture

- `Program.cs` starts one instance per Windows session and resolves the active Dota 2 window by its process name.
- `RawKeyboard.cs` receives Win32 keyboard transitions and forwards F5–F8. The application leaves input delivery to the game intact.
- `ModifierState.cs` tracks pressed keys and toggled filters independently of Windows. Releases clear physical key state even while another app has focus.
- `Overlay.cs` displays the combination on the game monitor and exposes reset and exit through the Windows tray.
- `dev/build.ps1` builds the app and runs the dependency-free state tests. GitHub Actions checks the template scripts separately from the Windows executable.

See [ADR 0001](decisions/0001-input-and-overlay.md) for the integration boundary.
