# M12 — focused desk interaction

Owner approved the three concepts and implementation brief on 28 November 2026. Continue from M11 commit fd85e0b in the existing codex/m11-home-slots worktree. No additional worktree, push or merge. Actual verification status belongs in M12-progress.md / M12-test-report.md; do not infer physical acceptance from generated screenshots.

## Scope and visual decisions

The concepts in `M12-mockups/` are reference images only, copied unchanged from the approved computer-v2/notebook-v1/folder-v1 files. No concept image is in Assets or used as a UI texture. Existing live TMP/uGUI controls still display case data, amounts, evidence counts, selection states and save labels. The original desk composition and 3D props remain; this milestone focuses on interaction and readable UI shells, without postprocessing or large model changes.

The computer gains a thin rounded ink monitor/bezel, inner rim, narrow lower chin, fictional Northline brand and power light around the original reading area. Folder keeps its wide layered paper, dynamic document/TX tabs and original navigation, with a decorative gold cover that opens above a reveal mask. Notebook retains both functional pages and original notes/findings/evidence coordinates, with two decorative covers and a center-out reveal. Colors reuse M11 paper/ink/teal/gold; textures and realistic shadows in the concepts are intentionally simplified to the current game style.

While reading or transitioning, background DeskHUD/header/prompt and its standalone save status are hidden and noninteractive. The focused Guide/Home/Save/Back row stays available only when fully stable. Transactions keeps its live rows/amounts and right-side controls; scroll viewport bottom .145 and fixed footer top .105 create a measured gap instead of crowding the last visible row.

## Architecture / boundaries

M12 review continuation adds Editor/M12PolishSetup.cs, called only by the M12 builder: static raised folder cover/hinges, layered paper/Notebook lining/spine, and chamfers on the existing monitor and desk notebook. Five generated meshes and one material live under Assets/M12; original interaction colliders and shared runtime sources remain unchanged. Final continuation evidence belongs in M12-test-report.md. This adds neither a new milestone nor realistic materials/global rendering effects.

| File | Responsibility |
| --- | --- |
| Unity/M12FocusFlow.cs | Pure clock-driven DeskIdle/Opening/Focused/Closing state; duplicate/busy suppression, short cross switch, immediate restore/reduced state. No domain/save authority. |
| Unity/M12DeskFocus.cs | Optional runtime adapter: bounds-derived camera endpoints, input/modal gates, world/presenter routing, cancellation, restoration and snapshot stabilization. |
| Unity/M12Visuals.cs | Decorative shells/covers and clipping masks. Content inside the mask stays fixed at full parent size; no live TMP/input transform is scaled or rotated. Body dimensions follow parent changes. |
| Editor/M12ProjectSetup.cs | Fork saved M11 to Scenes/M12DeskFocus.unity; construct decorative Unity images with existing M11 9-slice; save/build M12 only. BuildSaved preserves manual edits to the saved M12 scene. |
| Editor/M12SceneAudit.cs | Read saved M11 camera/bounds/anchors and write Temp audit, without saving the scene. |
| Unity/M1DeskController.cs | Nullable Focus hook; internal immediate open/close and current-surface refresh. Null path keeps earlier desk behavior. |
| Unity/M2CasePresenter.cs | Nullable presenter shortcut routing and scoped restore finally. Intentional same-surface refresh is separate from duplicate world clicking, preserving Folder TX/document refresh. |
| Unity/BranchShift.cs, M9HomeMenu.cs, M11HomeShell.cs | Respect focus input gates, hide background status after message updates, defer periodic saves during transient presentation, stabilize explicit snapshots, include desk motion in diagnostic waits. Null hooks retain old scene behavior. |
| Tests/M12FocusTests.cs / CoreTests | Lifecycle tests alongside the existing 89 checks. |
| Unity/M12Diagnostics.cs, Tests/RunM12.ps1 | Opt-in virtual input, actual captures, same-surface/modal regressions and fresh-process restore at both supported resolutions/modes; unique fixture roots under Temp/M12-tests. |

