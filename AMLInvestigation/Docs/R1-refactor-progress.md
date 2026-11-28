# R1 execution ledger — 2026-11-28

Architecture stage1 checkpoint19c50b8 (source baselineee9b281). Project leader reviewed the architecture/plan and approved **R1 only**. R2 stays backlog. Owner's direct architecture/refactor/push request and target branchM12 were verified in the Project leader conversation. Later selective push is authorized after R1/regression. Actual external-filesystem operations may still need tool permission. No force push or main push. Unknown Notebook miss is deferred, no investigation expansion.

**Current status:** R1 implementation, target characterization and M9–M12 regression are complete. No player/Editor process is being awaited. Next: commit R1, update the architecture snapshot, integrate both reviewed histories and push only M12. Final results: R1-restore-refactor.md. Earlier phase notes below are historical, not pending work.

## Execution plan

1. Add opt-in **restore contract** checks, without world-pointer probes, and run them against current pre-refactor implementation (passing characterization). Verify invalid load leaves live Case/GameId/view unchanged; normal draft restore keeps no action/notes/pins/view; completed canonical record overrides old draft; existing public RestoreFile wrapper preserves semantics.
2. R1: Home.LoadSave prepares one candidate via Presenter, then applies it inside the same applying try/finally. Preserve public RestoreFile wrapper and BeginRestore/finally EndRestore. Only Home/Presenter production behavior-neutral refactor; do not alter Core/JSON/scenario/scenes/fields/Start ordering.
3. Run same target checks, Core96 and protected27 hashes. Rebuild saved M9/M10/M11/M12 scenes without regenerating them; relevant workflow/reload at1366/1920, both motion modes for M11/M12. No new repeated Notebook investigation.
4. Whole-change source review; update architecture snapshot/results/handoff. Commit R1 locally before integration.
5. Re-fetch remote and import other clone main to local tracking ref. Preserve ca2040b and current origin/M12. Create codex/m12-delivery in existing worktree, merge reviewed histories and resolve HANDOVER content (remote consolidated/deleted FULL; local M12 new scope; ca portable-path changes). Verify both ancestry gates, allowlist/tracked+history exclusions/links. Normal push HEAD:refs/heads/M12 only; verify remote SHA and main unchanged.

## Current facts

- Remote fetch in stage1: origin/main=origin/M12=b5c48857cb8b2a317c46cfc7337e2196e8a02bab; other clone mainca2040b; merge-base8709260. Source HEADee9b281 had7 local-only vs1 remote-only commits. Stage1 docs now19c50b8.
- Worktree common dir remains old OneDrive repository. Other clone C:/Users/tc/Documents/GitHub/FYP-AML-Training-System is a distinct object store. Fetch may update remote refs but never reset either main.
- Tests/evidence must stay in isolated fixture paths; durable evidence/logs outside Unity Temp. Builds/Library/Temp/TestEvidence/real saves/academic-private files excluded from Git publication.
- R1 source/test results are recorded below; the ledger began before those runs.

## Characterization setup

First target run (before-refactor) reached final-result setup but failed because the fixture selected no finding/supporting link; M2Investigation.TrySubmit correctly rejected it. Source inspection identified that precondition. Added one available document-to-finding link to the synthetic fixture before submission, without changing production code/guards. Preserve failed run; rerun under a new phase name. This is a test-fixture correction, not a product RED→GREEN claim. Other invalid-load/draft-restore checks had passed before that setup failure.

Corrected before-refactor-valid run passed26 checks/1 virtual click at1366×768. No world-pointer calls. Baseline build0/0. Implemented R1: internal Presenter.PrepareFileRestore returns the validated candidate; Home holds it before applying/live changes and calls internal ApplyFileRestore inside unchanged applying try/finally. Existing public RestoreFile delegates prepare→apply, preserving old callers and focus restore finally. Core/schema/scenes/serialized fields untouched. Awaiting post-refactor target/regression results.

Post-refactor target passed the same26 checks/1virtualclick at1366×768. Core96/0, protected27+pin pass. Fresh-context read-only r1_review found no source blockers; confirmed preflight/applying/finally/public-wrapper/final-record ordering and fixture isolation. Review ran no tests. M12 after-build0/0; saved M9/M10/M11 builds are running sequentially via CLI methods R1ProjectVerification.BuildSavedM9 / M11Phase0Verification.BuildM10Baseline / M11ProjectSetup.BuildSaved, logs Docs/TestEvidence/R1-regression/<milestone>-build.log. Current exec session50517. Do not start another Editor until it finishes.

Saved-build session50517 completed successfully: M9/M10/M11 each BuildReport0errors/0warnings. No Editor running; lowercase unity process was the CLI, not an Editor. Regression session67551 is active: RunM9.ps1 → RunM11Phase0.ps1 → RunM11.ps1 (reduced) → RunM11.ps1 -MotionOn → RunM12.ps1 → RunM12.ps1 -MotionOn. M9 both resolutions292workflow/55clicks and200reload/9; M10 both488/81 and211/9 already passed. M11 reduced1366workflow706/55 passed, remaining suites ongoing. Prior result text files were preserved under Docs/TestEvidence/R1-regression/pre-refactor-results. Wait for67551; do not launch another player/Editor concurrently.

Regression complete: session67551 passed M9/M10 and all M11 modes/reload/recovery, plus M12 reduced; M12 animated1366 stopped before world input because native Application.isFocused=false. Preserved failed result/log in R1-regression/discarded-native-focus; a single bounded rerun of the same animated group (session35153) passed both1366/1920 workflow298/54 and reload9/0. No guard/source/test-strategy changes, no expanded Notebook investigation. Final per-resolution results: M9 292/55+200/9; M10 488/81+211/9; M11 reduced706/55 oranimated703/54 +reload63/6+recovery65/6; M12 reduced293/50 oranimated298/54+reload9/0. All4 build reports0/0; accepted result manifest outside Temp. Ready for local R1 checkpoint, architecture update and reviewed Git integration.
