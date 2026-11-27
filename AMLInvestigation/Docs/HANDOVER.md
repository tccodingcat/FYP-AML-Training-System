# Technical handover — 2026-11-28

## Current baseline

Existing Unity project inspected on disk, with the latest `game dev` conversation and M10 documentation reconciled. It is not a new project. The repository is on `main` with `origin` set to `https://github.com/tccodingcat/FYP-AML-Training-System.git`; the initial baseline (`4bf05c8`) and detailed handover (`d540e44`) were pushed and verified against `origin/main`. Preserve the project and do not reinitialize it. The [full technical handover](HANDOVER_FULL.md) is a dated 28 November snapshot and records the source, scoring, test and research details; its earlier Git-status statements predate these commits.

| Component | Current baseline |
|---|---|
| Editor | Unity 6000.3.27f1; exact revision in `ProjectSettings/ProjectVersion.txt` |
| Player | M10 Windows x64; `Builds/M10/Windows/Northline-M10.exe` (local build) |
| Latest scene | `Assets/Scenes/M10SaveManagement.unity` |
| Build | AML > M10 > Build save management; earlier milestone build scripts retained |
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

- M8: transaction selection, pinned extracts, structured transaction-to-finding links; linking rubric retained. No points merely for pinning.
- M9: Home, level selection, one rolling Autosave, independent manual snapshots, completed assessment history distinct from save slots.
- M10: right-click deletion with confirmation, inline title editing (Enter commits, Escape/clicking away cancels), ordinary Load Selected for Autosave. Renaming maintains identity, progress and timestamp; deletion also removes fixed backup and leaves records/other saves intact.
- Original prototype: evidence review, reason/evidence links, nonterminal targeted requests, deterministic final feedback, local assessment history/export and Level 2 network view. Do not assume the latest desk includes all original screens.

## Verification evidence and limitations

M10 documentation dated 25 November reports 69 core tests passed, zero build errors/warnings, and 1,398 automated player checks across 1366×768 and 1920×1080, including fresh-process save persistence. On 28 November, on-disk build result (`Succeeded; errors=0; warnings=0`) and both 488-check workflow results were inspected; these are historical artifacts, not a new run. See `M10-save-management.md` for the complete claims and limits.

Fresh baseline reruns are still needed if a new checkout or behavior changes. The original prototype's early callback smoke tests were not physical keyboard/mouse acceptance. Latest harness uses virtual input; physical device acceptance and no-Editor machine acceptance remain pending. Formal study and study approval remain pending.

## Next handoff

Read `TASKS.md`. The latest game-dev question was how to earn full marks; its response was interrupted before completion. Derive the answer from the current policy and authored scenario tests, not guesswork. Before new features, verify a reproducible checkout and agree whether to polish Level 1 or integrate Level 2 into the latest desk.

