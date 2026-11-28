# M12 test report — 28 November 2026

Scope: approved desk-interaction brief, continuing M11 `fd85e0b` on `codex/m11-home-slots`. Unity **6000.3.27f1**, Windows x64. The new scene is `Assets/Scenes/M12DeskFocus.unity`; local player is `Builds/M12/Windows/Northline-M12.exe`. Keep the complete Windows folder together. No push or merge.

## Latest M12 bounded visual continuation

Subsequent pointer investigation: original e9bc204 binary2 reduced1366 full workflows and one fixed diagnostic binary4 full workflows (3 reduced1366,1 animated1920) passed without reproducing the old miss. Successful Notebook frame reference records count11→12 with correct ray/mouse/no UI obstruction; it cannot establish the old cause. Added opt-in observation only and batch-reuse protection, no player input/guard fix or claimed RED→GREEN. Diagnostic build0/0, Core96/0,27 guards+pin. Read [M12-pointer-investigation.md](M12-pointer-investigation.md) for hashes, per-batch counts, trace limits and pending physical rapid-click acceptance. No fresh instrumented failure occurred, so failure-only export has not been exercised by a real failure.

After Project leader's review of implementation64d6b5b/handoff329511d, continued the original brief §§5–6. `Editor/M12PolishSetup.cs` adds a stable raised folder lid/hinges and paper stack, Notebook cover lining/spine recess/page edges, and chamfers to two desk props: the monitor (bezel/foot) and notebook (cover/pages). All live text/control anchors, fonts and original colliders stay unchanged. No runtime source, global lighting, postprocessing, hover logic, Core, package or data format changed. This is a small M12 continuation, not a new milestone or a realistic-material pass.

Five generated mesh assets each contain180 indices/60 triangles, verified in serialized output. Replacing four12-triangle cubes adds192 triangles; two new page-edge renderers add120, for **net312 triangles and2 MeshRenderers**. Assets/M12 totals about69KB on disk including metadata. These are geometry/storage costs, not measured FPS or draw-call results; original soft shadow setup remains unchanged. Actual captures show the raised flap/hinges and stepped page edges while retaining readable content. No performance benefit is claimed.

Final pinned-editor build using `M12ProjectSetup.Build` exited0; BuildReport0 errors/0 warnings. Log: `Temp/M12-tests/polish-final-build.log`. Reran RunM12.ps1 with/without -MotionOn: at EACH actual1366×768/1920×1080, reduced293 checks/50 virtual clicks, animated298/54, each reload9/0. Core96/0 and27 byte guards/editor pin pass. Final8 M12 logs have zero scoped exception/failure hits. All shared runtime/Core and M10/M11 scenes/builders are byte/source unchanged from the already-regressed baseline; their earlier results below are retained evidence, **not newly repeated M10/M11 runs in this decoration-only batch**.

One final-candidate reduced run missed the Notebook world click (`rapid world clicks open one target`); the failed log/result are retained at `Docs/TestEvidence/M12-discarded/polish-world-notebook/`. Its exact cause was not established. No input code or focus guard was changed; the same build then passed both resolutions/modes. Do not relabel this as a proven focus issue. Physical rapid-click/Notebook acceptance remains important. An initial notebook stack left the Esc hint too close; narrowed drop .011→.007 and inspected final captures at both sizes. Independent read-only source/asset review found no blockers, verified mesh winding/bounds, supported repeated preparation, GUID preservation, raycast safety and cost arithmetic; it did not run tests or establish physical acceptance.

Latest actual captures: [Folder1920](TestEvidence/M12-1920/folder-last-document.png), [Notebook1366](TestEvidence/M12-1366/notebook-crowded.png), [Notebook1920](TestEvidence/M12-1920/notebook-crowded.png), [desk1920](TestEvidence/M12-1920/desk.png). The earlier .011 stack capture is preserved at `TestEvidence/M12-polish-intermediate/notebook-crowded.png`. The attempted original before-polish archive under Temp was cleared by Unity startup; it is not available as an archived comparison set. Earlier source is preserved in329511d and earlier screenshots were reviewed in chat. Store durable captures outside Unity Temp. Build/TestEvidence remain local ignored outputs.

