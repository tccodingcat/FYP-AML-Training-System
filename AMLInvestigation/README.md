# AML Investigation Trainer

[Current M12 system architecture](Docs/SYSTEM_ARCHITECTURE.md) and
[bounded refactor / M12 branch delivery plan](Docs/M12-refactor-and-git-plan.md)
document the reviewed structure and delivery plan. [R1 restore refactor](Docs/R1-restore-refactor.md)
is verified at c0c55df; R2 remains backlog. The collaboration delivery branch is `M12`.

Latest implementation (28 November 2026): M12 on `codex/m11-home-slots` adds short
desk-object camera focus, a monitor frame, folder/notebook cover reveals, one focused
operation row and more Transactions footer space. Existing wide documents, double-page
Notebook, investigation behavior and M11 saves/settings remain. Reduce Motion keeps
the camera and covers still. See `Docs/M12-desk-focus.md` and `Docs/M12-test-report.md`.
Latest local player: `Builds/M12/Windows/Northline-M12.exe`.
M12 review polish also adds stable cover/paper layers and simple chamfers on the
desk monitor/notebook; current evidence and one non-reproduced input-test failure
are documented in the latest section of `Docs/M12-test-report.md`.

Retained M11 adds a
four-entry Home, Autosave + seven manual slots, visible Older Saves, selected-slot
confirmed overwrite, independent Home Records and S1 Settings (Reduce Motion and
Windowed/Fullscreen). M11 has no rename UI; M10's scene and rename API are retained.
Completed assessment records remain separate from checkpoints; M8 grading is unchanged.
Retained M11 player: `Builds/M11/Windows/Northline-M11.exe`.
See `Docs/M11-home-and-slots.md` and `Docs/M11-phase-results.md` for current
verification, the independent M10 regression and remaining physical acceptance.
The branch has not been pushed or merged.

Offline English-language Windows training prototype for the FYP. All customer and
transaction records are fictional. Escalation means **internal review**, not filing
an STR, and the game is not legal advice or a production monitoring system.

## Run

Open `Builds/M12/Windows/Northline-M12.exe` for the latest seated investigation desk.
M11 remains separately available under `Builds/M11/Windows/Northline-M11.exe`.
M10 remains separately available under `Builds/M10/Windows/Northline-M10.exe`.
The original prototype remains under `Builds/Windows/AMLInvestigation.exe`. Keep
the executable beside its `_Data` folder, UnityPlayer.dll and other build files.
Do not distribute only the `.exe`.

For development, open this folder in Unity **6000.3.27f1**. Let package imports finish.
Open `Assets/Scenes/M12DeskFocus.unity`, then Play. Use **AML > M12 > Build focused investigation desk**
to fork saved M11 and regenerate only M12. `M12ProjectSetup.BuildSaved` instead builds
the existing saved M12 scene, preserving its edits. M10/M11 builders/scenes are retained.
Earlier milestone preparation regenerates scenario assets from
`ScenarioCatalog`, so source-controlled case changes remain reproducible. Edit the
catalog and increment its scenario/rule version before regenerating changed content.

## Play

For M12/M11: enter an anonymous player code and APPLY. Choose New Game or Load Game,
select an occupied card, then LOAD SELECTED. HOME/normal exit retains the rolling
Autosave. SAVE GAME (or SAVE CURRENT in Load Game) fills the lowest empty manual
slot; when full, choose Save 1–7 and confirm overwrite. Older Saves retains excess
legacy checkpoints for loading/deletion. Right-click an occupied card to delete
after confirmation. Records opens directly from Home across games/cases; Settings
controls motion and display. A failed completed-result save can be retried directly
from Feedback before leaving. Progression remains A101 → P301 → P401 per game.

For M10: enter an anonymous player code and APPLY. Choose NEW GAME or select
any save, including Autosave, and LOAD SELECTED to return to it. HOME saves
current progress. SAVE GAME creates an independent manual snapshot. A101 is followed
by practice P301 and P401, unlocked per game after durable completions. The network
Level 2 described below belongs to the original prototype, not the M10 desk.
Right-click a save row to delete it after confirmation. Click EDIT after its title
to rename it; Enter saves the title, Escape or clicking away cancels.

Original prototype flow:

1. Enter an anonymous participant code, not a real name. Begin Level 1.
2. Read the brief. Freely switch Profile, Transactions and Evidence. Use the
   transaction filters to inspect accounts, channels and minimum amounts.
