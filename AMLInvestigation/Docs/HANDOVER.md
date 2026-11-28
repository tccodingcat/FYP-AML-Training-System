# Current M12 / R1 delivery

Architecture review checkpoint: 19c50b8. Verified R1 code: c0c55df; only Home/Presenter restore preparation was refactored, with existing public wrapper preserved. R2 remains backlog. See [system architecture](SYSTEM_ARCHITECTURE.md), [R1 verification](R1-restore-refactor.md), [delivery plan](M12-refactor-and-git-plan.md) and [final publish report](M12-delivery-report.md).

The delivery branch is **M12**. Authoring/integration uses the existing linked worktree; collaborators may use the GitHub Desktop clone after fetching and checking out M12. Keep either checkout on Unity6000.3.27f1 and build locally; generated Windows builds and raw TestEvidence are not in Git. The other clone's main ca2040b and remote main b5c4885 are preserved, not reset or overwritten.

R1 target characterization passed26 checks before/after, Core96/0,27 protected hashes/editor pin, saved M9–M12 builds0/0 and relevant two-resolution regressions. No Core/rule/Format1/case/old-scene changes. Four inspected Unity setting files have no content diff against origin/M12; import line-ending effects were excluded. Diagnostic contract checks remain explicit opt-in regression source, inactive in normal play.

The previous Notebook miss remains an unknown, deferred risk; no extra investigation is authorized by this handoff. Physical input/animation/native display/normal-exit/second-machine acceptance remain pending. The architecture and R1 review gates are complete; publication uses the reviewed ancestry/allowlist checks and normal push to M12 only. Do not force-push or update main.

## M12 milestone context (prior steps)

## Current baseline


Latest investigation: [M12 Notebook pointer report](M12-pointer-investigation.md). Original e9bc204 binary2 probes and fixed observation-only binary4 probes passed without reproducing the historical miss. Added opt-in failure-only diagnostic buffer and one explicit successful Notebook trace; normal player input/guards unchanged. Cause remains unknown, no player fix/RED→GREEN claimed. Probe batch reuse is now rejected to preserve evidence. Core96/0,27 guards+pin, diagnostic build0/0. Keep physical rapid-click acceptance pending.

M12 continues completed M11 `fd85e0b` in the existing isolated branch `codex/m11-home-slots`. The owner approved the three concepts and M12 brief, explicitly authorizing this next milestone before outstanding M11 physical acceptance. Read [M12 implementation](M12-desk-focus.md), [final tests](M12-test-report.md), [execution ledger](M12-progress.md) and [approved brief](M12-design-brief.md). The original main checkout and remote are retained. The owner subsequently authorised the integration and normal push to the M12 branch for this delivery.

Earlier M12 visual continuation added stable folder hinges/cover/paper stack, Notebook lining/spine/page edges and chamfers on two desk props through Editor/M12PolishSetup.cs / Assets/M12. No runtime or earlier-scene changes. Final current M12 build0/0, both resolutions reduced293/50 and animated298/54, reload9/0 each; Core96/0 and27 guards pass. One non-reproduced Notebook world-click test failure is retained; exact cause remains unverified. Read the latest test-report section before accepting physical interaction or performance. Previous M10/M11 player evidence was not rerun for this decoration-only batch.

M11 continues M10 from `8709260`; Phase 0 checkpoints are `d4be03a` and `e14ccbe`. Retain [M11 contracts](M11-home-and-slots.md), [phase results](M11-phase-results.md), [phase-zero differences](M11-phase0-audit.md) and [reviewed spec](M11-spec-reviewed.md). Settings S1 remains Reduce Motion + Windowed/Fullscreen; M12 uses that same setting.

