# Technical handover — 2026-11-28

## Current baseline

M11 continues the existing M10 project on the isolated branch `codex/m11-home-slots`, based on `8709260`; Phase 0 checkpoints are `d4be03a` and `e14ccbe`. The original main checkout and remote are retained. **Do not push or merge without owner approval.** Read [M11 implementation and contracts](M11-home-and-slots.md), [phase results](M11-phase-results.md), [phase-zero differences](M11-phase0-audit.md) and the unchanged [reviewed spec](M11-spec-reviewed.md). Settings S1 was explicitly chosen after the spec: Reduce Motion + Windowed/Fullscreen.

The [full technical handover](HANDOVER_FULL.md) remains a dated snapshot of earlier source/scoring/research context; its Git/latest-milestone statements predate M11. Initial commits `4bf05c8`/`d540e44` and their earlier publication are historical context, not authorization to publish this branch. Preserve the project and existing data formats.

| Component | Current baseline |
|---|---|
| Editor | Unity 6000.3.27f1; exact revision in `ProjectSettings/ProjectVersion.txt` |
| Player | M11 Windows x64; `Builds/M11/Windows/Northline-M11.exe` (local ignored build); M10 retained separately |
| Latest scene | `Assets/Scenes/M11HomeAndSlots.unity`; M9/M10 source scenes protected |
| Build | AML > M11 > Build home and slots; reads saved M10 scene and writes only the new M11 scene |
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

- M11: four-entry Home, eight cards (one Autosave + seven manual), deterministic lazy sidecar assignments, visible overflow, confirmed same-ID overwrite/deletion, Home-only session-independent Records and S1 Settings. Unscaled animation, Reduce Motion, modal input/focus protection and Feedback retry preserve the durability/unlock gate. M11 intentionally has no rename UI. Exact automated results and outstanding physical acceptance are in `M11-phase-results.md`.
- M8: transaction selection, pinned extracts, structured transaction-to-finding links; linking rubric retained. No points merely for pinning.
- M9: Home, level selection, one rolling Autosave, independent manual snapshots, completed assessment history distinct from save slots.
- M10: right-click deletion with confirmation, inline title editing (Enter commits, Escape/clicking away cancels), ordinary Load Selected for Autosave. Renaming maintains identity, progress and timestamp; deletion also removes fixed backup and leaves records/other saves intact.
- Original prototype: evidence review, reason/evidence links, nonterminal targeted requests, deterministic final feedback, local assessment history/export and Level 2 network view. Do not assume the latest desk includes all original screens.

## Verification evidence and limitations

On 28 November Phase 0 freshly reran the original 69 Core tests and the saved M10 build/workflow/reload at both resolutions. M11's expanded Core harness now passes 89 checks (69 retained + 17 slot/settings + 3 controlled-clock timeline checks). See `M11-phase-results.md` for final M11 workflow, healthy reload, recovery and fresh M10 regression counts; these are separate suites, not a combined milestone total.

Rerun relevant gates when the checkout or behavior changes. The original prototype's early callback smoke tests were not physical keyboard/mouse acceptance. Latest harness uses virtual input; physical device/fullscreen/DPI/normal-exit and no-Editor machine acceptance remain pending. Formal study and study approval remain pending. Keep all diagnostic fixtures under `Temp/M11-tests`; never use real AppData records for tests.

## Next handoff

Read `TASKS.md`, `M11-home-and-slots.md` and the final phase results first. Owner accepts M11 on real hardware before any further milestone. The historical full-marks explanation remains a separate backlog item; derive it from current rules/tests. Level 2 integration, additional settings and rubric changes are outside M11 and need separate scope approval.

