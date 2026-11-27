# M10 — manage save entries

User request: right-click a save to delete it, click at the end of its title to
rename it, and remove Continue Autosave because Autosave can use Load Selected.

Player: `Builds/M10/Windows/Northline-M10.exe`. Scene:
`Assets/Scenes/M10SaveManagement.unity`. Build with AML > M10 > Build save management.
This uses the same save format and data folder as M9. M9's player remains available.

## Controls

- Select any save, including AUTOSAVE, then LOAD SELECTED. There is no separate
  Continue Autosave control in M10.
- Click EDIT immediately after a save's title to edit that title in place. Enter
  keeps it; Escape or clicking away cancels. Titles require 1-64 characters on a
  single line. Renaming preserves the save's identity, progress and timestamp;
  it does not create another slot or change the completed investigation record.
- Right-click a save row, choose DELETE SAVE and confirm, or cancel. Deletion
  removes that entry and its fixed backup, so it cannot reappear from recovery on
  restart. Other saves and completed assessment records are retained.
- If the active investigation's Autosave is deleted while on Home, it stays deleted
  while Home is open, including normal quit. Returning to the desk starts the single
  rolling Autosave again. The delete confirmation explains this behaviour.

## Validation

- Unity 6000.3.27f1 Windows x64 build: succeeded, 0 errors and 0 warnings.
- Core suite: 69 passed, 0 failed.
- At both 1366x768 and 1920x1080: 488 workflow checks and 211 fresh-process
  reload checks per resolution. Combined: 1,398 checks and 180 virtual pointer
  clicks, all processes exit 0. No runtime exceptions logged in the final runs.
- Reviewed fresh captures of inline rename, the context menu, delete confirmation,
  paginated saves and the resumed investigation at both resolutions. Titles and
  actions fit their rows; Continue Autosave is absent.

Core tests cover metadata-only rename, preserved timestamps and snapshots, invalid
names and paths, rename failure, isolated deletion and removal of recovery copies.
The standalone harness extends the M9 workflow with pointer-driven right-clicks,
inline typing and Enter/Escape, deletion cancellation/confirmation, Autosave deletion
and resumption, and fresh-process persistence of rename/deletion. Test data lives in
unique generated fixtures; user saves are not modified.

The tests use virtual input through Unity's Input System UI module and TMP's
character event handling. Physical device acceptance and a second Windows machine
remain separate checks. No packages or grading rules change.
