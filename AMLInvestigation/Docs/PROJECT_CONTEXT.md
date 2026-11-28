# Project context — baseline 2026-11-28

## Objective

An FYP serious-game prototype for training frontline banking staff to assess AML alerts through simulated investigations, reasoned decisions, deterministic feedback and auditable learning records. Public Hong Kong cases inform scenario design; simulated customer, transaction and evidence data must not be represented as real bank data.

## Scope

- Offline, English-language Windows training prototype made with Unity and C#.
- Inspect profiles, transaction histories and supporting evidence; cite evidence, pair it with findings, request specific information and submit an appropriate decision.
- Rule-based grading assesses structured investigation choices with explanatory feedback. Free-text notes are not automatically graded.
- Learning records and save slots are local. Escalation means internal review, not filing an STR. This is not a production AML monitoring or legal decision system.
- The research proposal envisioned individual and linked-account investigation. The original prototype includes Level 2 network investigation; the latest M12 desk (with M10/M11 preserved) focuses on its existing Level 1/practice sequence. Integrating Level 2 into that desk is not assumed complete. M11 adds Home/slots/Records/S1 Settings; M12 adds object focus, decorative live UI shells and ledger spacing without changing M8 grading or Format 1 saves.
- Current M12 scene/player: `Assets/Scenes/M12DeskFocus.unity` / `Builds/M12/Windows/Northline-M12.exe`. Implementation and automated evidence: `M12-desk-focus.md`, `M12-test-report.md`. Owner approved M12 continuation from M11 fd85e0b in the existing worktree; physical-input and second-machine acceptance remain separate. No push or merge.
- M12 review continuation adds stable folder/notebook paper layers and low-cost monitor/notebook chamfers through Editor/M12PolishSetup.cs. Existing runtime/input/Core remain unchanged. See M12-polish-plan.md and the latest section of M12-test-report.md for verification status.

## Shared source of truth

Current authorized sequence: first deliver SYSTEM_ARCHITECTURE.md and M12-refactor-and-git-plan.md for Project leader review, then bounded refactor, then selective delivery to GitHub branch M12. Only the architecture step is completed in this handoff; no refactor/merge/push. Fetched origin/M12 and origin/main both point to b5c4885; preserve other clone's unpublished ca2040b. Owner deferred the unknown Notebook miss as a recorded risk; do not expand its testing.

Latest verification follow-up: M12-pointer-investigation.md records six bounded workflows without reproducing the Notebook click miss. Opt-in diagnostics now preserve frame state on a future failure; no player input fix or root cause is claimed. Physical acceptance remains pending.

Read `../README.md` for current run and test instructions; `Requirements-and-rules.md`, `Implementation-ledger.md`, and latest milestone documentation for specifics. Use actual implementation and dated evidence to settle discrepancies. Proposal documents are academic references, not evidence that a feature exists. Retain academic drafts and raw research material outside the repository.

## Research acceptance

Formal participant recruitment, study protocol approval, pilot testing, independent measurement, content/domain review and a second Windows machine acceptance test remain separate work. Game scoring is not itself proof of improved learning outcomes.

