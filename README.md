# Dota 2 Utils

A small Windows overlay for the four Dota 2 unit-targeting modifiers. It highlights active filters and names the resulting target group while Dota 2 is in the foreground. For example, `F5 + F7` displays **Вражеские герои** (enemy heroes).

## Run

1. Set Dota 2 to windowed mode. If a borderless window fills the monitor and the panel disappears after Alt+Tab, choose a windowed resolution below the monitor resolution.
2. Under **Hotkeys → Modifier Keys**, enable **Toggle Keys** and match these bindings.

   | Key | Filter |
   | --- | --- |
   | F5 | Enemy units only |
   | F6 | Allied units only |
   | F7 | Heroes only |
   | F8 | Non-hero units only |

3. Start with all four filters off in Dota 2. Build and run from Windows PowerShell.

   ```powershell
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\dev\build.ps1
   .\build\Dota2Utils.exe
   ```

The overlay starts centered below the Dota 2 scoreboard. Right-click the Dota 2 icon in the Windows tray and choose **Настроить положение и масштаб**. Drag the panel, use **−** or **+** to change its scale, then click **Готово** to save both settings. The tray menu also provides **Считать все фильтры выключенными** to reset the displayed state once you have turned off the filters in Dota, and **Выход** to quit.

The panel returns automatically when Dota regains focus. To redraw manually, choose **Перерисовать панель** in the tray and focus Dota again. The command preserves the tracked filter combination. In testing, full-monitor borderless Dota hid the panel even when Windows reported it above the game. A smaller windowed Dota displayed the panel again after switching apps.

The display follows Windows keyboard events. It assumes that Dota processes those keys as bound, that each filter toggles independently, and that all filters begin off when the utility starts or attaches to a new game process. Chat, menus, remapped bindings, and other occasions when the game ignores a key can put the display out of sync. The tray reset affects only the utility. Exclusive fullscreen can obscure a desktop overlay.

The overlay combines the team and unit-type restrictions. When the tracked combination includes both F5 and F6 or both F7 and F8, the overlay shows **Конфликт фильтров юнитов** (unit filter conflict). The game behavior for these pairs is unverified.

## Items

- **Ground items.** A player demonstration shows the non-hero filter in hold mode letting a right-click reach a dropped item underneath a hero. A unit filter conflict does not establish whether clicking or picking up a particular item will work. [Gameplay demonstration](https://www.reddit.com/r/learndota2/comments/1vdg9um/how_to_dota_2_aegis_steal_dota_labs_setting/)
- **Runes.** Dota uses different orders for picking up a rune and picking up a dropped item. Check rune behavior independently. [Dota 2 order definitions](https://github.com/SteamTracking/GameTracking-Dota2/blob/master/Protobufs/dota_commonmessages.proto)
- **Inventory items.** For an item that targets a unit, the target must satisfy the item's own rules as well as any filter applied to that click. For point-targeted and no-target items, the overlay cannot determine cast availability from the tracked unit filters. [Dota 2 order definitions](https://github.com/SteamTracking/GameTracking-Dota2/blob/master/Protobufs/dota_commonmessages.proto)

## Development

Use 64-bit Windows, Windows PowerShell 5.1, and .NET Framework 4.x. The build uses the included C# compiler and WinForms. Git, Bash and Python 3.9+ support the repository hooks and template checks.

[Project plan](docs/project-plan.md) · [Architecture](docs/architecture.md) · [Verification](docs/testing.md) · [Contributing](CONTRIBUTING.md) · [CI](.github/workflows/ci.yml) · [Pull request template](.github/pull_request_template.md)

The development scaffold comes from [osmawx/Template](https://github.com/osmawx/Template).
