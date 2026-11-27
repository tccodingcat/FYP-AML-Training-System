# M11 phased implementation

Baseline: 8709260, Unity 6000.3.27f1. User approved direction B (modern rounded game cartoon, matching current desk), full-slot warning, selected-slot confirmed overwrite, visible older-save access, and Settings S1 (Reduce Motion + Windowed/Fullscreen). No push. Preserve original M9/M10 scenes/builders, M8.0 rules, Format 1 and existing saves/records.

- [x] Phase 0: source/scene/Git/current-frame audit, fresh 69-test Core baseline, M10 existing-scene build and two-resolution player/reload checks; record SHA-256 guard list and spec differences. Building the saved M10 scene directly avoids invoking its scene-regenerating builder. Three separate compatibility fixture checks also pass. Owner's Phase 0 review gate pending before Phase 1.
- [ ] Phase 1: deterministic 7-manual-slot model + overflow, read-only index discovery, explicit-operation index persistence/recovery, guarded same-ID overwrite with fault tests, S1 settings persistence and command-line precedence. Keep GameSave.cs/LocalStorage.cs/PolicyEngine.cs/M2Investigation.cs unchanged.
- [ ] Phase 2: independent M11 scene/builder/theme, four-entry Home, 2x4 slots and older-save access, confirmed save/overwrite/delete, no rename UI, minimal nullable legacy hooks and compatible desk skin; isolated player fixtures.
- [ ] Phase 3: Home-only, session-independent Records with earlier records + four original scores/export/retry; S1 Settings.
- [ ] Phase 4: lightweight unscaled transitions/hover/toast with cancellation and Reduce Motion; test both modes.
- [ ] Phase 5: full Core/player/reload/M10 regression, guard hashes, screenshots, phase-by-phase ledger/handover and physical-device checklist.

Index proposal: DataRoot/SaveSlots/p-<hex>.json. Loading healthy slots, index or Settings must not write. Invalid assignments are ignored in memory until an explicit successful save/delete/overwrite. Index errors are separate from save success. M9/M10 ignore this sibling directory. Newly generated UI art uses Assets/UI/M11; no package changes.
