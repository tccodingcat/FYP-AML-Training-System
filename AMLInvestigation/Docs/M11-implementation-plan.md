# M11 phased implementation

Baseline: 8709260, Unity 6000.3.27f1. User approved direction B (modern rounded game cartoon, matching current desk), full-slot warning, selected-slot confirmed overwrite, visible older-save access, and Settings S1 (Reduce Motion + Windowed/Fullscreen). No push. Preserve original M9/M10 scenes/builders, M8.0 rules, Format 1 and existing saves/records.

- [x] Phase 0: source/scene/Git/current-frame audit, fresh 69-test Core baseline, M10 existing-scene build and two-resolution player/reload checks; record SHA-256 guard list and spec differences. Building the saved M10 scene directly avoids invoking its scene-regenerating builder. Three compatibility fixtures and Unity-native legacy codec checks also pass. Findings reported; S1 confirmed; continue the owner's authorized phased implementation with the technical decisions recorded in the audit.
- [x] Phase 1: deterministic 7-manual-slot model + overflow, read-only index discovery, explicit-operation index persistence/recovery, guarded same-ID overwrite with fault tests, S1 settings persistence and command-line precedence. Existing 69 + 16 new Core checks pass (85 total). GameSave.cs/LocalStorage.cs/PolicyEngine.cs/M2Investigation.cs unchanged.
- [x] Phase 2: new M11 scene/builder/theme, four-entry Home, 2x4 cards/overflow, confirmed save/overwrite/delete, no rename, nullable legacy hooks and desk skin. Both resolution/player/reload gates pass; revision guards and modal focus were added after review.
- [x] Phase 3: independent Home Records, earlier raw scores/version/export/retry and S1 Settings pass. Actual fullscreen switching remains physical acceptance.
- [x] Phase 4: unscaled transitions/hover/toast, cancellation and Reduce Motion; full animated/reduced workflows, controlled-clock checks, pause/rapid reopen/zero reduced displacement pass.
- [x] Phase 5 automated work: Core89, M11 both resolutions/modes/workflow/reload/recovery, M10 regression, 12 hashes + editor pin, screenshot/source review and handover complete. See phase results for separate counts and actual integrated-gate sequencing.
- [ ] Owner acceptance: real input/focus, Alt+Tab, fullscreen/DPI/resize, normal exit, second Windows machine without Unity. No push/merge.

Index implementation: DataRoot/SaveSlots/p-<hex>.json. Loading healthy slots, index or Settings does not write. Invalid assignments are ignored in memory until an explicit successful save/delete/overwrite. Index errors are separate from save success. M9/M10 ignore this sibling directory. Newly generated UI art uses Assets/UI/M11; no package changes.
