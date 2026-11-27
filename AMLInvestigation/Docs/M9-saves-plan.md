# M9 home and save games

User-approved behaviour: one rolling Autosave containing the latest unfinished investigation. Only explicit Save Game creates a separate, named manual snapshot. Players select any manual save to load. Completed assessment records remain separate and survive new games.

Implementation decisions: retain the existing Unity/uGUI desk and scoring. Add a home screen, current three playable files, an autosave entry and paged manual-save list. Manual saves use unique IDs, with no arbitrary six-slot limit. New Game and loading a different snapshot warn before replacing unfinished autosave. Five visible entries per page do not limit the number of files. Keep saves under Saves and final assessments under Attempts. Preserve the attempt ID on resume; loading a snapshot of an already submitted attempt opens its final record read-only.

- [x] Core resume snapshots and save store; test draft isolation, nullable action, requests, transaction links, one autosave, manual independence, backup recovery, failed writes and invalid versions.
- [x] Home/menu, manual save, level choice, debounced autosave and immediate save on return/quit. Validate participant codes and surface failures without false success.
- [x] Build M9, run core and player interaction/reload checks at two resolutions; inspect captures, document location and limits.

Final records group by game ID; new game starts a new group, and level progression uses durable completions in that group. Autosave clears only after durable completion. Existing M8 records and builds stay available.
