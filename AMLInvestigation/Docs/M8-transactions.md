# M8 — bulk selection and transaction evidence

25 November 2026. User approved Select filtered, individual deselection, Pin selected
and a folder extract, then requested marks for correct transaction-to-reason links.
Latest player: `Builds/M8/Windows/Northline-M8.exe`. Keep the entire Windows folder.
M7 remains in its own previous build folder.

## Play

1. In Transactions, apply the flow/channel/min/max filters. Select filtered stages
   all matching entries, including entries outside the current scroll viewport.
   Use the row checkboxes to exclude entries. Clear Selection clears staged rows.
   Staged selection survives filter changes so separate filtered groups can be collected.
2. Pin selected merges staged entries into this attempt's extract, without duplicates,
   and clears the staged selection. With no staged rows, the detail button pins or
   unpins the inspected row. Unpin All clears the extract and its transaction links.
3. View Pinned or the folder's TX tab opens a three-entry-per-page extract. It retains
   original IDs, posting times, counterparties, direction, amounts, channel and narrative.
   Original documents stay available in E1–E6. The extract is derived from the register;
   it is not a new independently authored source document.
4. Select findings in the notebook. SELECTED means included by the trainee; it does
   not mean correct. LINK opens a finding's evidence editor. Documents and Transactions
   have separate tabs. Transaction links are individual to that finding; Link All Pinned
   attaches the whole extract to the current finding. Individual links can be removed.
5. Submit, review the links breakdown and supervisor feedback, or replay. Submitted
   selections are read-only. A fresh attempt clears pins, staging and links.

## Score

Total remains 100: evidence 25, findings 25, decision 30, links 20.
M8 divides links into 12 document-link points and 8 transaction-link points.

Pinning or opening an extract earns no marks. Correct links require a pinned,
known transaction, a selected finding and an applicable authored transaction rule.
Duplicate links cannot earn extra credit. An incorrect transaction-to-reason link
deducts 2 from the transaction component, clamped at zero. Document-link penalties
remain separate; the combined links component cannot exceed 20.

For A101, profile inconsistency and rapid movement each have a four-point group:

- Profile support needs at least one alert transaction. Salary entries may be linked
  for comparison, but salary alone does not establish inconsistency. Routine unrelated
  purchases are not authored support for this finding.
- Rapid movement requires both sides of at least one authored receipt/outflow pair
  linked to that finding. Two unrelated transactions do not establish the pattern.

Extra correct examples do not multiply a group's maximum. Linking all 35 entries
to every finding cannot maximize the transaction component. The practice cases
require the matching payment entries under the legitimate-payment finding, and
that finding must be active under the available evidence (including the invoice reply).

Scenario/rule version is M8.0. Existing scenario IDs are retained for participant
unlock compatibility; old saved scores are not recalculated. Exports include the
version, pinned transaction IDs and transaction-to-reason links. Compare results
using their recorded rule versions.

## Verification

- Actual Unity 6000.3.27f1 Windows x64 build: succeeded, 0 errors and 0 warnings.
- Core suite: 58 passed, 0 failed, including pin-only zero credit, correct links,
  incorrect links, mismatched rapid pairs, ordinary salary, over-selection, deduplication,
  unavailable rows, unpin/deselect/replay cleanup and immutable submission snapshots.
- At both 1366×768 and 1920×1080: 1,813 integration checks, 174 virtual pointer
  clicks, process exit 0. Coverage includes bulk selection/deselection, idempotent pin
  merging, extract pagination, original-document return, per-finding link isolation,
  scoring, practice cases, save retry and progression.
- Both fresh-player reload checks pass after corrupt-primary recovery. The first
  attempt's 14 pinned IDs and 28 transaction-reason links are explicitly checked.
  Fixtures are isolated under `Temp/M8-tests`; user attempts are not modified.
- Screenshots were inspected at both resolutions. The first visual pass identified
  close Entry/Posted headings and ambiguous extract navigation labels. The final
  pass confirmed separate headings, selection checkmarks, SELECT/SELECTED and
  LINK/LINKED labels, extract pagination, notebook transaction pages and score feedback.
- Text characters in the opt-in input test use TMP's public event handler; pointer
  focus and Enter use Input System events. This is simulated interaction, not a
  physical mouse/keyboard or user acceptance claim. Captures assert non-black content.

Evidence: `Docs/TestEvidence/M8-1366` and `M8-1920`.
Build log: `Temp/M8-build.log`. Player logs: `Temp/M8-tests`.
Rebuild: **AML > M8 > Build transaction evidence desk**. Retest: `Tests/RunM8.ps1`.
Restore point for modified existing files: `Temp/restore/M8-before`.

Physical playtest focus: bulk-select a filtered group, exclude one row, pin it,
review the TX folder pages, link different subsets to different findings, unpin
a linked entry, then submit and replay. Feedback and points are authored teaching
rules for these fictional records.
