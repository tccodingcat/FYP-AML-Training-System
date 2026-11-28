# Technical handover — 2026-11-28

## Current baseline

Current stage1 delivery: [system architecture](SYSTEM_ARCHITECTURE.md), [rendered diagram](Architecture/M12-system-architecture.png) and [bounded refactor/Git plan](M12-refactor-and-git-plan.md), based on ee9b281. Owner requested architecture review before refactor and selective push to new remote M12. Fetch confirmed origin/main=origin/M12=b5c4885; the other local clone has unpublished ca2040b. Neither main nor that clone was changed. No implementation/refactor/push has occurred in this documentation step. Notebook's old unknown miss is deferred as a risk, with no expanded tests.

Latest investigation: [M12 Notebook pointer report](M12-pointer-investigation.md). Original e9bc204 binary2 probes and fixed observation-only binary4 probes passed without reproducing the historical miss. Added opt-in failure-only diagnostic buffer and one explicit successful Notebook trace; normal player input/guards unchanged. Cause remains unknown, no player fix/RED→GREEN claimed. Probe batch reuse is now rejected to preserve evidence. Core96/0,27 guards+pin, diagnostic build0/0. Keep physical rapid-click acceptance pending.

M12 continues completed M11 `fd85e0b` in the existing isolated branch `codex/m11-home-slots`. The owner approved the three concepts and M12 brief, explicitly authorizing this next milestone before outstanding M11 physical acceptance. Read [M12 implementation](M12-desk-focus.md), [final tests](M12-test-report.md), [execution ledger](M12-progress.md) and [approved brief](M12-design-brief.md). The original main checkout and remote are retained. **Do not push or merge without owner approval.**

Latest M12 review continuation adds stable folder hinges/cover/paper stack, Notebook lining/spine/page edges and chamfers on two desk props through Editor/M12PolishSetup.cs / Assets/M12. No runtime or earlier-scene changes. Final current M12 build0/0, both resolutions reduced293/50 and animated298/54, reload9/0 each; Core96/0 and27 guards pass. One non-reproduced Notebook world-click test failure is retained; exact cause remains unverified. Read the latest test-report section before accepting physical interaction or performance. Previous M10/M11 player evidence was not rerun for this decoration-only batch.

M11 continues M10 from `8709260`; Phase 0 checkpoints are `d4be03a` and `e14ccbe`. Retain [M11 contracts](M11-home-and-slots.md), [phase results](M11-phase-results.md), [phase-zero differences](M11-phase0-audit.md) and [reviewed spec](M11-spec-reviewed.md). Settings S1 remains Reduce Motion + Windowed/Fullscreen; M12 uses that same setting.

The [full technical handover](HANDOVER_FULL.md) remains a dated snapshot of earlier source/scoring/research context; its Git/latest-milestone statements predate M11. Initial commits `4bf05c8`/`d540e44` and their earlier publication are historical context, not authorization to publish this branch. Preserve the project and existing data formats.

| Component | Current baseline |
|---|---|
| Editor | Unity 6000.3.27f1; exact revision in `ProjectSettings/ProjectVersion.txt` |
| Player | M12 Windows x64; `Builds/M12/Windows/Northline-M12.exe` (local ignored build); M10/M11 retained separately |
| Latest scene | `Assets/Scenes/M12DeskFocus.unity`; M9/M10/M11 source scenes protected |
| Build | AML > M12 > Build focused investigation desk forks saved M11 to M12; M12ProjectSetup.BuildSaved builds saved M12 without regeneration |
| Cases | A101, P301, P401 sequence in latest desk; previous network scenario remains in original prototype |
| Milestones | Original two-level prototype, independent M0 input demo, M1–M10 investigation desk evolution |

## Implementation map

