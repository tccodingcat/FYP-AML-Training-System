# M11 Phase 0 audit — 28 November 2026

Baseline 8709260, isolated managed worktree on branch codex/m11-home-slots. Original main checkout is unchanged. Settings S1 approved by the owner in this task: Reduce Motion and Windowed/Fullscreen; command-line screen arguments take precedence. No push.

## Fresh verification

- Core: 69 passed, 0 failed (existing CS7022 harness warning only).
- Separate generated-fixture checks (Tests/M11Phase0Checks.csproj): 3 passed. Healthy legacy saves and GameId-free assessment records remain byte-identical; original score/version retained; sibling index/settings ignored by M10 enumeration; save and assessment corrupt-primary recovery independently confirmed.
- Unity-native JsonUtility check also passed for the same GameId-free legacy record: original 73 score, M6.0 rule version and primary/backup bytes unchanged. Output: Temp/M11-tests/phase0-unity-codec.txt. The existing 69-test Core harness also passed with TEMP/TMP explicitly confined to Temp/M11-tests/core-fixtures.
- Saved M10 scene build: succeeded, 0 errors / 0 warnings, Unity 6000.3.27f1.
- 1366x768: workflow 488 checks / 81 virtual pointer clicks; reload 211 / 9.
- 1920x1080: workflow 488 checks / 81 virtual pointer clicks; reload 211 / 9.
- Fresh screenshots reviewed: Docs/TestEvidence/M11-phase0-1366 and M11-phase0-1920 (Home, desk/ledger, records, save controls). Test data only under Temp/M11-tests/phase0; no real AppData records/saves accessed by the player harness.
- M9/M10 scenes and metas, M10 builder and meta, GameSave.cs, LocalStorage.cs, PolicyEngine.cs, M2Investigation.cs, manifest and lock all retain their baseline SHA-256. Machine-readable guard: Temp/M11-tests/protected-baseline.json.
- Unity first-import refreshed line endings in some settings assets; Git's text diff contains no semantic settings changes. These are not M11 product edits.

## Spec versus actual implementation

1. Home is a fullscreen modal over the existing 3D desk, containing a warm-paper panel. CanvasScaler is Scale With Screen Size, reference 1920x1080, match 0.5. M10 has player code/apply at upper right, save name/Save Game lower left, Quit lower right, Records/Guide in header, a five-row paged list and file/return controls. This is not already a four-button Home.
2. Saves are Format 1 GUID entries with custom Name; no slot identifier or stage field exists. Card progress must be derived from the existing draft/session/view. Preserve old names as secondary labels; new saves use Save n.
3. GameSaveStore.List scans only Saves/p-<UTF8 hex>/*.json and *.json.bak. Sibling SaveSlots/p-<hex>.json and settings.json are invisible to the M9/M10 list. Keep the proposed sidecar location; compute assignments in memory during browsing, persist only after explicit successful operations.
4. No public overwrite-at-manual-ID API exists. Add one without changing old signatures/behaviour. Overwrite must validate the participant/ID, reject Autosave as a manual target, retain the target ID and backup, and rescan actual disk state after partial failure. Index failure is a distinct warning, not a false claim that a durable save failed.
5. Records entry is not standalone: it restores/uses a case and opens the computer page; history filters current scenario and game. Add a new Home Records presenter reading the existing record collection across cases, including empty GameId, without starting/restoring a case or recalculating results. Keep the four existing score fields and existing export/retry persistence.
6. Compatibility nuance: LocalStorage.Load also repairs corrupt Attempts primaries from valid backups, in addition to the save recovery described in R1. Preserve this existing behaviour unchanged; isolate corrupt-record recovery from healthy-file byte-identity checks rather than claiming all reads are side-effect free.
7. Hiding the desk Records tab would hide the existing retry route on a failed completed result. M11 needs a visible retry action on the feedback surface, while Home-only Records stays independent. No change to LocalStorage or final-result semantics is needed.
8. No Settings controller, audio source/clip/mixer usage or audio assets were found. Scene has an AudioListener only. S1 is suitable; no volume control will be added.
9. RunM10 delegates to RunM9, using M9 diagnostic flags and a M9Diagnostics component that assumes the old list, rename and desk Records UI. Reuse its M10 regression as a separate run; M11 gets its own diagnostic controller, explicit generated fixtures and full/overflow/Records/Settings/motion coverage. Preserve flags and historical log prefix compatibility.
10. M10ProjectSetup regenerates and saves the M10 scene. To respect the scene protection rule, Phase 0 uses M11Phase0Verification.BuildM10Baseline to call the same shared Windows builder on the saved M10 scene directly. RunM11Phase0 mirrors the existing M10 test entry/flags with its fixture directory moved under Temp/M11-tests. The original M10 builder and scene were not changed.

## Technical decisions for the next phases

- Keep D3: SaveSlots/p-<hex>.json, Format 1 Assignments (Slot, SaveId), with read-only fallback to a valid index backup. No index creation/repair on opening a panel. Invalid/deleted/duplicate mappings are ignored in memory; deterministic UpdatedUtc-descending, ID-ordinal tie break fills holes and exposes overflow. Explicit operations persist the resulting valid mapping.
- Keep D8: M11HomeAndSlots.unity, M11ProjectSetup, Builds/M11/Windows/Northline-M11.exe, same Northline AML Trainer product/data root. Builder opens M10 read-only, saves a new scene before edits, and never runs M9/M10 regeneration.
- Theme: Paper #F5F0E6, Ink #172B33, Teal #0A6663, Muted #52666B, Edge #D7D0C0, Gold #C89B3C, Danger #A63B2B. Reuse current TMP font; generated rounded 9-slice sprites under Assets/UI/M11. Home/Load/Records/Settings and M11 desk share these tokens. No replacement of the desk or environments.
- Load grid: two rows of four cards, Autosave first and Save 1–7; overflow has an always-visible count/entry when present. Full-slot selector contains the seven manual slots only, followed by a second confirmation. Browsing/cancel never writes index/settings or healthy save/record files.
- M9HomeMenu gains only nullable M11 routing/access hooks, retaining old defaults and execution order. M10SaveEntry remains unchanged; M11 has no rename UI. Manual-overwrite modal freezes background investigation input/autosave until cancel/commit so cancellation is genuinely non-writing; normal quit clears that temporary modal before the existing save flush.
- Settings S1 is device-level and lazy-read; only changing a setting writes settings.json. Reduce Motion affects running/future custom unscaled transitions. Screen flags override stored display mode at startup; fullscreen switching is reserved for owner hardware acceptance.

## Remaining acceptance boundary

This phase verifies the existing M10 baseline, not M11. Virtual pointer/TMP tests are not physical keyboard/mouse acceptance. M11 implementation, new-slot fault injection, session-independent Records, Settings and motion are still pending at this gate.

Phase 0 findings have been reported to the owner. Settings S1 is explicitly selected. The owner requested phased implementation after reporting the differences; implementation now proceeds on the isolated branch using the checked technical decisions above. The additional technical-review question remains available for adjustments, rather than adding another approval requirement to the already-authorized scope.
