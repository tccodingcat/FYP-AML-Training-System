# M11 — Home, save slots, Records and S1 Settings

Owner-approved scope, 28 November 2026. Branch `codex/m11-home-slots`, based on M10 commit `8709260`. No push or merge is authorized. See `M11-phase0-audit.md`, the unchanged reference copy `M11-spec-reviewed.md`, and `M11-phase-results.md` for evidence and remaining acceptance.

## Approved decisions

- Direction B: modern rounded game UI, using warm paper, ink and teal alongside the existing low-poly desk. No new font/package dependencies or environmental loops.
- Home has exactly four primary entries: New Game, Load Game (n/8), Records, Settings. Quit and participant code remain secondary controls. There is no separate Continue Autosave button or M11 rename UI.
- Eight visible slots: one rolling Autosave and seven manual checkpoints. Save uses the lowest empty manual slot. When all seven are occupied, show SAVE SLOTS FULL, relabel the desk/footer save actions OVERWRITE SAVE, choose a manual slot, then explicitly confirm replacement. M11 never creates an eighth manual checkpoint; Autosave and legacy overflow entries are never overwrite targets. The owner reconfirmed this cap and requested the simpler overwrite-only full-state flow during implementation.
- Older Saves is a visible, separate, pageable entrance for more than seven legacy manual checkpoints. It supports load and confirmed deletion; browsing never silently deletes or rewrites these files.
- Settings S1 was explicitly selected by the owner: Reduce Motion (default off), Windowed/Fullscreen (default windowed). Display switching remains a physical acceptance item; automation never changes fullscreen mode.

## Implementation map

| Layer | Files / responsibility |
| --- | --- |
| Existing persistence | `Core/GameSaveStore.cs`: only adds `SaveManualAtId`; M9/M10 methods keep their original bodies. `GameSave.cs` and `LocalStorage.cs` are unchanged. |
| Slot model | `Core/SaveSlots.cs`: deterministic projection, index read/write, explicit operations, expected-target revision checks, separate checkpoint/index failure results. |
| Settings model | `Core/AppSettings.cs`: lazy device-level JSON store and launch-display argument precedence. |
| Compatibility adapter | `Unity/M9HomeMenu.cs`: nullable `Modern` hook, capture/load/delete/refresh adapters, Escape consumption, M11 message routing. Null retains the earlier scene path. |
| M11 Home / operations | `Unity/M11HomeShell.cs`, `M11SlotPanel.cs`, `M11SaveSlotCard.cs`: navigation, selection, overflow, context menu, overwrite/delete dialogs and toast. |
| Records | `Unity/M11HomeRecords.cs`; small additive `TrainingRecordBook` read/export APIs. No case is started/restored to browse history. |
| Settings UI | `Unity/M11SettingsPanel.cs`: applies/persists S1 settings; launch `-screen-width`, `-screen-height` or `-screen-fullscreen` overrides saved startup display mode. |
| Motion / theme | `Unity/M11Timeline.cs`, `M11Motion.cs`, `M11ButtonHover.cs`, `M11Theme.cs`; `Assets/UI/M11/RoundedPaper.png` is a generated 9-slice sprite with Single/FullRect/uncompressed import settings. |
| Scene / build | `Editor/M11ProjectSetup.cs` forks the saved M10 scene into `Scenes/M11HomeAndSlots.unity`, then builds `Builds/M11/Windows/Northline-M11.exe`. `BuildSaved` rebuilds the saved M11 scene. Neither invokes the M10 scene regenerator. |
| Verification | `Tests/M11Tests.cs`, `Tests/RunM11.ps1`, `Unity/M11Diagnostics.cs`; baseline helpers `Tests/RunM11Phase0.ps1`, `Editor/M11Phase0Verification.cs`, `Tests/M11Phase0Checks.*`. |

## Data contracts and operation semantics

Unity remains **6000.3.27f1**, Windows x64. `GameSave.Format` stays **1**; authored scenario and rule versions stay **M8.0**. Enum order, existing serialized fields, grading and completed results are unchanged. M10 and M11 standalone builds share product/company identity and therefore the existing data root. The Editor retains its earlier product identity; compare like-for-like player launches when checking data locations.

M11 adds a sibling sidecar, never an extra checkpoint in `Saves/`:

```text
DataRoot/
  Saves/p-<exact UTF-8 hex participant>/<SaveId>.json[.bak]
  Attempts/<AttemptId>.json[.bak]
  SaveSlots/p-<exact UTF-8 hex participant>.json[.bak]
  settings.json
  Exports/...
```

Index JSON has `Format: 1` and `Assignments: [{Slot: 1..7, SaveId: "..."}]`. Valid mappings win. Remaining checkpoints sort by UTC update time descending, then SaveId ordinal; fill the lowest empty slots and retain the remainder in Older Saves. Stale/invalid assignments are ignored in memory. Corrupt primary indexes may be read from backup without repairing files. Persist only after a successful explicit save/delete/overwrite. Healthy browsing creates neither index nor settings files. Existing save/record recovery writes are inherited and tested separately from healthy read-only checks.