3. Open evidence and choose Cite where relevant. Opening is recorded but is not
   awarded understanding points.
4. In Notebook, select reasons and pair each with cited evidence. Optional notes
   are stored for human review and do not receive semantic grading.
5. Request Information opens a list of specific requests. Each can be made once;
   the scripted reply may unlock new evidence. Return to the investigation.
6. Choose Close Alert or Escalate and submit. Read the score breakdown and rule
   explanations. Acknowledge feedback to unlock Level 2, regardless of score.
7. Replay creates a fresh attempt. Earlier results remain in History.

Level 2 adds a fixed-layout account graph. Select an account for its graph detail,
select a route to filter its supporting transactions, and mark accounts/routes.
Marks are recorded for analysis; they do not independently grant points.

The two Practice cases illustrate a documented legitimate payment and a targeted
information request. These are invented teaching variations, not original case facts.

## Score

In M8, the existing 20 linking points comprise 12 for documents and 8 for
correct transaction-to-finding links. Pinning alone earns no credit. Incorrect
transaction links cost 2 transaction points each, clamped at zero. See the M8
notes for the authored support requirements; earlier builds retain their own rules.

Evidence 25; reasons 25; appropriate action 30; evidence-reason pairs 20.
Within each component, correct selections receive a proportional share of the
maximum, rounded away from zero at a midpoint. Irrelevant/unavailable evidence costs
5 evidence points; unsupported reasons cost 10 reason points; invalid pairings cost
5 pairing points. Components are clamped to their ranges. Selecting everything is
not an effective strategy. Only currently available evidence activates requirements.

Requests are nonterminal formative decisions. Their submission and evaluation
snapshots are saved with the final attempt, never accumulated into its score.
The final result assesses the final decision and the evidence available at that time.
In the request practice only the specific invoice request earns appropriate-action
credit; generic requests do not.

## Records and privacy

Records are local JSON under Unity's `Application.persistentDataPath`, normally
`%USERPROFILE%/AppData/LocalLow/FYP/Northline AML Trainer/Attempts` for M9–M11 players on Windows.
Each completed attempt records code, versions, UTC timestamps, viewed evidence,
requests, selections, pairings, optional notes, marks and scores. No network upload,
login or leaderboard is implemented. M9 supports mid-investigation resume under
the separate Saves folder with one rolling Autosave and explicit manual entries.
M11 adds sibling `SaveSlots/` assignment indexes and device `settings.json`; older
milestone enumeration ignores them. Healthy browsing does not create these files.

M9 history shows first and best results per code, game and scenario. Export writes a CSV
summary and full JSON records to a timestamped folder under the same data directory.
CSV free text is escaped against spreadsheet formula interpretation. Handle exports
according to your approved study protocol. Do not enter confidential banking data.

If saving fails, the result remains in memory and a visible Retry Save option is
available. Retry before exiting. Corrupt records are skipped with a warning and
left untouched; `.bak` retains the prior version of a replaced attempt record.

## Tests and architecture

With .NET 10 SDK: `dotnet run --project Tests/CoreTests.csproj -p:UseSharedCompilation=false`.
M11 adds `Tests/RunM11.ps1` and `Tests/RunM11.ps1 -MotionOn`, each using isolated
fixtures for workflow, healthy reload and separate corrupt-primary recovery at both
supported resolutions. Read the M11 documentation before diagnostic runs.
This executes the same C# policy/session/storage/catalog files compiled by Unity,
not a separately implemented scoring model. Unity runtime smoke testing is opt-in
with `--aml-smoke`; it exercises actual named controls and writes results under
`persistentDataPath/Smoke`. See `Docs/Verification.md` for actual status.

- `Assets/Scripts/Core`: serializable models; deterministic policy; sessions; JSON
  storage adapter; synthetic scenario factory. No Unity references.
- `Assets/Scripts/Unity`: ScriptableObject adapter and uGUI/TMP presentation.
- `Assets/Editor/ProjectSetup.cs`: reproducible scene/data setup and Windows build.
- `Docs`: requirements, rules, study protocol and validation record.

Game scores are not independent learning-test scores. Participant recruitment,
study approval, pilot testing and a no-Editor Windows-machine acceptance check
must be completed before claiming the full research project is finished.
