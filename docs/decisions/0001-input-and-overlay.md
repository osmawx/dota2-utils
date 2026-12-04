# Use Windows keyboard events and a desktop overlay

**Status** Accepted

Dota 2's configured targeting modifiers are the source of truth. The first release estimates their state from F5–F8 transitions delivered by Windows Raw Input. The app draws a separate non-activating window and leaves input delivery to the focused application intact.

Ordered key events retain short taps and let the tracker reject repeats. This approach needs no game files or private game interfaces. It cannot tell whether Dota consumed a given transition. The app starts from all filters off and lets the user align its display from the tray after turning all filters off in-game.
