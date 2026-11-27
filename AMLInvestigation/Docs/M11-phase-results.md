# M11 phase results

## Phase 0

See M11-phase0-audit.md. Fresh Core 69/69; M10 Windows build 0 errors/warnings; per resolution workflow 488 / reload 211; three isolated compatibility checks and native Unity legacy-codec check pass. Baseline commits d4be03a and e14ccbe. Protected files unchanged. No push.

## Phase 1

Added Core/SaveSlots.cs, Core/AppSettings.cs; GameSaveStore gains only SaveManualAtId, retaining all original API bodies/signatures. Added Tests/M11Tests.cs and registered it in the existing harness. New checks cover empty/overflow/tied ordering, preserved assignments and bytes, full/cancel/no writes, same-ID overwrite, invalid targets, injected pre/post-publication faults, separate index warnings, lazy index fallback, overflow backfill, M10 additions/deletions, participant isolation and S1 persistence/display arguments.

Command: dotnet run --project AMLInvestigation/Tests/CoreTests.csproj -p:UseSharedCompilation=false (TEMP/TMP confined to Temp/M11-tests/core-fixtures).

Result: existing 69 + new 16 = 85 passed, 0 failed; known CS7022 harness warning only. UI, Settings runtime application and animation remain unverified until later phases. All tests use generated data; no real AppData records or saves touched.

## Final Phase 2–5 evidence — 28 November 2026

Implemented and automatically verified on `codex/m11-home-slots`, based on `8709260`. Owner physical acceptance is pending. Original main checkout untouched; no push/merge. Unity 6000.3.27f1, Windows x64, rules/scenarios M8.0 and save Format 1 are unchanged.

Phase 0 and Core Phase 1 gates ran first. The new scene subsequently wired Phase 2 Home/slots, Phase 3 Records/Settings and Phase 4 motion, and their final player gates ran together. These are integrated final-build results, not a claim that separate intermediate Phase 2/3 releases passed before the next component was written.

### Changes by phase

- Phase 2: new `M11ProjectSetup`, `M11HomeAndSlots.unity`, generated art, `M11HomeShell`, `M11SlotPanel`, `M11SaveSlotCard`, `M11Theme`; nullable M9 adapters. Four Home entries, 2×4 cards, Older Saves, first-empty/manual-only confirmed overwrite, revision-bound deletion, in-panel errors and no rename components in M11. Existing investigation geometry stays intact apart from redistributing the remaining five tabs after hiding Records; buttons/paper/header share the new theme.
- Phase 3: `M11HomeRecords`, `M11SettingsPanel`, four additive RecordBook APIs. History is session-independent and includes earlier GameId-free records with original scores/version/feedback. Existing export remains authoritative. S1 is lazy and device-level. Feedback retry retains the durable-completion/unlock gate while desk Records is hidden.
- Phase 4: `M11Timeline`, `M11Motion`, `M11ButtonHover`; unscaled page/card/dialog/mask/context/selection/replacement/toast effects, Reduce Motion, cancellation and visible focus restoration. Legacy New Game/load warnings use nullable animation hooks; old scenes retain their original path.
- Phase 5: M11 diagnostic/runner, saved-scene M10 regression, protected hashes/script, screenshot and independent source review. Updated README, PROJECT_CONTEXT, HANDOVER, TASKS, Implementation-ledger and M11 docs. `M11-home-and-slots.md` maps all code/assets, contracts and manual checks; the reviewed spec is copied unchanged, with the later S1 decision documented separately.

### Final results — separate suites

| Suite / main workflow mode | Resolution | Workflow checks / virtual clicks | Healthy fresh-process reload checks / clicks | Separate corrupt Autosave/index recovery checks / clicks |
| --- | --- | --- | --- | --- |
| M11 reduced | 1366×768 | 706 / 55 | 63 / 6 | 65 / 6 |
| M11 reduced | 1920×1080 | 706 / 55 | 63 / 6 | 65 / 6 |
| M11 animated | 1366×768 | 703 / 54 | 63 / 6 | 65 / 6 |
| M11 animated | 1920×1080 | 703 / 54 | 63 / 6 | 65 / 6 |
| M10 regression | 1366×768 | 488 / 81 | 211 / 9, includes existing corrupt-save readback | Not a separate M11 pass |
| M10 regression | 1920×1080 | 488 / 81 | 211 / 9, includes existing corrupt-save readback | Not a separate M11 pass |

Default runs first verify the real default Reduce Motion=off and read-only browsing, then enable reduced motion in memory for the main workflow. Motion-on runs keep that workflow animated. Both explicitly persist comfort settings through the UI and verify the saved preference at reload before any test-only animation override. Counts differ because one mode makes an extra setting toggle. No automated fullscreen switching.