New checkpoints use names Save 1–7. Legacy names remain unchanged and are shown on a secondary line with an explicit ASCII `...` abbreviation. Confirmed overwrite retains the selected SaveId and canonicalizes that checkpoint's name. Confirmation captures the participant and exact serialized target revision; a changed/deleted/backfilled target is rejected instead of silently replacing another checkpoint. This is optimistic protection, not a claim of transactional coordination between simultaneously writing M9/M10 players.

`ManualSlotService.Save` rescans actual disk state after I/O failure. Failure before publication reports failure and retains a recoverable checkpoint. If the new primary is already durable but cleanup fails, it reports saved data with a warning. Index-write failure also remains a warning separate from checkpoint durability. Deletion removes the checkpoint/recovery copies using the established store API; a partially failed deletion is rescanned. Do not claim arbitrary filesystem failure is atomic.

Records default to **All Games / All Cases** for the selected participant, including Earlier records without GameId. Display the stored Evidence/Findings/Decision/Links scores, original versions and saved feedback; scroll to read longer details. CSV/JSON export delegates to the existing RecordBook/LocalStorage path, without recalculation. There is no fifth transaction score. M11 hides the desk Records tab. A failed completed-result save has a reachable RETRY RESULT SAVE button directly in Feedback, retaining the existing durability/unlock gate. A legacy unfinished checkpoint whose saved view is the removed desk Records page goes to Home Records after restoring its investigation; the desk brief is retained as its resumable investigation view.

Motion uses an unscaled, clock-independent timeline: panel open 240ms/close 180ms, first Home 220ms with four 50ms-staggered buttons, cards 180ms/30ms stagger, selection/context 150ms, dialog 200ms at scale .96→1, replacement card fade 200ms, toast 200ms + 1.8s + 200ms. Returning Home fades while the previous panel closes. `M11Motion.IsAnimating` covers UI/card/dialog transitions; toast dwell and hover do not block interaction. Parent panels enable interaction within 240ms, even while card fades finish. Rapid navigation finishes/cancels prior tracks and restores authored poses. Reduce Motion switches panel states immediately, removes slide/scale/hover displacement, and limits toast alpha fades to 100ms. No LayoutGroup children are repositioned.

## Reproduce verification

Use an isolated checkout and generated fixtures. Never point diagnostic runs at real participant data. The runner creates unique roots under `Temp/M11-tests/player`, passes the existing guarded diagnostic flags plus `--record-test-root`, and checks new result timestamps. Ordinary game launches continue using the real existing data root.

```powershell
# Set TEMP/TMP to this checkout's Temp/M11-tests/core-fixtures first.
dotnet run --project AMLInvestigation/Tests/CoreTests.csproj -p:UseSharedCompilation=false
# Unity batch: -projectPath <AMLInvestigation> -executeMethod M11ProjectSetup.Build
./AMLInvestigation/Tests/RunM11.ps1
./AMLInvestigation/Tests/RunM11.ps1 -MotionOn
# Build existing saved M10 scene directly, without running its regenerator:
# Unity batch: -executeMethod M11Phase0Verification.BuildM10Baseline
./AMLInvestigation/Tests/RunM11Phase0.ps1
```

M11 runs each supported resolution in a fresh workflow, healthy fresh-process reload, and separately corrupted Autosave/index recovery pass. Motion-on is a second complete workflow/reload round. Test result counts and limits belong in `M11-phase-results.md`; screenshot folders are local ignored evidence, not participant data committed to Git. Initial shader warm-up can stall the first rendered frame: test waiting uses a resumed-frame guard, and controlled-clock tests verify timing independently of that stall.

## Owner acceptance still required

- Real mouse/keyboard: all four Home entries, empty/occupied cards, right-click, outside click, Escape (one topmost layer), overwrite/delete cancellation, Older Saves and keyboard focus.
- Display S1: windowed/fullscreen switch, caption/current mode, next-launch persistence without CLI flags, Alt+Tab and DPI/window resizing at both supported resolutions.
- Normal OS/window-close and in-game Quit, including unfinished progress, deleted Autosave while on Home and an intentionally failed completed result. Forced process termination cannot guarantee pending memory is saved.
- Visually review Home/Load/Records/Settings beside the desk; verify long record scrolling and title abbreviation are comfortable to read.
- Copy the entire Windows build folder to a second Windows machine without Unity. Keep `_Data`, UnityPlayer.dll and runtime files beside the executable.

Physical input, fullscreen switching, external-machine distribution, supervisor/domain review and research efficacy are not established by virtual input or deterministic scoring tests. No Level 2 integration or rubric changes are included in M11.
