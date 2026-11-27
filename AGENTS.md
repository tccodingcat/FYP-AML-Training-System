# Project instructions for AI collaborators

The Unity project is `AMLInvestigation/`. Continue the existing implementation; preserve earlier milestones and data formats unless the owner explicitly approves a migration.

## Start each task

1. Read `AMLInvestigation/Docs/PROJECT_CONTEXT.md` and `HANDOVER.md` in that directory for the current scope and baseline.
2. Inspect the relevant code, `git status`, and the task acceptance criteria in `AMLInvestigation/Docs/TASKS.md`. Prefer current code and dated test evidence over historical chat claims.
3. Read `AMLInvestigation/Docs/AI_WORKFLOW.md` for cross-model handoffs. For scoring, scenarios or case facts, also read `Requirements-and-rules.md`, `M8-transactions.md`, and the corresponding Core sources.

## Working agreements

- Pin Unity to the version in `ProjectSettings/ProjectVersion.txt`; retain scenes, `.meta` files, package pins and milestone-specific build setup.
- Keep AML case data fictional or explicitly sourced, distinguish evidence from conclusions, and keep escalation internal. Never add confidential customer data or participant records to Git.
- Protect local saves and historical assessment records. Use isolated test fixtures for persistence checks.
- Before implementation, confirm scope and acceptance criteria. Keep unrelated code and existing documents intact. Do not regenerate an earlier milestone without checking its effect on the latest scene.
- Run relevant tests and record commands, results, limits, and changed files in the handover/ledger. Separate automated, physical-input and external-machine evidence; no invented results.
- Ask the owner before pushing, changing remotes, exposing data, altering scoring or study scope, or performing destructive operations.