The [historical consolidated appendix](#historical-implementation-context) preserves the earlier source/scoring/research context from b5c4885/ca2040b; its latest-milestone statements predate M11. Initial commits `4bf05c8`/`d540e44` and their earlier publication are historical context, not authorization to publish this branch. Preserve the project and existing data formats.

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



## Historical implementation context

The following consolidated handover is preserved from b5c4885 plus ca2040b. It is an **M10 historical snapshot**, including the GitHub-clone relocation decision and portable source links. It is not the latest M12 feature/test status. Current M12/R1 sections above take precedence; the GitHub clone needs checkout M12 to obtain that implementation. HANDOVER_FULL was consolidated upstream and is not recreated as a duplicate file.

<details>
<summary>Consolidated M10 technical context (historical)</summary>

### Consolidated M10 handover snapshot

**Snapshot:** 28 November 2026, Asia/Hong_Kong.
**Project:** AML Investigation Trainer / Northline.
**Latest delivered milestone:** M10, save management.
**Audience:** Gemini for research and exploration, Claude for architecture and planning, GPT/Codex for implementation and testing, with the project owner approving scope and acceptance.

This is a continuation of an existing Unity project, not permission to restart it. The prototype, earlier milestones, authored AML scenarios, saved assessments and academic documents must be preserved. This handover combines the available development conversation with inspection of the current source, documentation, build reports and test-result files. It does not claim a fresh build or test run on 28 November.

## Read first

1. The active Unity project is `C:\Users\tc\Documents\GitHub\FYP-AML-Training-System\AMLInvestigation`. The original development copy remains under OneDrive for historical reference; continue work in the GitHub clone.
2. Open **Unity 6000.3.27f1**, then `Assets/Scenes/M10SaveManagement.unity`. The Git clone does not include generated builds; rebuild M10 here to create `Builds/M10/Windows/Northline-M10.exe` with its entire Windows folder. The earlier player remains in the legacy development copy.
3. M10 contains **A101, practice P301 and practice P401**. The original prototype contains a network Level 2; that level has **not been integrated into the latest desk**.
4. The latest scenario and scoring versions remain **M8.0**. A milestone called M10 does not imply rule version M10.
5. The recorded M10 baseline is **69 core tests passed**, a Windows build with **0 errors / 0 warnings**, and **1,398 automated player checks / 180 virtual pointer clicks across two resolutions**, including fresh-process reload. Physical-device and external-machine acceptance are separate.
6. The repository now has `main` tracking `origin/main` at `8709260` in `tccodingcat/FYP-AML-Training-System`. The earlier no-commit inspection below describes the pre-publication snapshot.
7. The last unanswered gameplay question was **“how do I get full marks?”**. Section 8 provides the code-backed answer path for the next agent; that question was interrupted before a separate user-facing answer was delivered.

### Locations and authority

| Name used below | Absolute location | Meaning |
|---|---|---|
| `REPO` | `C:\Users\tc\Documents\GitHub\FYP-AML-Training-System` | Active Git repository root, outside OneDrive |
| `PROJECT` | `C:\Users\tc\Documents\GitHub\FYP-AML-Training-System\AMLInvestigation` | Active Unity project |
| Legacy development copy | `C:\Users\tc\OneDrive\Documents\ChatGPT\Fyp prototypr` | Original local project, builds and academic documents; the spelling `Fyp prototypr` is intentional |
| `WORKSPACE` | `C:\Users\tc\.codex\.chatgpt-projects\g-p-6ad849a1ced48191bb9f9cbaced42a37` | Current ChatGPT project mirror and destination of this handover |
| Synced references | `WORKSPACE\sources` | Read-only project references; may be replaced by sync |
| Local workflow scaffold | `WORKSPACE\step1-local` | README, AGENTS and shared workflow documents; **not a full Unity checkout** |

Paths such as `Assets/Scripts/Core/PolicyEngine.cs` below are relative to `PROJECT`, unless another root is stated. The current workspace's `sources/25017438d_FYP_Proposal.docx` is read-only. Do not edit, rename, move or delete synced files. This comprehensive handover is now the canonical `AMLInvestigation/Docs/HANDOVER.md` in the GitHub Desktop clone; the original source snapshot remains in `WORKSPACE`.

Read `REPO/AGENTS.md` before future development. It directs agents to `PROJECT/Docs/PROJECT_CONTEXT.md`, `HANDOVER.md`, `TASKS.md` and `AI_WORKFLOW.md`, and requires preservation of milestones/data formats, isolated persistence tests, evidence-backed reporting and owner approval for pushes, remote changes, exposure of data, scoring/study changes and destructive operations. Follow the current task's filesystem permissions before any implementation or test that writes to the project.

### Status vocabulary

- **Implemented and verified:** code/assets exist and the stated checks passed. For this handover, most execution evidence is from the development runs documented on 25 November and inspected again on 28 November. The verification scope is stated; it is not a promise about another checkout or machine.
- **Implemented but unverified:** an implementation exists, but the relevant acceptance condition has not been demonstrated, or the only evidence is an older/weaker test.
- **Designed but not implemented:** a concrete design or plan exists for a capability that is not delivered in the relevant target.
- **Proposed but not approved:** an option/backlog recommendation that does not authorize implementation, changed scoring, publication or research activity.

An implemented feature can be verified by automated tests while its physical-input acceptance remains unverified. Historical, latest-player and research statuses must remain separate.

## 1. Project overview and objectives

The FYP is an offline serious-game prototype for learning to investigate AML alerts. The intended training context is frontline banking staff; planned evaluation participants in the existing protocol are students/general users, not an already recruited banking-professional sample.

The learner reviews a customer profile, transaction history and supporting documents, identifies findings, connects specific evidence to those findings, requests useful missing information and submits a close or internal-escalation decision. Deterministic feedback explains the authored reasoning and score components. Replay, local records and exports support evaluation of investigation behaviour.

The research objectives represented in the existing requirements are to investigate training approaches, analyze selected Hong Kong AML typologies, create interactive scenarios and progression, implement a rule-based Unity prototype, and evaluate its usability/learning potential using an approved study. A game score is not itself an independent knowledge-test score or evidence that learning improved.

All customer identities, transactions, amounts, dates, device/contact memos, replies and relationships in the game are synthetic. Public cases described in the proposal, including the Luo Jiayou and JUSTICEGATE typologies, motivate teaching examples; the game is not a reproduction of those case files. Escalation means **internal review**, not filing an external STR or declaring guilt. There is no live bank integration, professional certification or legal decision service.

The user preferred an original fixed seated bank workstation, with a computer, case folder and notebook, over the earlier terminal-style presentation. Continue that interaction model. The latest delivered game is English-language; conversation with the owner has used both English and Cantonese.

## 2. Actual Unity development progress

There are two related implementations: an original terminal-style two-level prototype, and the later seated desk developed through separate milestones. They share Core code, but their feature sets and input evidence differ.

| Milestone | Actual progress | Verification/status boundary |
|---|---|---|
| Original prototype | `Investigation.unity`, `TerminalUI`, four catalog scenarios, L1/L2, graph inspection, evidence/reason links, requests, scoring, records/export | Implemented. Historical core/build/callback-render checks exist. Early “real-control” smoke claims were corrected; current physical interaction is unverified |
| M0 | Independent input demo with clicks, text entry, modal blocking and scrolling | Implemented; user reported acceptance on 3 November, authorizing M1. Original missing-license build was subsequently resolved |
| M1 | Fixed seated 3D bank counter; raycast picking/highlights for computer, folder and notebook; modal panels and session notes | Implemented; build and 54 diagnostics per tested resolution documented, plus user-reported acceptance authorizing M2 |
| M2 / M2.2 | First case loop, deliberate action, notebook findings/document links, nonterminal support request, feedback/replay; paper folder/notebook presentation | Implemented with milestone-specific build/core/player evidence. Earlier demo note-loss limitations were later superseded by M9 saves |
| M3 / M3.2 | Individual ledger entries, requests panel, source-document navigation, richer account history and filtering; scrolling/dropdown evolution | Implemented. Read current code rather than assuming the earliest M3 note's 15-entry/paged register describes M10 |
| M4 | Persistent assessment records, score breakdown/history, retry and export | Implemented in `TrainingRecordBook`, `LocalStorage` and editor setup; inherited by the latest desk |
| M5 | Northline branch finish, handover, desk guide, modal interaction and tab/monitor cues | Implemented in `BranchShift`, M5 setup and branch scene |
| M6 | Authored receipt/outflow citations, supervisor feedback and two sequential practice files | Implemented; M6 helpers remain in the latest architecture. M8 later changed how the transaction portion is scored |
| M7 | Inclusive custom min/max amount filters, usable dropdown sizing, retained navigation/scroll and durable-save progression | Implemented and verified. On-disk workflow results are **1,309 checks / 134 virtual pointer clicks at each resolution** |
| M8 | Select filtered, row deselection, batch pinning, folder transaction extracts, per-finding transaction links and 12-document/8-transaction link rubric | Implemented and verified. On-disk workflow results are **1,813 checks / 174 virtual pointer clicks at each resolution** |
| M9 | Home, file selection, independent game groups, one rolling Autosave, manual snapshots, resume and per-game/all-game history | Implemented and verified; 66 core tests at that stage, 980 combined workflow/reload checks and 126 pointer clicks |
| M10 | Right-click deletion with confirmation, inline title editing, ordinary Load Selected for Autosave, removal of separate Continue Autosave | Latest implemented and verified milestone; evidence detailed below |

Older ledger prose can be ambiguous about whether M7/M8 totals are per resolution or combined. The actual `result.txt` files inspected on 28 November establish the per-resolution numbers above. Do not combine test counts from different milestones into a claim about one current release.

### M10 execution evidence

| Evidence | Recorded result |
|---|---|
| `Builds/M10/build-result.txt` | `Succeeded; errors=0; warnings=0` |
| `Docs/TestEvidence/M10-1366/result.txt` | `PASS 488 checks, 81 pointer clicks, 1366x768` |
| `Docs/TestEvidence/M10-1366/reload-result.txt` | `PASS 211 checks, 9 pointer clicks, 1366x768` |
| `Docs/TestEvidence/M10-1920/result.txt` | `PASS 488 checks, 81 pointer clicks, 1920x1080` |
| `Docs/TestEvidence/M10-1920/reload-result.txt` | `PASS 211 checks, 9 pointer clicks, 1920x1080` |
| Core harness, recorded development run | 69 passed, 0 failed |

The four player-result files and build-result file were read during this handover task. The core count is corroborated by the conversation and milestone documentation; the harness was not rerun for this documentation-only task. These are virtual-input and state/render checks, not 1,398 independent user sessions. The M10 development run also reported no runtime exceptions and reviewed screenshots of rename, context menu, delete confirmation, pagination, records and restored investigation.

## 3. Development environment and Unity version

| Setting | Confirmed value / requirement |
|---|---|
| Development OS/shell | Windows, PowerShell; user timezone Asia/Hong_Kong |
| Editor | Unity **6000.3.27f1**, revision **672d562a42a7** in `ProjectSettings/ProjectVersion.txt` |
| Editor executable | `C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Unity.exe`; present at inspection |
| Standalone target | Windows x64, Mono backend (`Standalone: 0`) |
| Runtime UI | uGUI Canvas, TextMesh Pro and Input System UI module |
| Active Input Handling | `activeInputHandler: 1`, new Input System |
| Rendering | URP; milestone Windows builder explicitly selects Direct3D 11 |
| Window defaults for milestone builds | 1366x768, windowed, resizable, runs in background |
| .NET harness | `Tests/CoreTests.csproj`, target `net10.0`; no Unity runtime dependency |
| Installed SDK inspected | .NET SDK **10.0.401** at `C:\Program Files\dotnet\sdk` |
| Company/product settings | Company `FYP`; project asset product name `AML Investigation Trainer`; milestone builder temporarily uses `Northline AML Trainer` and restores the previous settings afterward |
| License | User reported a valid activated license; successful recorded builds followed. Current Hub login/license health was not rechecked |

Do not downgrade to Unity 2022 or silently upgrade the editor/packages. The current owner-approved pin was deliberate. The .NET 10 SDK is for the standalone Core test harness, not a claim that Unity's player uses .NET 10.

`ProjectSettings/EditorBuildSettings.asset` still lists the original `Assets/Scenes/Investigation.unity`. **A generic Build command may therefore build the old prototype.** `M10ProjectSetup.Build` supplies the M10 scene explicitly. Use the milestone builder for the current player.

## 4. Existing scenes, scripts, assets and folder structure

```text
REPO/
  AGENTS.md                         Cross-agent working agreements
  README.md                         Repository entry point
  .gitignore                        Root allowlist; academic/private files excluded
  AMLInvestigation/                  PROJECT
    Assets/
      Scenes/                       Original, SampleScene and M0-M10 scenes
      Scripts/
        Core/                       Pure C# domain, grading and persistence
        Unity/                      UI, input, adapters and opt-in diagnostics
      Editor/                       Reproducible milestone setup/build scripts
      Scenarios/                    ScenarioAsset instances for original/M2/M3/M4/M6/M8
      M1/Materials/                 Original bank material palette
      Settings/                     URP pipeline/renderers/volume settings
      TextMesh Pro/                 Imported TMP resources/fonts
      InputSystem_Actions.inputactions
      Resources/                    Existing resource folder; inspect before assuming contents
      TutorialInfo/                 Template assets retained
    Packages/manifest.json
    Packages/packages-lock.json
    ProjectSettings/
    Tests/                          .NET harness and PowerShell player runners
    Docs/                           Requirements, protocol, milestone notes and workflow
      TestEvidence/                 Local screenshots/result files, excluded from Git
    Builds/                         Local milestone players, excluded from Git
    Temp/                           Local logs, isolated fixtures and restore copies
    Library/, Logs/, UserSettings/  Generated/local data
  *.docx, *.pdf, document scripts    Existing academic material; preserve separately
```

### Scenes

The following scenes exist under `Assets/Scenes/`:

| Scene | Purpose |
|---|---|
| `Investigation.unity` | Original terminal-style L1/L2/practice prototype |
| `M0InputDemo.unity` | Independent input acceptance demo |
| `M1BankCounter.unity` | Seated desk interaction |
| `M2FirstCase.unity` | First case/paper UI |
| `M3Investigation.unity` | Ledger and requests |
| `M4Assessment.unity` | Assessment persistence/history |
| `M5NorthlineBranch.unity` | Branch/guide finish |
| `M6InvestigationDesk.unity` | Supervisor feedback, citations and practice files |
| `M7InvestigationDesk.unity` | Filter/navigation/progression improvements |
| `M8InvestigationDesk.unity` | Bulk transaction evidence |
| `M9HomeAndSaves.unity` | Home and save games |
| **`M10SaveManagement.unity`** | **Current scene with rename/delete and simplified load flow** |
| `SampleScene.unity` | Retained template scene, not the current game |

### Core implementation map

| File under `Assets/Scripts/Core/` | Responsibility |
|---|---|
| `Model.cs` | Serializable accounts, transactions, evidence, requests, rules, decisions, sessions/results |
| `ScenarioCatalog.cs` | Original L1, L2, documented-payment and invoice-inquiry teaching scenarios |
| `M3Ledger.cs` | Adds baseline A101 account history and provides combined ledger filtering |
| `LedgerAmountRange.cs` | Parses/validates inclusive monetary bounds |
| `M6Cases.cs` | Desk scenario variants and authored receipt/outflow pairs |
| `M8Cases.cs` | Current scenario/rule version and transaction-to-finding scoring |
| `PolicyEngine.cs` | Deterministic active rules, score components, action policy and explanatory feedback |
| `SessionController.cs` | Session lifecycle, evidence viewing, request/submission snapshots and event logging |
| `M2Investigation.cs` | Mutable investigation draft, links/pins, submission validation and capture/resume |
| `M6Supervisor.cs` | Scenario-aware score headings and supervisor explanations |
| `LocalStorage.cs` | Completed assessments, persistence/recovery, durable completion checks and CSV |
| `GameSave.cs` | Save/draft/view models, deep-copy helpers and restore validation |
| `GameSaveStore.cs` | Rolling/manual saves, backup recovery, metadata rename and isolated deletion |

### Runtime and editor implementation map

| File | Responsibility |
|---|---|
| `Unity/ScenarioAsset.cs` | ScriptableObject adapter; JSON deep-copy for runtime scenario isolation |
| `Unity/TerminalUI.cs` | Legacy original prototype, including network view; not the latest desk presenter |
| `Unity/M1DeskObject.cs` | Desk object identity/highlight |
| `Unity/M1DeskController.cs` | Physics picking, pointer/UI raycasts, panel open/close and focus guards |
| `Unity/M2CasePresenter.cs` | Main case UI, notebook, document pages, decision, feedback, file switching and save restore |
| `Unity/M3DeskTools.cs` | Ledger/filter/scroll/details and targeted request controls; capture/restore of ledger view |
| `Unity/LedgerColumns.cs` | Structured transaction-row text components |
| `Unity/TrainingRecordBook.cs` | Completed result persistence/retry/history/export, participant code and score card |
| `Unity/BranchShift.cs` | Guide, modal interaction, desk/tab/monitor cues; supports Home's handover-root reuse |
| `Unity/M8TransactionEvidence.cs` | Staging/batch pinning, folder extract, per-finding row links and UI view state |
| `Unity/M9HomeMenu.cs` | Home, game groups, manual/auto saves, load, progression, records and M10 management integration |
| `Unity/M10SaveEntry.cs` | Per-row right-click handling, title-end EDIT control and inline rename |
| `Unity/M0InputDemo.cs` | Separate historical input demo |
| `Unity/M1Diagnostics.cs`, `M2Diagnostics.cs`, `M3Diagnostics.cs`, `M9Diagnostics.cs` | Opt-in milestone diagnostics; **M9Diagnostics also tests M10** |
| `Unity/RuntimeSmoke.cs`, `RecordReloadProbe.cs` | Older callback smoke and record-reload checks; do not substitute for latest tests |
| `Editor/ProjectSetup.cs`, `M0ProjectSetup.cs` through `M10ProjectSetup.cs` | Milestone preparation/build generation |
| `Editor/M1BankGeometry.cs`, `M2PaperUI.cs`, `M6LedgerSetup.cs`, `M6FeedbackSetup.cs`, `M6PracticeSetup.cs` | Geometry/UI/specialized setup helpers |

Builder lineage matters: M10 opens the saved M9 scene and creates a separate M10 scene; M9 derives from M8; earlier builders derive from their prior scenes. Rebuilding an earlier milestone does not automatically regenerate the newest scene. Shared runtime script edits can also affect old scenes when replayed in the Editor even though already-built old players remain unchanged.

Current scenario assets used by the desk are `Assets/Scenarios/M8-M6-L1.asset`, `M8-P-CLOSE.asset` and `M8-P-REQUEST.asset`. Earlier `L1.asset`, `L2.asset`, `P-CLOSE.asset`, `P-REQUEST.asset` and M2/M3/M4/M6 variants remain. Asset filenames are not necessarily the runtime scenario ID; the current main ID is `M6-L1`.

The bank uses original primitive geometry/materials generated by the M1/M5 setup code. Existing materials include PaleOak, WarmWhite, Paper, Navy, Teal, Metal, Stone, Leaves, HoverAmber, Daylight and MonitorScreen. TMP resources include `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset` and its fallback. Existing URP settings include PC/Mobile renderers and pipeline assets, a default volume profile and global settings. Keep `.meta` files with assets and preserve serialized scene references/GUIDs.

## 5. Implemented features and current status

All entries below are **implemented and verified within the recorded M10 automated baseline**, except the explicit acceptance limitations.

### Investigation and evidence

- Open the computer, case folder or notebook from the seated view; close through Back to Desk/Esc. Guide/Home modals block background interaction.
- Computer pages: brief `0`, decision `1`, reply `2`, feedback `3`, ledger `4`, requests `5`, records `6`.
- A101 has 35 transactions, five initially available documents, and one support-request document initially locked. Document viewing is logged separately from analytical selection.
- Ledger filtering combines flow, channel and inclusive min/max HKD amounts; displays matching incoming/outgoing totals. Bounds support blank endpoints, grouping and cents. Invalid bounds retain the last valid results and show an error.
- Channel options are derived from the current case. A practice with only All channels and Transfer legitimately has two options; it is not necessarily the old filter bug.
- Select filtered stages all matching entries, including offscreen rows. Individual checkboxes remove rows; staged rows can survive filter changes. Pin selected merges without duplicates and clears staging.
- Pinned transaction extracts appear in the folder, three entries per page, preserving original IDs/counterparties/time/direction/amount/channel/narrative. This is a derived view, not a new independent source document.
- Notebook finding links have separate Documents and Transactions modes. Each finding has its own link set, with individual transaction links and Link/Unlink All Pinned. Unpinning removes that row's links; deselecting a finding clears its links.
- SELECT/SELECTED and LINK/LINKED replaced ambiguous `[X]` controls in the current evidence interface. Selected does not mean correct.
- Final submission requires a deliberate action, at least one finding and support for each selected finding. Structured choices are graded; optional notes are retained for human review.

### Requests, feedback and records

- Each authored request can be made once per attempt, returns a scripted reply and can reveal specific documents. It is nonterminal and stores a formative decision/evaluation snapshot.
- Only Close or Escalate completes an attempt. Submission snapshots are copied so subsequent UI changes cannot mutate the submitted choices through shared references.
- Supervisor feedback explains the applicable authored rules and the actual decision/evidence. Score cards show evidence/findings/decision/links.
- Completed records are persisted separately from game saves. A failed result remains in memory, surfaces retry and does not unlock the next file until successfully persisted.
- History supports This Game / All Games, still filtered to participant and current case. Export retains all stored assessment groups and writes CSV plus full JSON records; CSV text is escaped against formula interpretation.

### Home, progression and saves

- New Game starts at A101 with a new `GameId`. Progression is A101 → P301 → P401; successive files require durable completion of the preceding file for the same participant and game. Passing with a particular score is not required.
- **One rolling Autosave per participant** contains the latest unfinished investigation. Autosave overwrites its fixed slot; it does not accumulate new selectable files.
- **Save Game alone creates a new independent manual snapshot** with a GUID ID. Five visible rows per page are pagination, not a five-slot or six-slot limit.
- M10 has no separate Continue Autosave button. Select Autosave or a manual entry, then Load Selected.
- Loading manual progress or starting a new game warns before replacing an unfinished Autosave. Manual snapshots and completed assessments are retained.
- Autosave uses roughly one-second change checks and a short approximately 0.3-second dirty delay after relevant actions. Home, focus loss, pause, completion and normal quit flush. Unchanged serialized progress is not rewritten.
- Resume preserves attempt/game IDs, acquired/viewed evidence, requests and their snapshots, notes, selected findings/action, document/transaction links, pins and relevant view state. It does not replay requests.
- A snapshot whose `AttemptId` already has a completed assessment opens the final record read-only. It cannot resubmit/overwrite that result.
- Completion saves the assessment first and clears only the matching unfinished Autosave. It does not delete manual snapshots.
- Right-click a save row → Delete Save → confirmation. Its primary/recovery files are removed; unrelated saves and completed assessments remain.
- EDIT immediately after a title opens inline renaming. Enter commits; Esc or clicking away cancels. Names are 1–64 characters on one line. Rename updates `GameSave.Name`, preserving the ID, snapshot and timestamp; it does not rename the GUID-based physical path.
- Deleting the active Autosave on Home suppresses its recreation while Home remains open, including normal quit. Returning to the desk resumes rolling autosave; the confirmation explains this.

Physical mouse/keyboard acceptance, Alt+Tab/resize comfort on the owner's actual setup, and a second Windows machine without Unity remain **implemented but unverified acceptance conditions** for M10.

## 6. System architecture and data models

### Boundaries and flow

```text
ScenarioCatalog → M3Ledger → M6Cases → M8Cases
                               ↓ ScenarioAsset.CreateRuntimeCopy()
Unity controls → M2CasePresenter / M3DeskTools / M8TransactionEvidence
                               ↓
                       M2Investigation draft
                               ↓
                       SessionController
                               ↓
                         PolicyEngine
                         /          \
                  feedback       completed session
                                     ↓
                            TrainingRecordBook → LocalStorage → Attempts/

M9HomeMenu ↔ capture/resume draft + session + view
     ↓
GameSaveStore → Saves/          M10SaveEntry → rename / confirmed delete
```

Core contains no Unity references. Unity adapters inject JSON codecs and scenario copies. Tests compile the actual Core `.cs` files, not a separate reimplementation of the grader. The structured domain state is authoritative; displayed text and opened-document flags are not grading authority.

Models use `[Serializable]` classes and public fields to support Unity `JsonUtility`. The .NET test codecs use `System.Text.Json` with `IncludeFields=true`. Preserve serialization compatibility. In particular, do not reorder enum values or rename serialized fields without a migration decision.

### Main data contracts

| Model | Important fields / meaning |
|---|---|
| `ScenarioDefinition` | `Id`, `Version`, `RuleVersion`, title/brief/provenance, `IsNetwork`, `IsPractice`; account, transaction, evidence, request, reason, rule and policy lists; `RapidExamples`, `TransactionLinkRules` |
| `AccountData` | ID, name, occupation, monthly income, purpose, X/Y for legacy graph placement |
| `TransactionData` | ID, From, To, ISO-formatted Time, channel, narrative, double amount |
| `EvidenceData` | ID, title/body/source and `InitiallyAvailable` |
| `RuleData` | ID, reason ID, explanation/source; `Requires`, `Excludes`, supporting `Evidence` IDs |
| `ActionPolicy` | Activation requirements/exclusions, accepted dispositions/request IDs and explanation |
| `Disposition` | `Close`, `RequestInformation`, `Escalate`, in that existing enum order |
| `DecisionSubmission` | Action, request ID, notes, reason/evidence ID lists, `EvidencePair` list, cited receipt/outflow, pinned transaction IDs and `TransactionReasonLink` list |
| `InvestigationSession` | Game/attempt/participant/scenario/version IDs; UTC start/completion; completed/feedback flags; available/viewed/requested IDs, marks, events, request records, final submission/result |
| `RequestRecord` | Copied decision, formative evaluation and UTC timestamp; not another completed attempt |
| `EvaluationResult` | Evidence/Reason/Action/Pair scores, total, triggered rule IDs and feedback strings |
| `InvestigationProgress` | Copied session, current draft, `HasAction`, and `DeskViewState` |
| `DeskViewState` | Computer/document/finding/surface/feedback indices; direction/channel/amount filter values and text, applied bounds/error, selected row/scroll/request/hint, staged rows, extract/link pages and transaction mode |
| `GameSave` | `Format=1`, stable ID, display name, updated UTC, investigation progress |

`M2Investigation` keeps editable reasons/pins in sets and reason-to-evidence/transaction mappings in dictionaries. `Snapshot()` converts those into ordered serializable lists. Its nullable `Action` distinguishes no deliberate selection from Close. Because `DecisionSubmission.Action` defaults to the enum's first value, **`InvestigationProgress.HasAction` must remain explicit** during save/resume.

`SessionSnapshots.Copy` deep-copies sessions, decisions, request records, results and lists. Restore validates scenario/version IDs, GUIDs, participant, required data and references before changing live state. `M2Investigation.Resume(definition, progress, finalRecord)` reconciles a matching final record in preference to an earlier draft.

### Persistence layout and guarantees

The milestone standalone normally uses:

```text
%USERPROFILE%/AppData/LocalLow/FYP/Northline AML Trainer/
  Attempts/<AttemptId>.json                 Completed assessments
  Saves/p-<UTF8 participant bytes as hex>/
    autosave.json                          One rolling slot for that code
    <GUID>.json                            Explicit manual snapshots
    <entry>.json.bak                        One overwritten recovery copy per entry
  Exports/<timestamp-and-suffix>/           CSV and completed-record JSON exports
```

The project/older-player product name can instead produce `.../FYP/AML Investigation Trainer/`. Do not assume all build families share the same data directory or move data automatically. `Application.persistentDataPath`/`TrainingRecordBook.DataRoot` is the runtime authority.

Participant codes are 1–32 letters/digits/hyphens/underscores and are labels, not accounts. UTF-8 hex directory names distinguish uppercase/lowercase on Windows and avoid reserved names such as CON. Save IDs are `autosave` or validated GUID `N` strings. There is no encryption, tamper resistance or authentication.

`LocalStorage` accepts completed sessions, maintains a persisted-ID set, and makes repeat saves of a durable attempt idempotent. In-memory records that failed I/O do not count as durable completions. `GameSaveStore` writes unfinished saves, lists/recoveries, renames metadata and deletes only the selected entry's files.

Writes use a same-directory `.tmp`, a fixed `.bak`, then file copy/move and temp cleanup. Recovery restores a readable backup to the primary so the next save does not poison the backup with corrupt primary contents. This is recovery-oriented file persistence, **not a transactional database or a guarantee against every power-loss/concurrent-process case**. Deletion removes recovery copies first to prevent resurrecting a deleted slot.

`M9HomeMenu` compares serialized progress fingerprints to avoid unnecessary writes and suppresses autosave during state restoration. A parked view captured before closing the desk lets manual saves made from Home retain the investigation surface rather than merely save a closed-panel state. The `deletedAutosaveAttempt` guard prevents immediate regeneration after deletion while on Home.

### Lifecycle and interaction ordering

Relevant explicit execution orders are `M2CasePresenter` 50, `M8TransactionEvidence` 70, `BranchShift` 80, `M9HomeMenu` 90 and `M9Diagnostics` 110. Preserve initialization order and restore guards when changing these components. `TrainingRecordBook.Initialize()` is also called by the presenter before creating its initial case.

One EventSystem, the correct `InputSystemUIInputModule`, enabled action references and Canvas graphic raycasting are essential. Decorative graphics should not intercept clicks. Closing a reading panel suppresses same-click reopening of a world object; focus changes also suppress accidental interactions. Legacy behaviour is retained through optional presenter/Home references so earlier scenes can still use their original flows.

## 7. Important technical decisions and rationale

1. **Separate milestones and outputs.** Keep previous accepted scenes and players available. New UI is built from a saved predecessor into a new scene/output; it is not a destructive replacement of all historical assets.
2. **Stable domain IDs with explicit versions.** M7/M8 reused `M6-L1`, `P-CLOSE`, `P-REQUEST` for continuity; M8 sets both version fields to `M8.0`. M9/M10 change saves/UI, not grading. Old results retain their recorded version and are not recalculated. Draft restore rejects mismatched case/rule versions.
3. **Deterministic structured grading.** The FYP uses an auditable policy engine, not in-game LLM judgment. Free text is stored for human review. Opening cards, clicking, time spent or pinning alone do not prove understanding and earn no independent bonus.
4. **Transaction selection and analytical linking are separate.** Staging/pinning improves usability and creates a folder extract; marks require the correct transaction linked to the correct finding. This was explicitly requested by the user.
5. **Total marks stay 100.** The transaction feature subdivided the existing 20 link points into 12 document + 8 transaction points; it did not inflate the total or award a separate pin bonus.
6. **Requests are nonterminal.** Useful inquiries can inform a final decision, but their formative scores do not accumulate. Repeated/generic requests do not earn repeated or inappropriate credit. Main-case escalation need not wait for a request.
7. **Save progress separately from completed assessments.** Drafts do not masquerade as completed records; new games and save deletion do not erase assessment history. `GameId` separates game progression/history while `AttemptId` protects final submissions.
8. **One rolling Autosave, explicit manual snapshots.** The user corrected an initial multiple-slot interpretation: autosave must overwrite one latest unfinished slot, and only manual Save creates another entry. The intermediate six-slot proposal is superseded. Current manual snapshots are paginated without an arbitrary slot cap.
9. **Durable completion gates progression.** A saved result, rather than an in-memory success flag or passing score, unlocks the next file. Retry refreshes progression after successful persistence.
10. **Older draft snapshots cannot overwrite final work.** Loading a snapshot after its attempt was submitted resolves to the completed record, read-only. Starting New Game creates a new group instead of silently rewriting old outcomes.
11. **Rename is metadata, not identity migration.** ID-based paths stay fixed; snapshot and timestamp remain unchanged. This avoids broken references, extra slots and misleading reordered progress dates.
12. **Current UI has one load path.** M10 removes Continue Autosave, but the nullable legacy `Continue` reference/method remains in shared code to support older scenes. Do not remove compatibility code without checking those scenes.
13. **Local privacy boundary.** Keep participant exports, real customer data, credentials, generated players and unrelated academic files out of the source repository/AI prompts. The root allowlist and Unity ignores support this, but there is no remote backup yet.
14. **Editor licensing is legitimate local setup.** User activation plus the correct execution permissions resolved the build blocker. Do not bypass licensing or infer that the requested `unity-activate` repository was installed or became the solution.

## 8. AML scenario design and Policy Engine progress

### Current scenarios

| Runtime ID | Content and authored intent | Correct final path in current desk |
|---|---|---|
| `M6-L1`, A101 | Personal delivery worker, HKD 12,000 declared monthly income/personal spending; seven HKD 40,000 receipts and seven HKD 39,000 outflows 20 minutes later on 8 September; unsupported fee-for-passing-money explanation | Relevant profile, rapid and unsupported findings with evidence; internal Escalate |
| `P-CLOSE`, P301 | HKD 600,000 solicitor sale proceeds followed by documented property deposit; profile, counterparties, dates and amounts reconcile | Legitimate source/use finding, supporting documents and both transactions; Close |
| `P-REQUEST`, P401 | HKD 28,000 client receipt referencing INV-17; invoice initially absent, no rapid onward movement | Targeted invoice/payer request, reassess after reply, then legitimate finding and Close |

A101's 35 rows comprise T01–T15 plus B01–B20 baseline history: payroll, groceries, transit, utilities, rent, refunds and shared-meal payments. Alert rows are T01–T14; T15 is a separate salary receipt. There are seven authored matched pairs `(T01,T02)` through `(T13,T14)`. Routine entries exist so that indiscriminate selection is distinguishable from investigation.

M10 A101 document labels map to IDs in order: E1 customer profile, E2 account statement, E3 declared purpose, E4 customer explanation, E5 irrelevant branch-accessibility note, E6 supporting-record outcome revealed by the support request. E5 is not analytical support. Relevant request IDs are `support` and `occupation`; only support adds E6, and occupation confirmation does not resolve the material concerns.

### Policy evaluation

`PolicyEngine.Evaluate(scenario, session, submission)`:

1. Intersects acquired evidence with scenario-known IDs.
2. Activates rules whose `Requires` are all available and whose `Excludes` are all absent.
3. Derives unique expected evidence IDs, reason IDs and reason/evidence pairs from active rules.
4. Compares structured selections, using sets/deduplication so repeated choices cannot inflate marks.
5. Uses the **last applicable ActionPolicy** as the intended override, including the changed policy after the invoice reply.
6. Returns component scores, triggered rules and explanations. It does not use UI labels, free-text interpretation or viewed flags as analytical authority.

| Component | Maximum | Current deductions/conditions |
|---|---:|---|
| Evidence | 25 | Proportional correct expected evidence; irrelevant/unavailable choices cost 5 each |
| Findings | 25 | Proportional correct expected reasons; unsupported reasons cost 10 each |
| Decision | 30 | Appropriate authored disposition; targeted request ID also checked for formative request evaluations |
| Document links | 12 | Proportional valid expected pairs; invalid/unselected pairings cost 5 each |
| Transaction links | 8 | Authored finding-group support; incorrect transaction-to-reason links cost 2 each within this component |
| Total | 100 | Components clamped; proportional rounding uses `MidpointRounding.AwayFromZero` |

The original engine used 20 document-link points; M6 introduced row-citation support; M8's transaction rules select the current 12+8 mode. Preserve those compatibility branches unless a deliberate migration is approved.

For A101, the 8 transaction points are two four-point support groups. Profile requires at least one alert transaction. Salary B01/T15 can be linked for comparison, but salary alone does not satisfy profile inconsistency. Rapid movement requires both sides of an authored pair linked to the rapid finding. Routine unrelated entries or links to unsupported finding groups incur penalties. In each practice, the legitimate finding requires all its authored transaction IDs to be linked. Merely pinning all entries does not score; linking all 35 entries to every finding does not maximize marks.

### Rule traceability

- A101 `L1-R1`: profile with L1-E1/E2/E3; `L1-R2`: rapid with E2; `L1-R3`: unsupported with E4; `L1-R4`: unsupported with E6, activated only after acquisition.
- P301 `PC-R1`: legitimate with PC-E1/E2; Close.
- P401 `PR-R1`: gap with PR-E1/E2 while PR-E3 is absent; targeted `invoice` request. `PR-R2`: legitimate with PR-E1/E3 after reply; Close. A generic address-copy request does not resolve this gap.
- Repeated rules under the same reason are merged for reason scoring; unique evidence/pairs still contribute separately.

### Original network Level 2

`ScenarioCatalog` also implements `L2`: five visible accounts A201–A205 and 30 inter-account transactions over six cycles. Per cycle: A201→A203 30,000; A202→A203 30,000; A203→A204 35,000; A203→A205 24,000; A204→A205 34,000. Customer-profile mismatch, repeated short-delay routing, shared contact/device corroboration and unsupported trading rationale support internal review.

Cash funding and later virtual-asset onward movement are prewritten evidence memos, **not additional graph edges**. Timing/shared devices/contact information support hypotheses, not proof of common ownership. The graph exists in the original implementation; extending the M10 desk to it requires approved architecture and integration, not just adding an L2 button.

### Developer answer key for the interrupted full-marks question

The existing `Tests/M8Tests.cs` includes an A101 100/100 path without making a support request:

```csharp
var m = new M2Investigation(M8Cases.Create("M6-L1"), "M8-TEST");
foreach (var id in new[] { "L1-E1", "L1-E2", "L1-E3" })
    m.ToggleLink("profile", id);
m.ToggleLink("rapid", "L1-E2");
m.ToggleLink("unsupported", "L1-E4");
m.PinTransactions(new[] { "T01", "T02" });
m.ToggleTransactionLink("profile", "T01");
m.ToggleTransactionLink("rapid", "T01");
m.ToggleTransactionLink("rapid", "T02");
m.ChooseAction(Disposition.Escalate);
m.TrySubmit(out var message); // Existing test asserts total == 100.
```

In the UI: link profile to E1/E2/E3, rapid to E2, unsupported explanation to E4; pin T01 and T02; link T01 to profile and T01+T02 to rapid; choose Escalate. Do not select the “large payment proves criminal activity” reason or irrelevant E5. **If support was requested and E6 acquired, also link E6 to the unsupported finding** because its rule becomes active. Opening documents or writing longer notes alone adds no points.

For P301, legitimate links to PC-E1/E2 plus both PC-T1/PC-T2, then Close. For P401, request invoice INV-17/payer relationship, remove the obsolete gap finding/links, use legitimate links PR-E1/E3 plus PR-T1, then Close. These practice recipes follow the authored rules; distinguish them from the explicitly asserted A101 unit-test example above. Do not coach main-case answers during formal participant evaluation; the study protocol requires neutral operating instructions.

### AML source boundary

`Requirements-and-rules.md` and `ScenarioCatalog.Guidance` reference HKMA's 2023 transaction-monitoring/screening/STR guidance, section 2.1:
`https://www.hkma.gov.hk/media/eng/doc/key-information/guidelines-and-circular/2023/20230209e2a2.pdf`.

This is the project's existing reference for a review/enquiry/documented disposition workflow. This handover does not revalidate that source or claim universal regulatory cutoffs. Twenty minutes, HKD 40,000 and the educational weights are invented scenario settings. Domain/supervisor review and precise public-case provenance remain verification work.

## 9. Previously encountered errors and solutions

| Problem / observation | Resolution and lesson |
|---|---|
| Unity Hub “Get a free license” did not react; screenshot showed old Hub 3.3.6; older editors remained installed | User asked about update/uninstall and later confirmed a working license. Exact updated Hub version and final removal of older editors are not established. Keep the pinned working editor |
| Missing Editor license, including an M0 build exit 198 | User reactivated/obtained a license; subsequent milestone builds succeeded. License state must be checked on a new machine |
| Read-only database / Package Manager could not connect to `Upm-28996` after 30 seconds; build exited 1 | After activation and approved execution outside restricted tooling, normal build succeeded. Final builds did not rely on `-noUpm` |
| User requested trying `https://github.com/mob-sakai/unity-activate` | Request is historical; successful installation/use as the solution is not verified. Do not claim CI activation is configured |
| Early prototype UI was reported unresponsive despite smoke-test success | Original RuntimeSmoke invoked callbacks directly and did not prove hit testing/input. Independent M0 input demo and later stable scene controls/real Input System event tests replaced that false assurance |
| Windows `File.Replace` denied in restricted persistence tests | Changed to same-directory temp + backup + copy/move; tests cover retry/recovery. Do not overstate this as database-level crash atomicity |
| Failed result in memory unlocked progression too early | M7 uses persisted completions; retry refreshes progression only after success |
| Filter had only fixed amount thresholds / dropdown truncation | M7 adds min/max fields, validation with last-valid results, up-to-eight-row dropdown sizing and scrollbar. Channel count still reflects each scenario |
| Original document/extract navigation could retain transaction-extract mode | Explicit document navigation clears `ExtractOpen`; authored documents and TX extract remain independently accessible |
| `[X]` was confused with an error/wrong answer | M8 uses SELECT/SELECTED and LINK/LINKED labels, with selection separate from correctness |
| Selecting/pinning transactions one at a time was cumbersome | M8 stages filtered results, supports deselection and batch pinning, then links individual rows to reasons |
| Hidden player windows yielded black screenshots while state checks passed | Player harness uses a visible window for rendered-frame review and asserts non-black screenshot content |
| Same-click panel close reopened a desk object; focus/modal risks | Desk controller suppresses immediate reopening and respects UI raycasts/modal state; guide/Home block background interaction |
| Home could discard the investigation view when saving a manual snapshot | M9 parks the pre-close view and uses it for Home captures; deep snapshots preserve the rest of draft/session state |
| Loading an old draft after completion could allow final-result overwrite | M9 reconciles matching AttemptId to durable final record and restores read-only; LocalStorage treats durable IDs idempotently |
| Participant codes differing only in letter case could collide on Windows folders | M9 encodes exact UTF-8 code bytes as hex; core regression test covers isolation |
| Save row/pager and reader-header buttons overlapped | Layout anchors adjusted; later player diagnostics add geometric non-overlap checks and screenshot review |
| Synthetic pointer click did not release correctly | Explicit `MouseState.WithButton(button, false)` release events fixed the test driver. This was a harness fault, not proof that production buttons were broken |
| Pagination assertion expected Previous after creating newest manual save | Test corrected to expect Next because new saves sort to the first page |
| Inline empty-title test only Ctrl+A-selected existing text | Harness now sends Backspace before typing, so the empty-input validation is actually exercised |
| Core harness emits CS7022 for `M6Cases.Main()` alongside a top-level test entry point | Known nonblocking .NET test-compile warning; distinct from the Unity player build's zero warning report |

Some historical font/label clipping and missing-ellipsis-glyph warnings were reported in early milestones. M10 screenshots were reviewed, but do not assume unrestricted fonts, language support or arbitrary resolutions have been validated.

## 10. Current bugs, limitations and unfinished features

### Confirmed current limitations

- No unresolved blocking M10 defect is documented in the final recorded test runs. This is not an exhaustive audit or new runtime acceptance on 28 November.
- Latest desk lacks network Level 2 integration. Main/practice flow exists, but the two-level FYP objective is not fully represented in M10's presentation.
- Physical input, resize/focus comfort and no-Editor second-machine distribution remain unverified for the latest release. M0/M1 user acceptance does not certify M10.
- Autosave is periodic and flushes on normal lifecycle events; forced process termination/power loss can lose recent changes. There is no cloud backup, process-concurrency coordination, encryption or tamper resistance.
- Current scores are deterministic selections over fixed authored content. No semantic note grading, live evidence acquisition, NPC conversation, adaptive case generation or external AML decision service exists.
- Home's direct Records route expects a usable current/known game context; it can show a message for older-only records. All Games is participant/case history scope, not a global all-cases research dashboard. Exports include retained records more broadly.
- Save/rename/delete errors are reported conservatively. Malformed files with no valid backup are skipped; unsupported draft versions are rejected. There is no general version migration tool.
- Editor default build-scene configuration still points at the original scene. Milestone builders are required for reproducible current output.
- Source is not committed/pushed at the inspected baseline. Local restoration copies and generated build directories are not durable remote version control.

### Documentation issues to avoid propagating

`Docs/Verification.md` retains an old “no mid-level resume” limitation and an old acceptance table beneath an explicit correction. M9/M10 supersede the resume limitation, and the historical smoke checks were callbacks, not physical input. The game README also mixes original-prototype instructions with latest-desk instructions. Read the scoped milestone notes and code before using a historical instruction.

The M7/M8 result files establish per-resolution counts; some short ledger/chat summaries can be read as combined totals. Always state the aggregation explicitly. Old milestone acceptance gates such as “do not begin M2” are historical and were superseded by later user authorization.

### Implemented but unverified

- Clean-checkout regeneration with the exact current package/editor baseline; current recorded builds were from the existing local project.
- Current physical hardware input acceptance, alternative monitors/scaling/accessibility needs and second-machine deployment.
- Current Hub version/license/session health, exact status of older installed editors, CI/headless activation, and whether any source archive/remote was completed.
- Domain validity of the educational grading rubric and transfer of learning to actual banking work.

### Designed but not implemented

- Formal study procedure, alternate knowledge-test forms, custom usability questionnaire and analysis/reporting template are written in `Study-protocol.md`; recruitment, approved execution and actual study results are not implemented outcomes.
- The overall two-level desk experience remains an integration design task: a network implementation exists elsewhere, but no approved detailed M10 integration architecture has been delivered.
- The multi-AI research → architecture → implementation handoff process is documented. Automated orchestration, shared agent queues, CI gates or a running multi-agent service have not been demonstrated.

### Proposed but not approved

- Choosing whether to prioritize additional Level 1 polish or integrate L2 into the newest desk, with a new acceptance specification.
- Additional cloud accounts/saves, bank integrations, in-game generative AI, leaderboards, multilingual releases, broad refactors or changed scoring weights.
- Creating/pushing a private GitHub remote, publishing players or uploading study/customer data. A backlog entry is not upload approval.
- Treating proposed pilot/formal participant counts as recruited or treating game scores as validated learning gains.

## 11. Dependencies and configuration requirements

Keep `Packages/manifest.json` and `packages-lock.json` together. Current manifest pins include:

| Package | Version |
|---|---|
| `com.unity.render-pipelines.universal` | 17.3.0 |
| `com.unity.inputsystem` | 1.20.1 |
| `com.unity.ugui` | 2.0.0 |
| `com.unity.test-framework` | 1.6.0 |
| `com.unity.pipeline` | 0.9.0-exp.1 |
| `com.unity.ai.navigation` | 2.0.16 |
| `com.unity.collab-proxy` | 2.13.6 |
| `com.unity.ide.rider` | 3.1.0 |
| `com.unity.ide.visualstudio` | 2.0.26 |
| `com.unity.multiplayer.center` | 1.0.1 |
| `com.unity.timeline` | 1.8.13 |
| `com.unity.visualscripting` | 1.9.12 |

These pins were inspected in the current manifest on 28 November; the manifest and lock file remain the authority when restoring. Built-in Unity modules include UI/UIElements, JSON serialization, physics, screenshot/image conversion, audio/video, networking and other template modules. Presence of AI Navigation, Multiplayer Center, Timeline, Visual Scripting or web-request modules does **not** mean those game capabilities are implemented. No new dependency was added for M9/M10 save features.

Input configuration uses `Assets/InputSystem_Actions.inputactions` and an EditorBuildSettings Input System configuration reference. Preserve the one-EventSystem UI wiring and scene-authored controls. TMP essentials and the referenced font assets must import; UI is uGUI rather than a UI Toolkit migration.

`M2ProjectSetup.BuildWindows` sets the milestone product name, window defaults and D3D11, calls `BuildPipeline.BuildPlayer` for one explicitly supplied scene, writes the build-result report and restores the previous player settings in `finally`. M10's builder delegates to it.

Normal dependency restoration/builds may require approved network/filesystem access and a working Unity license. Do not “fix” a tool permission/UPM startup failure by changing package versions or replacing the Unity pin. Inspect the actual log first. No new build, install, publication or remote action was performed for this handover.

## 12. Next development tasks in priority order

These priorities reconcile the existing `Docs/TASKS.md` with the owner's requested Gemini/Claude/Codex workflow. They are handoff recommendations and do not silently authorize a new feature or deployment.

| Priority | Work / lead | Acceptance condition and authority |
|---|---|---|
| P0 | Preserve/review a source baseline — Codex, owner | Completed: reviewed source/docs/.meta/package paths, excluded generated and unrelated files, and pushed the initial `main` baseline through `8709260`. Recheck the exact diff before every future push. |
| P0 | Reproduce current M10 baseline — Codex | In an authorized checkout, run Core suite, explicit M10 Unity build and isolated two-resolution player/reload runner. Record editor/package versions and results; no use of real saves as corruption fixtures |
| P0 | Reconcile this comprehensive handover with canonical project docs — owner/Codex | Completed in the GitHub Desktop clone: this comprehensive text now occupies `HANDOVER.md`; the duplicate `HANDOVER_FULL.md` is removed. The original workspace snapshot is preserved. |
| P1 | Answer the interrupted full-marks question — Codex | Give a scenario-specific UI walkthrough from section 8/current code, including the E6-after-request condition and correct transaction pairs; no scoring changes |
| P1 | Latest-release physical/external acceptance — owner with Codex support | Real click/right-click, typing, Enter/Esc, scrolling, Alt+Tab, resize, modal blocking, save/load/rename/delete, normal quit; run the complete Windows folder on a machine without Unity |
| P1 | Choose next playable milestone — Gemini explores, Claude plans, owner selects | Compare desk polish and L2 integration; define scope, file list, data/save compatibility, rule provenance and testable criteria before implementation |
| P1 | If approved, integrate network investigation into latest desk — Claude then Codex | Handle multiple accounts, graph routes, marks, filters, reason/document layouts, supervisor feedback, game-scoped progression and resume. `M3Ledger.Filter` currently uses `Accounts.Single()` and cannot simply accept L2 |
| P2 | AML content/rubric/source review — Gemini, supervisor/domain reviewer | Verify public-case provenance/guidance and educational rationale; keep facts separate from fictional details; owner approves any scenario/rule changes and version/migration plan |
| P2 | Study readiness and evaluation — owner/research lead | Approve consent/privacy/retention, pilot forms and independent measures before recruiting. Collect real results before writing findings |
| P2 | Remote/CI/distribution hardening — owner, Claude, Codex | Approve private remote and upload scope; establish baseline commit first. Clean-checkout/CI/editor activation/packaging are future verification, not existing guarantees |

The written study suggests 2–3 pilot participants, then 12–20 students/general users and a 30–40 minute procedure, with counterbalanced A/B knowledge forms scored out of 12, custom questionnaire and observations. These are **planned targets**, not approved recruitment or collected results. The questionnaire is explicitly not validated SUS. Keep pilot/formal data separate and do not claim superiority, workplace transfer or professional competence from a small uncontrolled convenience sample.

## 13. Relevant code snippets, commands and file paths

### Key APIs for the next implementer

```csharp
// Core policy and investigation boundaries; existing signatures.
EvaluationResult PolicyEngine.Evaluate(
    ScenarioDefinition scenario, InvestigationSession session,
    DecisionSubmission submission);

InvestigationProgress M2Investigation.CaptureProgress();
M2Investigation M2Investigation.Resume(
    ScenarioDefinition definition, InvestigationProgress progress,
    InvestigationSession finalRecord = null);

bool GameSaveStore.SaveAutosave(GameSave save);
bool GameSaveStore.SaveManual(GameSave save);
List<GameSave> GameSaveStore.List(string participant);
bool GameSaveStore.Rename(string participant, string id, string name);
bool GameSaveStore.Delete(string participant, string id);
bool GameSaveStore.ClearAutosave(string participant, string attemptId);

bool LocalStorage.HasSavedCompletion(
    string participant, string scenario, string gameId = null);
bool LocalStorage.HasSavedAttempt(string attemptId);
```

These are signature references, not a complete compilable class. Interfaces `IRecordCodec` and `IGameSaveCodec` supply Encode/Decode for their respective models. Do not merge the completed-record codec/store with the unfinished-save store merely because both serialize JSON.

### Core tests

The following commands are for an agent with authorized write access to `PROJECT`, since SDK/test execution creates `bin`, `obj` and temporary fixtures. They were **not executed as part of this handover**.

```powershell
$project = 'C:\Users\tc\Documents\GitHub\FYP-AML-Training-System\AMLInvestigation'
dotnet run --project (Join-Path $project 'Tests/CoreTests.csproj') -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }
```

The harness includes `Program.cs`, `M2Tests.cs`, `M6FeedbackTests.cs`, `M8Tests.cs`, `M9Tests.cs` and production `Assets/Scripts/Core/*.cs`. M10 save-management tests live in **M9Tests.cs**, not a separate M10Tests file. Recorded result is 69/0. CS7022 can appear as noted in section 9.

### Explicit M10 build

```powershell
$project = 'C:\Users\tc\Documents\GitHub\FYP-AML-Training-System\AMLInvestigation'
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Unity.exe'
New-Item -ItemType Directory -Force (Join-Path $project 'Temp') | Out-Null
$build = Start-Process -FilePath $editor -WorkingDirectory $project `
    -WindowStyle Hidden -Wait -PassThru -ArgumentList @(
        '-batchmode', '-nographics', '-quit',
        '-projectPath', ('"{0}"' -f $project),
        '-executeMethod', 'M10ProjectSetup.Build',
        '-logFile', ('"{0}\Temp\M10-build.log"' -f $project)
    )
if ($build.ExitCode -ne 0) { throw 'M10 build failed; inspect the build log' }
Get-Content -Raw (Join-Path $project 'Builds/M10/build-result.txt')
```

Successful report must be current and say `Succeeded; errors=0; warnings=0`; a stale previous report is not proof of a new build. On this system a bare `& Unity.exe ...` could return while the GUI process continued; `Start-Process -Wait -PassThru` is the reliable build-completion pattern used in development.

### Player/reload tests

```powershell
& (Join-Path $project 'Tests/RunM10.ps1')
# Optional focused resolution during development:
& (Join-Path $project 'Tests/RunM10.ps1') -Widths 1366
```

`RunM10.ps1` delegates to `RunM9.ps1 -Milestone M10`. It runs the existing M9 diagnostic flags against the M10 player:

```text
--m9-diagnostics <evidence-output-folder>
--m9-reload <evidence-output-folder>
--record-test-root <unique-generated-fixture>
-screen-width <1366 or 1920> -screen-height <768 or 1080>
-screen-fullscreen 0 -logFile <log-path>
```

Thus a `[M9]` log prefix or `m9-diagnostics` filename in an M10 run is expected. The runner creates a unique fixture in `Temp/M10-tests`, deliberately corrupts **that fixture's** Autosave primary before reload, verifies backup recovery, checks file timestamps and requires process exit 0/PASS results. Never point these destructive recovery checks at real player data. `--record-test-root` is honored only alongside recognized diagnostic/reload flags; supplying it alone does not redirect ordinary player saves.

Latest logs: `Temp/M10-build.log`, `Temp/M10-tests/<width>-m9-diagnostics.log`, `<width>-m9-reload.log`. Evidence: `Docs/TestEvidence/M10-1366/` and `M10-1920/`, including `home-empty.png`, `rename-inline.png`, `save-context.png`, `delete-confirm.png`, `manual-saves.png`, `home-completed.png`, `records-all-games.png`, `reloaded-investigation.png` and result text files.

Older `RunRelease.ps1` accepts only M4/M5/M6; `ArchiveMilestone.py` supports only M3.2/M4/M5/M6. Do not assume they package or test M10. M10 distribution requires the complete `Builds/M10/Windows` directory, including its `_Data`, UnityPlayer DLL and Mono runtime files; copying only the EXE is insufficient.

### Local restore points and documentation

Existing local restore directories include `Temp/restore/M7-before`, `M8-before`, `M9-before`, `M10-before`. They are convenience rollback material, excluded/generated and not a substitute for version control.

Key existing files:

- [Actual project README](../README.md)
- [Current scene](../Assets/Scenes/M10SaveManagement.unity)
- Current player after building this clone: `../Builds/M10/Windows/Northline-M10.exe`. The historical M10 player is in the legacy development copy; builds are excluded from Git.
- [Policy engine](../Assets/Scripts/Core/PolicyEngine.cs)
- [Current scenario/rule factory](../Assets/Scripts/Core/M8Cases.cs)
- [Draft and resume implementation](../Assets/Scripts/Core/M2Investigation.cs)
- [Save store](../Assets/Scripts/Core/GameSaveStore.cs)
- [Home and save management](../Assets/Scripts/Unity/M9HomeMenu.cs)
- [Current build generator](../Assets/Editor/M10ProjectSetup.cs)
- [Implementation ledger](Implementation-ledger.md)
- [M10 notes](M10-save-management.md)
- [M9 save semantics](M9-home-and-saves.md)
- [M8 scoring/evidence notes](M8-transactions.md)
- [Requirements and rules](Requirements-and-rules.md)
- [Study protocol](Study-protocol.md)
- [AI workflow](AI_WORKFLOW.md)
- [Shared backlog](TASKS.md)

Academic variants in the legacy OneDrive development copy include `25017438d_FYP_Proposal_Implemented.docx`, APA7-with-figures and IEEE summary/proposal variants, a flow diagram, preview PDF and document-generation scripts. Their coexistence does not establish a single current submission format. Preserve all variants and verify with the owner which academic document is authoritative before editing. None was edited for this handover.

## 14. Information still requiring verification

1. **Current run baseline:** no fresh Core/Unity/player run was performed on 28 November. Reproduce the recorded M10 baseline after a checkout, source change or environment change.
2. **Reproducible source control:** the initial baseline was committed and pushed through `8709260`; the owner accepted the repository's Public visibility. A clean checkout build has not yet been verified.
3. **Latest physical and external acceptance:** real device hit testing/focus/text, right-click and title editor, normal exit/error handling, full-folder distribution and a no-Editor Windows machine.
4. **Legacy compatibility:** historical M0–M9 players exist, but their scenes have not all been rebuilt/replayed against today's shared scripts. M10 does not prove every legacy interaction remains compatible.
5. **L2 integration specification:** agree whether it is the next task and design multi-account filtering, graph evidence, marks, score rules, save/view schema and progression. Existing single-account helpers must be adapted deliberately.
6. **Save edge cases:** general schema migrations, extreme/damaged data, disk-full/power-loss behaviour, simultaneous game processes, very long/localized text and uncommon display scaling are not exhaustive guarantees of the current tests.
7. **Runtime storage location:** Editor versus milestone versus original-player product names differ. Verify the actual data root before diagnosing missing saves or proposing a migration; do not inspect/export real participant records unnecessarily.
8. **Licensing/Hub setup:** current Hub version/account health, older-editor uninstallation and automated activation status are not established by the successful historical build.
9. **AML provenance and rubric:** confirm public sources, case naming, educational simplifications and domain/supervisor acceptance. Existing code references are not a current legal/regulatory verification.
10. **Research approval/results:** consent, privacy/retention, participant recruitment, pilot, test comparability, custom questionnaire validity, independent scoring and actual analysis remain research work. No results may be invented from templates.
11. **Academic deliverable:** owner must identify the final proposal/report variant and citation style; do not assume the game-code baseline approves edits to synced or academic documents.
12. **Standing automation:** the conversation requested continuing FYP work when credits are available, historically on Sunday/Monday/Saturday at 01:18, with automation ID `credit-fyp-game-dev`. Current enabled state/schedule was not inspected. Do not recreate/change it or treat a heartbeat as approval for arbitrary new scope.

### Multi-agent continuation contract

The requested Gemini/Claude/Codex division is an **approved working intention**, supported by existing workflow documents; it is not an implemented distributed agent platform.

- **Gemini:** return sourced research, divergent options and tradeoffs. Mark real case facts, fictional teaching choices and proposed changes separately.
- **Claude:** turn an owner-selected option into an actionable specification with affected files, state/data contracts, compatibility/version decisions, risks and measurable acceptance criteria. Do not label a design as shipped.
- **GPT/Codex:** inspect current files/status, implement only the authorized task, preserve old milestones/data, test the actual code/player with isolated fixtures, and update evidence/handover with exact changed paths and remaining limits.
- **Owner:** selects scope and research direction, approves publication/remote changes and scoring/study changes, and provides physical/user acceptance.

Every next handoff should include the actual branch/commit when one exists, objective, approved decisions, changed files, build/rule/save versions, exact test commands/results, physical versus virtual-input boundary, unresolved risks and next acceptance gate. Use the repository documents plus evidence as shared context; no new agent should need this conversation to identify the current M10 baseline or the work that remains.

</details>
