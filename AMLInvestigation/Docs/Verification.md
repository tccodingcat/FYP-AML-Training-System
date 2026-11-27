# Verification record

Correction (3 November 2026): the historical "real-control runtime smoke" and
"screenshots and interaction" entries below used direct `Button.onClick.Invoke()`
calls. They verify callbacks and rendered output, not actual mouse/keyboard input.
The user reported unresponsive UI. See `M0-input-demo.md` for the independent M0
input acceptance record; the earlier entries must not be read as real-input proof.

## Automated core tests

22 October 2026: .NET 10 harness compiles the production Core sources directly.
24 tests passed, 0 failed on a normal Windows process. Covered: score components,
determinism, wrong action, no click credit, duplicate selection, over-selection,
unrevealed documents, unavailable pairings, request deduplication, nonterminal
requests, immutable submission snapshot, fresh replay, feedback acknowledgement,
post-request policy change, scenario counts and IDs, graph endpoints, practice
paths, irrelevant requests, JSON reload, idempotent saves, save failure, corrupt
records, participant-specific unlock and CSV sanitization.

RED observations: empty policy returned zero (8 expected failures); empty session
controller failed 5 behaviors; empty catalog/storage failed 8 behaviors; generic
requests incorrectly earned 30 action points (reproduced and fixed with targeted
request IDs). Final core suite passed after each implementation group.

Storage compatibility note: Windows File.Replace was denied by the restricted test
process. Persistence now creates a same-folder `.bak`, overwrites the destination,
and deletes the temporary file only after the copy succeeds. The idempotent-save
and restart test passes with this implementation.

## Acceptance matrix

| Check | Status / evidence |
|---|---|
| Pure C# policy/session/storage suite | Passed, 24 tests; rerun command in README |
| Actual Unity compilation | Passed; Unity 6000.3.27f1, `AML_SETUP_COMPLETE`, return code 0 |
| Windows x64 build | Passed; `Succeeded; errors=0; warnings=0` |
| Real-control runtime smoke | Passed; Level 1 evidence/citation/pair/submit/feedback, Level 2 unlock and network node |
| 1366 × 768 screenshots and interaction | Passed; `Docs/TestEvidence/network-1366x768.png` inspected |
| 1920 × 1080 screenshots and interaction | Passed; `Docs/TestEvidence/network-1920x1080.png` inspected |
| No-Editor Windows machine | Pending external machine |
| Pilot participants | Not conducted |
| Formal user study | Not conducted |

## Known limitations

Fixed synthetic content and deterministic structured grading are educational
simplifications. Free text has no automated interpretation. Local records are not
encrypted or tamper-resistant, and anonymous codes are not identity controls.
No mid-level resume, bank integrations, external STR filing, cloud backup, AI
scoring or professional accreditation is provided. The content and grading need
supervisor/domain review before formal evaluation.