- **Core89 passed / 0 failed**: 69 existing + 17 slot/settings + 3 controlled-clock timeline checks. Known pre-existing CS7022 entry-point warning only.
- **M11 and M10 builds: Succeeded; errors=0; warnings=0** each.
- **12 protected SHA-256 hashes + editor pin pass**: M9/M10 scenes/metas, M10 builder/meta, GameSave, LocalStorage, PolicyEngine, M2Investigation, package manifest/lock. M10SaveEntry and other old setup sources are unchanged in the diff.
- **12 final M11 runtime logs: no runtime exceptions**. All final workflow/reload/recovery results PASS; final M10 regression also PASS at both resolutions.
- Healthy browsing/cancellation checks preserve saves/records/index/settings bytes. Existing CSV export parity passes. Recovery is separate: corrupt Autosave primary matches exact backup bytes at startup; corrupt index primary remains unrepaired during reads.
- Fault/revision checks cover pre-publication failure, durable publication with cleanup failure, separate index warnings, changed/deleted/backfilled overwrite targets and changed rolling Autosave deletion targets. This is optimistic protection, not arbitrary-failure atomicity or coordination with simultaneous external writers.
- Player tests cover empty/full/overflow/backfill, right-click/cancel/confirm, same-ID overwrite, no rename component, rich progress/view/attempt readback, completed-record precedence, independent history/legacy versions, failed-result retry/unlock, one-layer Escape, Home/desk focus and virtual-key navigation. Pause, rapid reopen and reduced zero displacement pass.
- Nonblank, geometry and text-fit checks plus visual review cover Home/Load/Older/Records/Settings/desk and confirmation/failure screens at both resolutions. Evidence stays local/ignored under `Docs/TestEvidence/M11-1366`, `M11-1920`, their `MotionOn`/`Recovery` subfolders, and `M11-phase0-*` for M10. Static captures do not verify animation feel or physical usability.

### Commands, evidence and resolved issues

From repository root, process TEMP/TMP were confined to `AMLInvestigation/Temp/M11-tests/core-fixtures` for Core:

```powershell
dotnet run --project AMLInvestigation/Tests/CoreTests.csproj -p:UseSharedCompilation=false
./AMLInvestigation/Tests/VerifyM11Guards.ps1
./AMLInvestigation/Tests/RunM11.ps1
./AMLInvestigation/Tests/RunM11.ps1 -MotionOn
./AMLInvestigation/Tests/RunM11Phase0.ps1
```

The scene was generated with `M11ProjectSetup.Build`; final builds used saved scenes via `M11ProjectSetup.BuildSaved` (M11) and `M11Phase0Verification.BuildM10Baseline` (M10). Actual invocation, with `$method`/`$milestone` set accordingly:

```powershell
$project=Join-Path (Get-Location).Path 'AMLInvestigation'
$editor='C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Unity.exe'
$p=Start-Process -FilePath $editor -WindowStyle Hidden -Wait -PassThru -ArgumentList @(
  '-batchmode','-nographics','-quit','-projectPath',('"{0}"' -f $project),
  '-executeMethod',$method,'-logFile',('"{0}\Temp\M11-tests\{1}-final-build.log"' -f $project,$milestone))
```

Logs: `Temp/M11-tests/final-core.log`, `M11-final-build.log`, `M10-final-build.log`, and `player/<width>-<True|False>-<workflow|reload|recovery>.log`. Unique generated fixtures stay under this checkout's Temp, not real AppData Saves/Attempts.

Problems found and resolved:

1. Missing empty label arguments and an incorrect TextureImporter API initially prevented editor compilation. Corrected using installed `TextureImporterSettings`; final builds clean.
2. First-frame shader warm-up exhausted a real-time diagnostic timeout before the animation resumed. A resumed-frame guard avoids that startup stall; controlled-clock tests independently verify the timeline. No claim that shader warm-up is animation duration.
3. Default Multiple-sprite import left the actual sub-sprite border zero, stretching corners. Forced Single/FullRect/uncompressed import and verified the actual 14px borders/captures.
4. Source review identified confirmation-target drift, invisible Older selection, double Escape and focus on hidden modal controls. Added exact-revision/participant guards, selection reset, shared Escape consumption and explicit Home/desk focus; regressions pass.
5. Motion-on fixture deletion inspected a card during its intentional 200ms replacement fade. Diagnostic now waits IsAnimating before inspection; no arbitrary time delay.
6. Legacy warnings/masks originally bypassed motion; added nullable hooks. S1 caption refresh follows Unity's asynchronous display state. Actual fullscreen switching remains unverified by design.
7. Restricted Unity launch could not connect to Package Manager IPC; authorized outside-sandbox execution succeeded.
8. Added a regression for deleting the last Older Save: RED reproduced a visible but noninteractable main grid because direct SetActive calls bypassed the motion target. Routed the return through ShowSlots with a target guard; both modes now test confirmed overflow deletion and interactive return. Legacy UI fixtures use exact 64-character titles.
9. Owner reconfirmed the seven-manual-save cap and overwrite-only full state. Existing cap was already enforced; full-state desk/footer actions now explicitly read OVERWRITE SAVE, returning to ordinary Save labels when a slot is freed. No new eighth manual checkpoint is created.

Independent read-only source review was repeated after corrections and returned ready subject to final tests/physical acceptance. The reviewer did not execute tests; the implementation agent generated the runtime evidence above.

### Remaining owner gate

Real right-click/Escape/focus, Alt+Tab, DPI/resize, fullscreen switch/persistence without CLI flags, normal OS/in-game exit, long-record scrolling and a second Windows machine without Unity remain unverified. See `M11-home-and-slots.md`. Generated schemas do not prove compatibility with every unknown historical file; forced termination, external concurrent publication and research learning efficacy are not established. No push, merge, extra milestone, Level 2 integration or grading change.