- `Assets/Scripts/Core/`: pure C# models, `ScenarioCatalog`, `PolicyEngine`, `SessionController`, scenario variations, local storage and game save store.
- `Assets/Scripts/Unity/`: UI, input, ScriptableObject adapters, investigation desk, record book, M9/M10 home and save controls.
- `Assets/Editor/`: milestone-specific Unity setup and build generation. `Assets/Scenes/` retains earlier scenes; preserve asset GUIDs and `.meta` files.
- `Packages/manifest.json` and `packages-lock.json`: pinned dependencies (URP, Input System, uGUI, Unity Pipeline and other packages). `ProjectSettings/` is versioned.
- `Tests/CoreTests.csproj`: .NET 10 harness compiling production Core sources. `Tests/RunM10.ps1` and prior milestone harnesses exercise standalone players.
- `Docs/`: requirements, study protocol, verification, implementation ledger, milestone notes. Raw local TestEvidence stays on disk.

## Implemented and documented as verified

- M12: short bounded camera focus and cancellable opening/closing/cross-object state, procedural monitor/folder/notebook shells and reveal masks, hidden background HUD, stable-only reader interaction, ledger footer spacing, zero-motion S1 behavior and immediate save restoration. Existing full-width documents, notebook pages, Core rules and Format1 data remain. See M12-test-report.md for independent source review, regressions and physical acceptance limits.
- M11: four-entry Home, eight cards (one Autosave + seven manual), deterministic lazy sidecar assignments, visible overflow, confirmed same-ID overwrite/deletion, Home-only session-independent Records and S1 Settings. Unscaled animation, Reduce Motion, modal input/focus protection and Feedback retry preserve the durability/unlock gate. M11 intentionally has no rename UI. Exact automated results and outstanding physical acceptance are in `M11-phase-results.md`.
- M8: transaction selection, pinned extracts, structured transaction-to-finding links; linking rubric retained. No points merely for pinning.
- M9: Home, level selection, one rolling Autosave, independent manual snapshots, completed assessment history distinct from save slots.
- M10: right-click deletion with confirmation, inline title editing (Enter commits, Escape/clicking away cancels), ordinary Load Selected for Autosave. Renaming maintains identity, progress and timestamp; deletion also removes fixed backup and leaves records/other saves intact.
- Original prototype: evidence review, reason/evidence links, nonterminal targeted requests, deterministic final feedback, local assessment history/export and Level 2 network view. Do not assume the latest desk includes all original screens.

## Verification evidence and limitations

On 28 November M12's final Core harness passes96/0 (89 retained +7 focus lifecycle checks). At each supported resolution: reduced workflow293/50 virtual clicks, animated298/54, each fresh-process reload9/0. All27 protected byte hashes and editor pin pass. M12/M11/M10 builds each0 errors/warnings; fresh saved-scene M11/M10 regression results remain in M12-test-report.md. The eight final M12 runtime logs have no scanned exception/failure hits. Still images are actual player output, not physical acceptance.

Historical M11 Phase0 reran the original69 Core tests; M11's own harness had89 checks (69 retained +17 slot/settings +3 timeline). M11-phase-results.md remains that milestone's evidence, not a combined total.

Rerun relevant gates when behavior changes. Latest harness uses virtual input; physical device/fullscreen/DPI/normal-exit and no-Editor machine acceptance remain pending. Formal study and study approval remain pending. Keep M12 fixtures under Temp/M12-tests; old regression runners use Temp/M11-tests. Never use real AppData records for tests.

## Next handoff

Owner delivery preference: give progress text plus actual game screenshots in chat and a local handoff document. Current delivery: [M12 Project leader handoff](M12-project-leader-handover.md). Follow AI_WORKFLOW.md for format, evidence limits and authorized cross-session reporting.

Read TASKS.md, SYSTEM_ARCHITECTURE.md and M12-refactor-and-git-plan.md first. Next gate is Project leader's architecture/plan review, followed by the owner's requested bounded refactor and selective push to M12; do not start those later steps in the stage1 handoff. Physical acceptance remains a separate pending item. No new feature milestone is inferred. The historical full-marks explanation remains separate. Level2 integration, additional settings, rubric changes and extensive3D polish remain outside this scope.

