# Execution ledger — M12-implementation-plan.md

Base fd85e0b, existing codex/m11-home-slots worktree. Owner explicitly approves M12 visual direction and phased implementation; no additional worktree, push or merge. Written brief copied to M12-design-brief.md unchanged; concepts remain reference images outside Assets.

## Phase A: audit

- Read AGENTS, context/handover/tasks/workflow, M11 contracts/results, M12 brief and all three concept images.
- Unity CLI status outside sandbox: no running Editor. Read unity-cli.md and build-run-test.md. Used CLI batch execute M12SceneAudit.Inspect; exit0, report Temp/M12-tests/scene-audit.txt, did not save M11 scene. CLI currently1.0.0-beta.13 reports1.1.0 available; tool update is unrelated to this pinned-editor task and was not installed. Nonfatal licensing validation line appeared; audit succeeded.
- Actual camera: position(0,1.68,-1.75), rotation(11.31,0,0), FOV58, near.05. Bounds centers/extents: Computer(0,1.24,.82)/(.49,.40,.14); Folder(-1.09,.90,.37)/(.34,.04,.38); Notebook(1.12,.89,.30)/(.29,.04,.33).
- ReadingPanel anchors about(.075,.09)..(.925,.89). Folder(.025,.065)..(.975,.85), Notebook(.025,.075)..(.975,.85), existing document/input anchors preserved. Ledger scroll bottom.09 and hint top.085 leave only.005 ledger-height gap; raise viewport bottom to.145 and constrain footer top.105, leaving.04 gap and a separator. Recheck actual rendered pixels at both resolutions.
- Four-frame storyboards and responsibilities are in the implementation plan. Camera endpoint is a short step toward audited bounds (cap.22m) with mild aiming; endpoint clipping and return pose require runtime assertions. Text remains screen-space.
- Ruling: owner's already-approved brief is the design authority. Execute inline with existing Unity/packages and one final independent source review; speculative Gemini FOV/yaw dimensions are not requirements.
- Preflight interfaces: M1 optional adapter routes open/close; M2 shortcut/restore paths must use it; Branch interaction must respect it; periodic autosave defers transient views, explicit snapshots/restoration stabilize. Null hooks must retain M10/M11 behavior. Core/schemas/rules and old scenes/builders are protected by M12-protected-hashes.json.

## Tasks

- A audit: source/scene done; fresh Core baseline and protected hash capture recorded by command outputs.
- B1 lifecycle: Core RED missing M12FocusFlow, then GREEN 96/0 (89 retained+7 lifecycle). Runtime optional hooks added to M1/M2/Branch/M9/M11; no Core/persistence schema edits. M1 null-path Open remains unchanged; M12 OpenImmediate supports internal cross transitions. Closing captures current progress/pose; restore is scoped with finally.
- B2 shells/footer: M12ProjectSetup forks saved M11 and produces M12DeskFocus; procedural monitor/frame/chin/light, folder cover and notebook masks reuse existing M11 9-slice. No concept image in Assets. Reveal masks contain fixed-full-size content so live text/input geometry never scales. Transactions viewport bottom .145 vs footer top .105. Build report succeeded0errors/0warnings.
- C final runtime: EACH1366/1920 reduced293 checks/50 virtual clicks, animated298/54, each mode fresh-process reload9/0. Covers world clicks, rapid animation requests/clicks, mid-open Escape, Home mid-open/load mid-close, Guide priority, all available document fits, max pins/TX-link paging, three-surface manual save readback and M11-format fixtures. Captures under Docs/TestEvidence/M12-1366 and1920, MotionOn subfolders. Intermediate folder/notebook opening captures are actual player images. Older provisional counts are superseded.
- C regressions: saved M11 build0/0, each resolution reduced706/55, animated703/54, each mode healthy reload63/6 and separate recovery65/6. Saved M10 build0/0, each workflow488/81 and reload211/9. Final M12 BuildSaved0/0, Core96/0,27 byte guards+editor pin pass. Eight final M12 player logs scanned with zero exception/failure hits. Source/docs/tests whitespace check excludes native scene/meta formatting. Detailed commands, limits and screenshot links: M12-test-report.md.
- C handoff: implementation, source review and automated verification complete. Owner physical input, animation comfort, native display/exit and external-machine acceptance remain pending. No push/merge; existing M11 branch/worktree retained.

## Debugging / review resolved

- Diagnostic method Key shadowed InputSystem.Key and TMP_InputField needed RectTransform cast; fixed; clean build.
- Home.Message reassigned SaveStatus.color alpha1 during updates; added nullable Focus.ApplyInteraction afterward, retaining alpha0 while focused.
- Intermittent world click failure proved native Application.isFocused=false, not a failed physics ray. Runner now activates only its owned new player once via AppActivate; diagnostic owns virtual Mouse.current and waits boundedly for real focus. Production background-input guard retained.
- Independent read-only m12_review found P1 same-focused Folder refresh dropped (TX tab sets ExtractOpen but relies on ObjectOpened), and P2 idle DeskHUD modal gate overwritten by M12 LateUpdate. Runtime RED first failed same-Folder TX refresh, then idle save-modal protection after P1 was fixed. Final GREEN includes both. Fix: Focus.Open(kind,bool refresh=false), presenter passes true/world false, Desk.RefreshCurrent emits ObjectOpened without reopening; HUD input additionally requires !modal. Follow-up review found no remaining source blockers.
- Nonblocking review observation resolved: content body dimensions synchronize to the full parent only when changed. Tests wait for canvas/end-of-frame layout before checking bounds; text/input transforms remain identity. Live resize still needs native acceptance.
- A final reduced run failed genuine native-focus acquisition and was rerun successfully; no production guard bypass. Final diagnostics flush the TMP label after synthetic ProcessEvent, and assert visible text in addition to stored text. Physical typing was not tested.
- A M11 animated1920 regression rendered1749x1161 despite requested size; discarded and rerun successfully at1920x1080. M11/M10/M12 runners now reject mismatched actual dimensions. Final8 M12 logs are from accepted passes.

## Final local commands

Owner requested a text-and-screenshots report to the existing Project leader session. Created M12-project-leader-handover.md with three actual player screenshots/build/report links; sent the equivalent report via send_message_to_thread to local thread01a21dbc-f257-7651-8c0a-94128165862c. The tool returned success. This confirms delivery, not reviewer approval or owner physical acceptance. Future handoff format is recorded in AI_WORKFLOW.md.

Unity CLI build with pinned editor and --execute-method M12ProjectSetup.BuildSaved; logs Temp/M12-tests/final-build.log and Builds/M12/build-result.txt. Regression methods: M11ProjectSetup.BuildSaved and M11Phase0Verification.BuildM10Baseline, logs M11-regression-build.log/M10-regression-build.log in the same Temp folder. RunM12.ps1 with/without -MotionOn; RunM11.ps1 with/without -MotionOn (1920 animated rerun separately); RunM11Phase0.ps1. Fresh Core command uses -p:UseSharedCompilation=false and TEMP/TMP under Temp/M12-tests/core; VerifyM12Guards.ps1 verifies unchanged protected sources. See the report for complete copyable commands and local ignored output locations.
