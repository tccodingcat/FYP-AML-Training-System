# M9 — home and save games

25 November 2026. The user requested a home screen, level selection, independent
manual save slots and one rolling Autosave. Autosaving never adds selectable
history entries. Only pressing SAVE GAME creates another manual snapshot.

Player: `Builds/M9/Windows/Northline-M9.exe`. Keep the complete Windows folder.
The M8 player remains available in its own folder. The M9 scene is
`Assets/Scenes/M9HomeAndSaves.unity`; rebuild with AML > M9 > Build home and save games.

## Playing

- NEW GAME starts a separate game record group at A101. If an unfinished Autosave
  exists, confirm replacement or cancel. Manual snapshots and completed records remain.
- CONTINUE AUTOSAVE resumes the latest unfinished investigation. Requests are not
  sent again; notes, findings, document links, pinned transactions, transaction links,
  viewed evidence, ledger filters, staged selections and the case surface are restored.
- HOME saves before leaving the investigation. A save failure keeps you at the desk
  with a failure message so you can retry. Normal window close and QUIT also attempt
  to save; failure prevents the normal quit. This does not protect against forced
  process termination, power loss or an unwritable disk.
- SAVE GAME creates a separate snapshot with a unique identifier each time. To name
  it, enter an optional name on Home before pressing SAVE GAME. In-game SAVE GAME
  also works, using the current name or case title. Select any entry and LOAD SELECTED.
  Five visible rows per page do not limit the number of manual saves.
- Loading a manual snapshot replaces the rolling Autosave after confirmation. The
  manual snapshot stays unchanged. Old snapshots of an already submitted attempt
  open its final record read-only; they cannot overwrite a completed result.
- A101, practice P301 and practice P401 are the three files currently playable in this
  desk. Each successive file unlocks after a durable completion in the same game.
  NEW GAME resets that game's progression. The earlier prototype's network Level 2
  is not included in this scene.
- Home's RECORDS button opens assessment history. Switch THIS GAME / ALL GAMES
  to review earlier game groups without merging their progress. The history remains
  filtered to the current participant and case; exports include all retained groups.

Autosave checks for changes every second and shortly after important actions.
Returning Home, focus loss, pausing, completion and normal quit flush immediately.
Unchanged state is not rewritten. Completing an investigation saves its assessment
under Records, then removes that attempt's unfinished Autosave. Manual snapshots
remain selectable. Records history groups results by participant, game and case;
CSV exports include GameId and retain older groups and older build records.

## Local files

M9 normally uses `%USERPROFILE%/AppData/LocalLow/FYP/Northline AML Trainer/`:

- `Saves/p-<encoded participant code>/autosave.json`: the single rolling slot for that player.
- `Saves/p-<encoded participant code>/<unique ID>.json`: explicit manual snapshots.
- `Attempts/<attempt ID>.json`: completed assessments, separate from save games.
- `Exports/`: exported CSV and JSON assessment records.

The encoded folder distinguishes player codes even when they differ only in case
on Windows and supports otherwise reserved Windows directory names. It is not
encryption or account authentication. One fixed `.bak` recovery copy per entry is
overwritten; backups do not appear as extra save slots. If the primary file is
unreadable, a valid backup is recovered with a notice. Unsupported case/rule
versions are rejected without replacing the active investigation.

## Verification

- Unity 6000.3.27f1 Windows x64 build: succeeded, 0 errors and 0 warnings.
- Core suite: 66 passed, 0 failed.
- Final standalone runs at 1366x768 and 1920x1080 each pass 292 workflow checks
  and 198 fresh-process reload checks, with 63 virtual pointer clicks per resolution.
  Combined: 980 checks and 126 clicks, all processes exit 0.
- Fresh screenshots reviewed for the home menu, manual pagination, completed-file
  state, all-game records and resumed investigation. Visual review caught and fixed
  a save-row/pager overlap and a reading-header button overlap; geometric checks
  now cover those controls. No runtime exceptions were logged in the final runs.

Core tests cover deep resume snapshots, deliberate versus absent action, request
history, pins and transaction links, single-slot Autosave, independent manual entries,
corrupt-primary recovery, failed writes, invalid versions/references, completed-record
reconciliation, clearing only the correct Autosave and participant-code case isolation.

The opt-in player harness `Tests/RunM9.ps1` uses isolated generated fixture folders;
it does not touch user saves. It sends virtual pointer events through the player's
Input System UI module and types through TMP input handling. It covers Home, Guide,
manual selection/pagination, replacement cancellation, automatic saving, failed-save
retry, completion, level progression, independent new games and fresh-process resume.
Fresh-process verification deliberately corrupts its own primary Autosave to check
backup recovery. These checks do not certify physical mouse/keyboard handling or a
second Windows machine. Scoring content remains version M8.0.
