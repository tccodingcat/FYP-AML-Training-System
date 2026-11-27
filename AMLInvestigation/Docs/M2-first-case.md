# M2.1 — First case loop

Scope approved after the user's M1 acceptance: retain the seated bank counter;
add one synthetic case, evidence, linked findings, a decision, basic rule feedback
and replay. M1 was accepted on 3 November 2026. No proposal changes.

## Implementation and boundaries

- Reuse M1's scene geometry, EventSystem and input/camera/modal behaviour. An
  opt-in external presenter hook leaves M1's original behaviour as its default.
- Create a separate scene, scenario asset and Windows output for M2.
- Three initially available documents: profile, transaction summary, explanation.
  A targeted one-time request reveals a fourth supporting-document reply.
- Four selectable findings. Each has its own evidence links; opening documents
  is recorded separately and does not prove understanding.
- The computer provides a case brief, deliberate action selection/submission,
  reply and paged feedback. Close and Escalate finish an attempt; Request does not.
- Reuse the existing deterministic SessionController/PolicyEngine. M2 exposes
  explanatory feedback; the fuller scoring/reporting presentation is later work.
- Session-only attempts and notes. Restart clears them; no disk save, study
  export, full transaction filters, second level or extra practice cases in M2.

The synthetic facts follow the existing L1 dataset: A101, fictional Alex Lam,
HKD 12,000 declared income, seven HKD 40,000 third-party receipts followed by
HKD 39,000 outward movements. This is not an original prosecution exhibit.
The rules consider only acquired evidence; internal escalation is not an STR.

## Files

- `Assets/Scenes/M2FirstCase.unity`
- `Assets/Scenarios/M2-L1.asset`
- `Assets/Scripts/Core/M2Investigation.cs`: draft, validation and case variant.
- `Assets/Scripts/Unity/M2CasePresenter.cs`: stable UI and case transitions.
- `Assets/Editor/M2ProjectSetup.cs`: clone M1 scene into M2, author UI and build.
- `Assets/Scripts/Unity/M2Diagnostics.cs`: opt-in render/integration checks.
- `Tests/M2Tests.cs`: deterministic case-loop tests in the existing core harness.

## Run and user acceptance

Open `Builds/M2/Windows/AMLFirstCase-M2.exe`, keeping the entire Windows folder
together. Rebuild with `AML > M2 > Build Windows first case` in the Editor.

1. Read the opening case brief. Return to the desk and open the folder. Browse
   E1-E3 in any order; verify text fits and the viewed count updates.
2. Open the notebook. Select findings on the left. LINK chooses which finding
   you are editing; select its supporting documents on the right. Switch between
   findings to confirm their evidence selections stay separate. Optional note
   text should remain when you close and reopen the notebook.
3. On the computer, open DECISION. Submit with no action or with an unlinked
   finding and verify a helpful message. Try Close Alert with a linked rationale;
   review the feedback pages. Submitted findings should become read-only.
4. START AGAIN must clear notes, selections and viewed state. Choose Request
   Information and SEND REQUEST. Read the reply, inspect the new E4 and continue
   investigation. The same request cannot run twice.
5. Submit Escalate with your findings and evidence. Review all feedback, then
   replay. Also try Alt+Tab, resizing and repeatedly closing/opening desk objects.

Report: M2.1 / step / selected action + findings + evidence links / expected vs
actual result / screenshot if useful. M3 begins after M2 feedback.

## Verification status

3 November 2026:

- Core suite: 37 passed / 0 failed, including 11 M2-specific tests.
- Unity Windows build: succeeded, 0 errors / 0 warnings.
- Final 1366 x 768 and 1920 x 1080 runs: 197 integration assertions passed at
  each resolution, both process exit 0.
- Runtime checks cover initial brief, real scene raycasts, document access,
  validation, separate finding/evidence links, premature close, one-time
  request/reply, supported escalation, completed-state locking and replay.
- Visible UI text overflow checks pass across the exercised pages; screenshots
  were inspected, including evidence, notebook, decision, reply and feedback.
- Corrected stale validation text after the player fixes evidence links.
- Final player logs contain no matching exception/error/warning messages.
- Evidence folders: `Docs/TestEvidence/M2-1366-final` and `M2-1920-final`.

Physical-input acceptance remains a separate user test. Diagnostics call the
production presenter/core and Physics.Raycast; they do not inject real input.
M2 is ready for user testing; do not proceed to M3 before feedback.
