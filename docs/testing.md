# Verification

On 64-bit Windows, run the build and state tests from the project root.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\dev\build.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\dev\build.ps1 -Test
```

With Git, Bash and Python on PATH, run `bash dev/check.sh`. GitHub Actions runs the template checks on Linux and the build and state tests on Windows.

## Dota 2 lobby

1. Use the README bindings and toggle mode. Start with all filters off. Start the application, then focus a borderless Dota 2 window. Check that the overlay appears on the game monitor and that clicks reach the game.
2. Tap F5 and F7. Check that both rows highlight and that the overlay shows **Вражеские герои** above `F5 + F7`. Check that F6 + F8 displays **Союзные существа, кроме героев**. Hold a key to verify that typematic repeat produces one toggle. Verify that the overlay flags F5 + F6 and F7 + F8 as conflicting tracked combinations.
3. Alt+Tab, tap F5 in another app, and return. Check that the overlay was hidden and the previous combination was preserved.
4. Turn off any active filters in-game. Reset the tracker from its tray menu and confirm that the overlay returns to the all-off state.
5. Restart Dota 2, then close the utility from the tray. Check that the new game process starts with an all-off display and that quitting removes the overlay.
6. With default settings, check that the panel is centered below the scoreboard. Open **Настроить положение и масштаб** from the Dota icon in the tray, drag the panel, and change its scale. Click **Готово**, confirm that clicks reach the game again, then restart the utility and check that the placement and scale persist.
7. With F5 and F7 active, minimize and restore Dota 2. Wait a few seconds and confirm that the panel stays above the game with both modifiers highlighted. Repeat after selecting **Перерисовать панель** in the tray while Dota is minimized. Press F5 once more and confirm that F7 remains highlighted.

## Item interactions

In a demo or private lobby, drop an item near a hero with an inventory slot free. Compare no filters, F8 alone, F7 alone, F5 + F6, and F7 + F8. For each combination, record separately whether a left-click selects the item and whether a right-click actually picks it up. Repeat with a rune, and test a unit-targeted inventory item separately.