The audited seated camera is (0,1.68,-1.75), rotation(11.31,0,0), FOV58, near .05. Focus moves at most .22m toward the actual renderer bounds, gently aims toward the target (22% of the look rotation), and uses FOV55. Opening .36s, cross fade .28s, closing .22s, all unscaled. Closing captures the current pose/progress rather than assuming a completed opening. It returns to the exact original pose. There is no lateral cinematic cross-focus or perspective text.

Reduce Motion uses the existing M11 S1 value: zero camera motion/FOV change and zero cover rotation/translation/scale; states switch immediately. Loading an M11-format save or returning from a restore scope directly sets the stable focused surface without replaying opening. Masks clip existing content rather than squeezing it: folder content is top-aligned/full-size, notebook content center-aligned/full-size. Canvas/parent size changes update these fixed dimensions only when needed.

Escape respects the existing secondary-popup chain. During opening it safely requests closing; during a dialog/Guide it dismisses that layer first. Reader and world input stay blocked until the focus transition is complete. Background HUD input also stays blocked for idle-desk save dialogs. World duplicate clicks do not emit another open, while presenter-requested refresh of an already-focused surface emits the existing ObjectOpened refresh without reopening or moving the camera.

## Persistence and compatibility

No Core source, case/rule version, enum order, saved field, record/scoring/export format or package pin is changed. Save Format1 and authored M8.0 rules remain. Product/company identity remains Northline AML Trainer/FYP, using the existing player data root. Existing M11 slot cap, overflow access, overwrite confirmation, Records and S1 settings remain authoritative.

Periodic autosave skips transient focus frames. Explicit capture stabilizes the requested view (or finishes closing) before using the existing capture path. Home retains the parked investigation view and restores the idle camera; scoped file restoration finishes at the saved Computer/Folder/Notebook/document/page. Tests never use real AppData records/saves. Protected old scene/builder/Core/package byte hashes are in M12-protected-hashes.json, verified by Tests/VerifyM12Guards.ps1.

## Run / build / verify

Latest M12 scene: `Assets/Scenes/M12DeskFocus.unity`. Player: `Builds/M12/Windows/Northline-M12.exe`. Keep the whole Windows output folder together. Editor remains Unity6000.3.27f1. Menu **AML > M12 > Build focused investigation desk** regenerates only M12 from saved M11. Use `M12ProjectSetup.BuildSaved` for an existing edited M12 scene. Neither calls an old scene regenerator.

```powershell
dotnet run --project AMLInvestigation/Tests/CoreTests.csproj -p:UseSharedCompilation=false
./AMLInvestigation/Tests/RunM12.ps1
./AMLInvestigation/Tests/RunM12.ps1 -MotionOn
./AMLInvestigation/Tests/VerifyM12Guards.ps1
```

Use TEMP/TMP inside this checkout's Temp/M12-tests/core for Core tests. The player runner passes guarded diagnostic flags plus --record-test-root into unique Temp fixture folders. It opens a rendered test window and activates only that new process once; genuine native focus is required by the unchanged world-input guard. Test input devices are virtual, not proof of physical mouse/keyboard acceptance. Static and intermediate captures are real player images under ignored Docs/TestEvidence/M12-1366 and M12-1920, with MotionOn subfolders.

## Owner checks

Watch the short pushes, covers and return motion on real hardware, including Escape mid-opening, rapid clicks and each available cross-object shortcut. Verify Guide/save-modal priority, one visible operation row, text at both requested resolutions, long documents and pinned extracts, notebook transaction-link paging, notes input and camera comfort with Reduce Motion on/off. Check Alt+Tab, native window/DPI/resize behavior, normal window/in-game exit and the complete player folder on a second Windows machine without Unity. New decorative geometry does not establish a performance improvement or research efficacy; those require separate measurement/approval.
