# Human-in-the-loop multi-AI workflow

The shared repository is the canonical technical context; the project owner approves scope and merges. Start from current `PROJECT_CONTEXT.md`, `HANDOVER.md` and `TASKS.md`, not an old conversation alone.

| Role | Input | Output |
|---|---|---|
| Gemini — Research/design exploration | Approved question, context, existing implementation limitations | Research notes with sources, design options and tradeoffs; distinguish fact from simulation and proposal |
| Claude — Architecture/planning/review | Selected option, source code, current milestone and constraints | Technical specification, affected components, testable criteria, risks and review findings |
| Codex — Implementation/testing | Owner-approved specification and acceptance criteria | Scoped code/assets/tests, test evidence, change summary, unresolved risks and handover updates |
| Owner | Options, spec, implementation and evidence | Scope approval, acceptance testing, decision on publication and merge |

For each change, create one task in `TASKS.md`, referencing its design/specification if required. Keep optional research and architecture files near the matching task only when there is real content, not empty placeholders. Use a dedicated branch after a local baseline commit; agents should check status and read the current branch before work. Review before merge or push.

## Handoff contract

Every handoff includes milestone/branch and commit (when available), objective, approved decisions, concrete file paths, implemented changes, verification commands and results, unverified assumptions, and next acceptance gate. Update `HANDOVER.md` and the implementation ledger when the baseline changes. Separate proposed features from existing implementation and do not promote a design to an implemented status without evidence.

Keep participant results, real bank/customer records, API credentials, unrelated academic files and generated builds out of GitHub and AI prompts. Use only synthetic fixtures or sanitized extracts for review. The owner approves any upload or remote change.

