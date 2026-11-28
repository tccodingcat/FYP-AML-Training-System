# M12 desk focus implementation plan

> Agent execution: executing-plans, inline implementation and one independent whole-change source review at the end. Keep this existing worktree; no push or merge.

Goal: implement the owner's approved three concepts as live Unity controls, with short object-specific focus/open/close effects and unchanged investigation/persistence semantics.

Spec: owner's M12-desk-interaction-design-brief.md and M12-mockups in the ChatGPT project mirror. Concepts are visual references, never runtime UI textures or sources of case text/amounts.

Architecture: clone the saved M11 scene to M12DeskFocus. Add a nullable M12 adapter to the shared desk/presenter/navigation boundaries, with unchanged null behavior for earlier scenes. A pure clock-driven state machine governs opening/focused/closing, while the runtime adapter owns camera poses, decorative covers/masks, background visibility and input gates. Screen-space text/input geometry remains stable.

Tech: Unity6000.3.27f1, existing uGUI/TMP/Input System/URP; no packages, schema, rule or grade changes. Base fd85e0b, existing codex/m11-home-slots worktree. Device S1 settings remain authoritative.

## Constraints and rulings

- Protect M10/M11 scenes/metas/builders and existing Core, save/record/settings files. Tests use generated Temp/M12-tests fixtures only; real player launch uses the existing product/company identity.
- User already approved the written brief and concepts and explicitly requested phased implementation; no additional design approval gate is introduced. Technical values below are implementation choices, subject to actual scene audit and rendered tests.
- No new Unity worktree. The existing isolated branch/worktree is already clean at fd85e0b. Keep a local milestone checkpoint; no remote/integration action.
- Computer retains existing content bounds; add thin rounded ink frame/chin/light outside them. Folder retains full-width DocumentPaper and dynamic tabs; notebook retains left/right pages and unchanged notes/input geometry. No concept image imported into Assets.
- Background DeskHUD/header/prompt and separate background save status become invisible while reading/transitioning. Guide/Home/Save/Back remain exactly once inside the focused header.
- Camera target derives from audited object bounds, short translation capped about .22m and mild aiming/FOV change; never copy concept pixel dimensions or speculative Gemini poses. Restore default pose exactly on desk/Home.
- Opening durations start .36s (computer/folder/notebook); closing .22s; cross-object transition is a short fade-out/switch/fade-in. Only decorative covers/clipping masks move, never TMP/input transforms. Reduce Motion: immediate stable state and zero camera/object transform movement.

## A: audit / storyboard / baseline

- [x] Read actual saved scene with M12SceneAudit.Inspect, report camera/bounds/anchors/widths and branch state; preserve SHA256 guards for M10/M11 scenes/builders, Core and package pins.
- [x] Fresh Core89 baseline. Review existing M11 rendered evidence against all three concepts and record mismatches.
- Computer storyboard: desk → background HUD hides/input locks → short camera push and bezel reveal → fully stable live terminal; close fades then returns camera/HUD.
- Folder storyboard: desk → background hides → decorative gold cover pivots open and mask reveals existing paper/tabs → stable wide document; reverse decorative cover on close.
- Notebook storyboard: desk → background hides → two decorative cover masks open around the central spine → original live two-page layout; close masks before returning to desk.
- [x] Audit actual dimensions before accepting numerical poses/layout; record verified values in M12-progress.md.

## B1: safe focus lifecycle

Files: new Unity/M12FocusFlow.cs, M12DeskFocus.cs; optional hooks M1DeskController, M2CasePresenter, BranchShift, M9HomeMenu (and M11 IsAnimating if needed). Tests: M12FocusTests.cs/CoreTests harness, new M12Diagnostics and Runner.

- [x] RED: opening blocks until stable, duplicate requests do not restart, close during opening returns idle, cross-switch only changes one target, stale completions cannot reopen, zero-duration reduced states, restore is stable without replay.
- [x] Implement pure RequestOpen/RequestClose/Tick/Restore transitions, preserving existing enum numeric order/data formats.
- [x] Runtime routes world and shortcut opening consistently; filters Escape through existing secondary-modal priority. Scope restoration explicitly; Home/normal quit cancels visuals and restores camera. Defer periodic autosave while transient; explicit snapshot stabilizes safely.
- [x] GREEN Core and runtime input/restore tests before advancing.

## B2: live visual shells / ledger footer

Files: new Editor/M12ProjectSetup.cs, Scenes/M12DeskFocus.unity, M12Visuals.cs (if needed), procedural decorative images using existing 9-slice sprite. Keep old builders unchanged.

- [x] Build M12 from saved M11, removing only the copied old diagnostic component. Construct monitor frame, folder cover/layers and notebook covers/spine without flattening live controls.
- [x] Gates apply to the entire reading group until stable; decorative graphics never intercept pointer input. Preserve all document/tab/input widths. Folder/notebook masks reveal content without scaling text.
- [x] Transactions: move scroll viewport upward from footer, fixed footer separator/prompt and preserve right-side pin controls; test final row/empty/long lists, max pins and dynamic evidence tabs at both resolutions.
- [x] Render frames/closed/open screenshots and test stable screen bounds, footer separation and single operation row at both resolutions in both motion modes.

## C: regression / handoff

- [x] Full M12 world clicks, Esc mid-open/secondary-modal, rapid clicks, cross-object shortcuts, Guide/Home/Save, rich notes/pins/requests/document/page restore; healthy reload and M11-format fixture load.
- [x] M10 and M11 saved-scene rebuild/regression at1366×768 and1920×1080, all protected hashes, runtime errors scan and final Core suite.
- [x] Source review, resolve material findings, record exact commands/counts and visual limits. Update project docs with build/screenshots/manual checklist. Cosmetic 3D polish only if scoped evidence demonstrates benefit; no DOF/SSAO/environment loops.

Review focus: Escape before first animation frame; Home/load during a transition; an M11 save on each of the three surfaces; rapidly requesting another object without losing current notes; secondary modal cancellation not closing the underlying reader. These have B1/C runtime coverage. Normal native quit during a transition, physical input and animation comfort remain owner acceptance items in M12-test-report.md.