## Implemented and automatically verified

- Bounds-derived camera focus, maximum .22m translation, FOV58→55; .36s opening, .28s cross-object fade and .22s closing on unscaled time. Closing starts from the current pose; idle returns to the exact captured camera pose.
- Thin rounded monitor frame/chin/power light; gold folder cover and downward reveal; notebook covers and center-out reveal. Existing full-width document and two-page notebook controls remain live and unscaled. Concepts are documentation references, never runtime textures.
- Background desk header, prompts and standalone save status hide while reading/transitioning. The focused Guide/Home/Save/Back row becomes interactive only when stable; secondary dialogs retain input priority.
- Existing Reduce Motion makes focus immediate with unchanged camera pose/FOV and no decorative cover transform movement. Existing M11 S1 settings remain authoritative.
- Ledger viewport/footer separation, measured at least 8 rendered pixels. Counts, text, money, evidence tabs and selection state still come from current game data.
- Duplicate/busy requests, rapid virtual clicks, Escape during opening, Guide dismissal, Home during opening, load during closing, same-Folder TX/document refresh, full-slot dialogs from both reader and idle desk, three-surface save readback, rich notebook notes/pins/links/requests, M11 Format1 fixtures and fresh-process Autosave restoration.

## Final evidence

These are separate suites; counts must not be added into a claim about unique coverage. Player input is **virtual**, with real rendered Windows players and actual screen dimensions checked by each runner. It is not physical keyboard/mouse acceptance.

| Suite | 1366×768 | 1920×1080 |
| --- | --- | --- |
| M12 Reduce Motion workflow | 293 checks / 50 virtual clicks | 293 / 50 |
| M12 Reduce Motion fresh-process reload | 9 / 0 | 9 / 0 |
| M12 animation workflow | 298 / 54 | 298 / 54 |
| M12 animation fresh-process reload | 9 / 0 | 9 / 0 |
| Saved M11 reduced workflow | 706 / 55 | 706 / 55 |
| Saved M11 animation workflow | 703 / 54 | 703 / 54 |
| Saved M11 healthy reload, each motion mode | 63 / 6 | 63 / 6 |
| Saved M11 backup recovery, each motion mode | 65 / 6 | 65 / 6 |
| Saved M10 workflow | 488 / 81 | 488 / 81 |
| Saved M10 backup reload | 211 / 9 | 211 / 9 |

Core harness: **96 passed, 0 failed** (89 retained + 7 M12 lifecycle checks). Protected-byte gate: **27 hashes plus exact editor pin passed**, including old scenes/metas/builders, all existing Core files and package pins. M12, M11 and M10 BuildReports each report **Succeeded; errors=0; warnings=0**. Old scenes were rebuilt from saved scenes, not regenerated. The eight final M12 runtime logs had zero hits for NullReferenceException, MissingReferenceException, IndexOutOfRangeException, InvalidOperationException, diagnostic FAIL or C# compiler errors; this is a scoped log scan, not a general proof against all runtime faults.

### Reproduce

From repository root, use the pinned editor. These commands build into ignored local output and tests use synthetic fixtures, never the user's real saves or assessment records.

```powershell
$project = Join-Path (Get-Location).Path 'AMLInvestigation'
& 'C:/Users/tc/AppData/Local/Unity/bin/unity.exe' build $project --target StandaloneWindows64 --execute-method M12ProjectSetup.BuildSaved --editor-path 'C:/Program Files/Unity/Hub/Editor/6000.3.27f1/Editor/Unity.exe' --log-file (Join-Path $project 'Temp/M12-tests/final-build.log') --no-tail --format json
$env:TEMP = $env:TMP = Join-Path $project 'Temp/M12-tests/core'
New-Item -ItemType Directory -Force $env:TEMP | Out-Null
dotnet run --project AMLInvestigation/Tests/CoreTests.csproj -p:UseSharedCompilation=false
./AMLInvestigation/Tests/RunM12.ps1
./AMLInvestigation/Tests/RunM12.ps1 -MotionOn
./AMLInvestigation/Tests/VerifyM12Guards.ps1
```

