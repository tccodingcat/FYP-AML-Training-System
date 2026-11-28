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

Owner's delivery preference (28 November 2026): each milestone handoff includes readable progress text **and actual game screenshots**, delivered in chat as well as a local Markdown handoff file. Include the current build and test-report links, caption each screenshot with resolution/state, and distinguish automated verification from pending physical acceptance. Use absolute paths in chat; repository documents may use relative links. Screenshots must be rendered game output, not design concepts. Keep generated evidence local/ignored and state that limitation. For a nonvisual task, explain when no new screenshot is relevant rather than fabricating one.

When the owner authorizes reporting to another session, identify that exact session and send the same text/screenshot links with the thread messaging tool. Confirm delivery only after a successful result; if unavailable, give the owner copyable text and files. The current authorized destination is the existing **Project leader** session, local thread `01a21dbc-f257-7651-8c0a-94128165862c`. This records the destination, not unrestricted permission to message it on every later task. Sending a report does not establish review approval or physical acceptance.

Keep participant results, real bank/customer records, API credentials, unrelated academic files and generated builds out of GitHub and AI prompts. Use only synthetic fixtures or sanitized extracts for review. The owner approves any upload or remote change.

