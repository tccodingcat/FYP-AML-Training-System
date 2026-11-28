# M12 Notebook world-pointer investigation — 28 November 2026

Scope: investigate the single non-reproduced OpenCount miss retained in `TestEvidence/M12-discarded/polish-world-notebook/`. Baseline e9bc204. Do not infer OS focus as its cause. No production input/focus guard, collider, scene, save, Core or scoring change is authorized by a missing counter alone. Preserve earlier scenes/data; no push/merge.

## Bounded protocol

1. Existing e9bc204 player: two full reduced1366 workflows without rebuilding. Separate evidence/fixtures; exe and Assembly-CSharp hashes checked unchanged before/after each run.
2. Build once with opt-in **diagnostic observation only**, then hold that instrumented binary fixed for four full workflows: one reduced1366 explicit successful-reference capture, two reduced1366 trace-only repetitions, one animated1920 trace-only run. Stop on failure to inspect evidence; do not silently retry or alter guards.
3. Observation samples around Update, pointer queue stages and LateUpdate after the desk. Buffer at most96 rows per World call. On failure, dump native focus, ready/suppression frame, Desk current/phase/target/count, actual/current-vs-injected Mouse and button state, requested/current ray target, UI hits and modal gates. Reflection reads the original private fields; it does not change them. `--m12-pointer-reference` explicitly permits one successful Notebook trace per player; `--m12-pointer-trace` otherwise writes frame traces only on failure. Without flags there is no trace allocation or sampling. Existing device ownership and queue/yield timings remain.
4. A trace describes observations around the existing controller, not its internal branch execution. Instrumentation can perturb timing. If no genuine failure occurs, retain the original cause as unknown; do not claim a RED→GREEN fix. A successful reference is not proof that the old failure had the same state.
5. If evidence identifies a cause, reproduce that condition before the smallest fix, then verify RED→GREEN and affected regressions. Otherwise stop at the stated bound, record counts/hashes/limits, and retain physical rapid-click acceptance.

## Files and evidence

`Tests/ProbeM12Pointer.ps1` launches only owned rendered test players, activates once and caps each run at180s. Evidence is local/ignored under `Docs/TestEvidence/M12-pointer-investigation/<batch>/run-N`; fixture roots stay under guarded Temp/M12-tests. Do not archive evidence under Unity Temp, which can be cleared on Editor startup.

`Unity/M12PointerTrace.cs` and opt-in hooks in M12Diagnostics are diagnostic-only; normal game inputs and controller guards are unchanged. `pointer-trace-failure.txt` is a real failed-run dump; `pointer-trace-reference.txt` is an explicitly requested successful comparison. Do not fabricate a failure trace if the failure cannot be reproduced.

Original player Assembly-CSharp SHA256: `710B7C5369F234D964D6A9F082F9265D42E30F09DEF291AD2BB6ACB1B66925B1`; both original1366 reduced runs passed293 checks/50 virtual clicks. Their build-hashes.json is preserved in `TestEvidence/M12-pointer-investigation/e9bc204-original-1366/`.

## Final results — bounded protocol completed

| Fixed binary / batch | Runs | Actual render / mode | Result per run |
| --- | --- | --- | --- |
| e9bc204-original-1366 | 2 | 1366×768 reduced | PASS293 checks /50 virtual clicks |
| trace-reference-1366 | 1 | 1366×768 reduced, explicit reference | PASS293/50 |
| trace-repeat-1366 | 2 | 1366×768 reduced, failure-only trace | PASS293/50 |
| trace-animated-1920 | 1 | 1920×1080 animated, failure-only trace | PASS298/54 |

No genuine miss was reproduced in the stated six full workflows. The old failure is still unknown. There is **no player input fix and no claimed RED→GREEN**. Stopped at the stated bound rather than adding speculative retries.

Instrumented Assembly-CSharp SHA256: `4DF03B8D097F7B09708428D5169ED71B0B7F08DFE0D74EA5E43814CAB677D1DC`. Executable SHA256 for both binaries: `F083B0E879A9298CDCF9933A8F3B4F2B013E13F7D3E51221FC0D756B79E28807` (the Unity launcher alone does not identify gameplay code). The three instrumented batch manifests were explicitly compared and match; each runner also enforced stable hashes within its invocation. This does not hash every other player asset. BuildSaved exited0 / BuildReport0errors0warnings; build log/provenance live in this evidence root. Core96/0 and27 protected hashes+editor pin pass. M10/M11 controller/scenes/Core unchanged; their older player suites were not rerun for diagnostic-only changes.

### Successful Notebook comparison

[Explicit reference trace](TestEvidence/M12-pointer-investigation/trace-reference-1366/run-1/pointer-trace-reference.txt): requested point(1041.36,264.78); beforeOpenCount11. Frame76 queued down with native focus true, DeskIdle, suppression70, no modal/UI hit and correct current/injected mouse. Frame77 before/after diagnostic MakeCurrent observed down/pressedThisFrame true, actual/requested rayNotebook, actual/requested UInone. After the desk's LateUpdate that same frame, stateFocused/Notebook and OpenCount12; the reading overlay then appeared as the UI hit, as expected. World success frame81 retained count12.

These observations validate this **successful** delivery path, not the original failure state. There was exactly one successful-reference frame file and zero failure frame files, because none of the bounded runs failed. Failure-only auto-export is implemented and source-reviewed but not exercised by a genuine failed instrumented run; do not invent such a file or treat its absence as a fix. The original failed log/result remain in `TestEvidence/M12-discarded/polish-world-notebook/`.

### Review and remaining limits

Independent read-only source review confirmed no guard/event/focus/yield changes. It found a runner evidence-preservation issue: reused batch names could overwrite prior output. The runner now rejects an existing batch before launch; this rejection was exercised against the original batch and its manifest hash remained unchanged. This is a **probe-runner fix**, not a Notebook/player-input fix.

Samples bracket controller execution and cannot identify an unobserved internal return branch. Mouse.current state is sampled alongside injected-device identity, not simultaneous state from both devices; the bounded buffer may drop the start of a long focus wait. If a later error occurs outside an active World call, the dump contains the last World buffer rather than a fresh failure-state snapshot. Trace allocation/raycast sampling can perturb timing. These limits prevent claiming a root cause from a passing run.

Next acceptance: physical rapid clicks on Notebook after closing Folder, Esc/cross-object transitions, Alt+Tab/window focus and both motion settings at supported resolutions. If it recurs, preserve the complete failed batch and the nearest explicit successful reference before changing code. Only evidence supporting a specific cause justifies the smallest player fix and a failing-then-passing regression.

### Commands

```powershell
./AMLInvestigation/Tests/ProbeM12Pointer.ps1 -Batch e9bc204-original-1366 -Count 2
# Build the observation-only binary ONCE via M12ProjectSetup.BuildSaved, pinned editor6000.3.27f1.
./AMLInvestigation/Tests/ProbeM12Pointer.ps1 -Batch trace-reference-1366 -Count 1 -Reference
./AMLInvestigation/Tests/ProbeM12Pointer.ps1 -Batch trace-repeat-1366 -Count 2 -Trace
./AMLInvestigation/Tests/ProbeM12Pointer.ps1 -Batch trace-animated-1920 -Width 1920 -Count 1 -MotionOn -Trace
```

These batch names are already occupied and intentionally rejected on reuse. Choose new batch names for an explicitly needed future run; do not rerun indefinitely. Results/screenshots/player logs stay in each batch/run-N. This investigation changes no UI; the normal successful player captures are comparison context, not images of the failed frame.