M11 regression: Unity CLI as above with `M11ProjectSetup.BuildSaved`, log `Temp/M12-tests/M11-regression-build.log`, followed by `Tests/RunM11.ps1` and `Tests/RunM11.ps1 -MotionOn`. M10: `M11Phase0Verification.BuildM10Baseline`, log `Temp/M12-tests/M10-regression-build.log`, followed by `Tests/RunM11Phase0.ps1`. A discarded M11 animated1920 run rendered at1749×1161; the runner now rejects mismatched dimensions. Rerunning `RunM11.ps1 -MotionOn -Widths 1920` passed at the required1920×1080.

Results/captures: `Docs/TestEvidence/M12-1366/` and `M12-1920/`, animation in each `MotionOn/`; `result.txt` and `reload-result.txt` contain actual dimensions. Runtime logs: `Temp/M12-tests/player/`. Old regression evidence: `Docs/TestEvidence/M11-1366/`, `M11-1920/`, `M11-phase0-1366/`, `M11-phase0-1920/`; their logs remain under `Temp/M11-tests/`. Generated evidence/builds are local ignored files, not portable Git attachments.

### Debugging and independent source review

The initial lifecycle RED failed because M12FocusFlow did not exist; its seven tests then passed. Review found two behavior bugs: an intentional refresh of an already-focused Folder was suppressed as a duplicate world click, and late focus gating re-enabled the idle HUD beneath a save dialog. Added runtime regressions failed on each original condition before fixes. Presenter-only refresh now emits the existing refresh event without reopening; HUD interaction additionally requires no modal. Review follow-up found no remaining source blockers. Parent-size synchronization was also added without scaling text.

Other resolved issues: background save messages reset alpha, fixed by reapplying the focus gate; diagnostic naming/API compile errors corrected; TMP test ProcessEvent bypassed its normal label update, fixed in the diagnostic helper with ForceLabelUpdate and visible-text assertions. This last issue was a test-driver problem, not evidence of broken physical typing.

World input intentionally requires native application focus. One final reduced run was rejected when the OS did not focus the player; it was rerun successfully without weakening production guards. The runner activates only its own new process once; diagnostics use bounded focus waits and virtual current-device ownership. Keep the test window available while running. The Unity CLI's nonfatal licensing-validation/debugger shutdown messages are distinct from BuildReport failures; the final builds exited0. The existing Core harness CS7022 warning remains unrelated.

## Visual evidence and acceptance boundary

Actual stable screenshots reviewed at both target sizes include [Computer/ledger](TestEvidence/M12-1920/transactions-bottom.png), [Folder](TestEvidence/M12-1920/folder-last-document.png), [Notebook](TestEvidence/M12-1366/notebook-crowded.png) and [fresh-process restored notebook](TestEvidence/M12-1920/reloaded-notebook.png). Animated folder/notebook intermediate captures are in `MotionOn/folder-opening.png` and `notebook-opening.png`. They are real player frames, not the concepts. Geometry assertions and still images cannot establish animation comfort or physical interaction quality.

Implemented but awaiting owner acceptance: physical mouse/keyboard typing, animation feel and camera comfort, rapid real clicks, all cross-object shortcuts, native Alt+Tab/window resize/DPI/fullscreen, normal window/in-game exit and the whole build on a second Windows machine without Unity. The desktop test launch/activation is not a physical-input test. No participant study, performance improvement or learning-effectiveness claim was made.

No Core scoring/scenario/save format, settings schema, package pin or M10/M11 scene/builder changed. Real AppData saves and historical records were not used for persistence testing. Beyond the two small prop changes documented above, extensive3D/lighting/hover polish and cinematic lateral cross-focus remain later proposals.

The approved brief is preserved unchanged. Its six historical `M12-design-evidence` links refer to the project mirror, not bundled repository evidence. The three approved concepts are copied into Docs/M12-mockups; current verifiable game captures are the TestEvidence links above.
