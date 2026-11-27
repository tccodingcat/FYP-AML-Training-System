# M7 investigation usability — verified Windows build

25 November 2026. User authorized continuing the improvements proposed after
reviewing M6. No proposal edits or changes to case facts, scoring, or scenario IDs.
M7 reuses the M6 scenario IDs so previously saved completions remain recognized.

## Implemented

- M7's transaction page replaces the two fixed amount thresholds with minimum
  and maximum HKD input fields. Blank endpoints are unbounded; bounds are inclusive.
  Enter or leaving a field applies the range. Group separators and cents are accepted.
  Negative, nonnumeric, reversed, nonfinite and sub-cent amounts show a validation
  message while retaining the last valid filter results. Clear Filters resets both.
- Flow and Channel dropdowns fit up to eight complete rows and use a contrasting
  scrollbar. Channels still come from the current case: the main file has eight
  choices, while each practice file has All channels and Transfer.
- Reopening the computer retains its last page. Transaction selection, filters
  and scroll remain in the same attempt. A new attempt starts at the brief.
- Sequential file unlocking now uses successfully persisted completion records.
  A failed save leaves the next file locked; successful Retry Save refreshes
  the next-file button and the save-status text immediately.
- Earlier milestone scenes retain their original amount dropdown controls.

## Verification actually performed

- Baseline core suite: 46 passed, 0 failed.
- Updated core suite: 50 passed, 0 failed. Added range parsing, inclusive combined
  filtering, and failed-save/retry/reload progression coverage.
- Actual Unity 6000.3.27f1 Windows x64 build: succeeded, 0 errors, 0 warnings.
  Player: `Builds/M7/Windows/Northline-M7.exe`.
- Core harness's full compile can emit the existing CS7022 warning about the
  M6Cases.Main method alongside the test program's top-level entry point.
- Final standalone tests: 1,309 checks and 134 virtual pointer clicks passed at
  each of 1366×768 and 1920×1080. Both fresh-player reload checks passed with four
  attempts, scores, evidence links and request snapshots after corrupt-primary
  recovery. Unique fixtures under `Temp/M7-tests` isolate these tests from user data.
- Pointer events and Enter-key submission use the player's Input System module.
  TMP text characters use its public `ProcessEvent` handler because TMP consumes
  legacy character events rather than the synthetic Keyboard text callback.
  This does not establish physical OS keyboard acceptance; that remains a user test.
- The tests cover all eight main-file channel choices, inclusive custom ranges,
  reversed-range validation, clear/reset, preserved page/entry/scroll, failed-save
  progression locks, successful retry unlocks, practice transitions and replay.
- Hidden player windows initially produced black captures despite passing state
  checks. The playtest runner now opens a normal interactive game window and each
  capture asserts non-black rendered content. Those final runs passed.
- Fresh screenshots were inspected at both resolutions. An initial visual pass
  found touching Amount/Channel headings; M7 now adds a gap. The final pass confirmed
  separate headings, eight fully visible dropdown choices, readable range validation,
  and the save-failure/next-file states. Dropdown captures wait for the fade to finish.

## Earlier build blocker — resolved for this release

The pinned Unity 6000.3.27f1 batch build was attempted. Startup reported
`attempt to write a readonly database`; the Package Manager then failed to
connect to `Upm-28996` after 30 seconds and the Editor exited with code 1.
After the user activated the license and approved execution outside the restricted
sandbox, the normal build and standalone tests succeeded. The final release uses
normal Package Manager startup, without `-noUpm`.

Final build log: `Temp/M7-build-final.log`. Runtime logs: `Temp/M7-tests`.
Evidence: `Docs/TestEvidence/M7-1366` and `Docs/TestEvidence/M7-1920`.

## Reproduce and playtest

1. Open this project with Unity 6000.3.27f1, allow import to complete, then use
   **AML > M7 > Build improved investigation desk**. This creates a separate
   scene and writes `Builds/M7/Windows/Northline-M7.exe`.
2. Run `Tests/RunM7.ps1` in PowerShell. It runs the standalone integration checks
   at 1366×768 and 1920×1080, then verifies JSON backup recovery in unique fixtures.
3. Open `Builds/M7/Windows/Northline-M7.exe` for physical mouse/keyboard playtesting.
   Keep the whole Windows folder together, including the `_Data` folder and DLLs.
   Test real typing/paste, Enter and clicking away, switching desk objects, and replay.

Restore point for modified existing scripts/tests: `Temp/restore/M7-before`.
New files added: `Assets/Scripts/Core/LedgerAmountRange.cs`,
`Assets/Editor/M7ProjectSetup.cs`, `Tests/RunM7.ps1`, and this note.

UI references consulted: the installed uGUI package's UIBasicLayout,
class-RectTransform, script-Dropdown and script-InputField documentation.
