# Portfolio verification

Last check: November 23, 2026, on the Windows 11 machine this project is built on.

Verified, with the Windows player of 23/11 (`D:/Build/justiceiro-ajustes-2026-11-23`):

- The project imports and compiles in the editor recorded in
  `ProjectSettings/ProjectVersion.txt` (a batch open exits with 0 errors).
- The player opens on the main menu; `Space` loads the procedurally built arena
  with the HUD (`VIDA 100`, `BAIXADOS 0`, `NA AREA 9`).
- `A` in the menu opens the settings screen; `[` / `]` change the mouse
  sensitivity and `-` / `=` the master volume, and the values are read back from
  `PlayerPrefs` after a restart.

Not verified: a full arena run, combat against enemies through the waves, the
boss, and a recorded playthrough or clip. No frame-time or performance number
was measured — the generation table in the README is a CPU pass only.

These checks describe the work actually performed, not a claim of production
readiness.
