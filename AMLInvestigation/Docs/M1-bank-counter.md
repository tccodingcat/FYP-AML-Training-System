# M1.1 — Bank counter interaction demo

M0 accepted by the user on 3 November 2026. M1 implements the fixed seated 3D
workstation chosen in the chat, with an original stylized bank environment.

## Launch

`Builds/M1/Windows/AMLBankCounter-M1.exe`

Keep the whole Windows folder together. The executable needs its Data folder,
UnityPlayer.dll and MonoBleedingEdge. Default window: 1366 x 768, resizable,
D3D11. No Unity Editor needed on the testing PC.

## Five user tests

1. From the seated view, move the mouse across the computer, left case folder
   and right notebook. Each should gain an amber accent and show its name at
   the bottom. Click each object itself to open it.
2. Open/close all three in different orders, at least three rounds. Use BACK
   TO DESK and Esc. The camera must stay still. Closing a panel must not open
   a different object behind it. Clicking the dark backdrop must not reach
   the desk. Orientation should eventually show 3 / 3.
3. In the folder, switch between its two pages. PREVIOUS is disabled on the
   first page; NEXT PAGE is disabled on the last. Readability should be good.
4. In the notebook, type a few lines and click SAVE NOTE. Close and reopen:
   the text must remain. Notes are only kept for the current app session.
5. Alt+Tab away and return, then repeat opening and typing. Resize/maximize
   the window and repeat. QUIT must close the application.

Report: M1.1 / check number / screenshot or resolution / steps / actual result.
Also comment on desk proportions, object size and text readability.

## Scope and limits

This milestone tests 3D desk interaction. The bank is fictional. Folder text is
a navigation sample, not case evidence. Computer case investigation, scoring,
request-information and disk saves are later milestones. There is no walking,
camera rotation, NPC conversation or persistent notebook storage yet.

## Sources

- `Assets/Scenes/M1BankCounter.unity`: complete editable scene.
- `Assets/Editor/M1BankGeometry.cs`: original primitive geometry/materials.
- `Assets/Editor/M1ProjectSetup.cs`: UI, scene and Windows build generator.
- `Assets/Scripts/Unity/M1DeskObject.cs`: object identity/highlight.
- `Assets/Scripts/Unity/M1DeskController.cs`: picking, focus guard and panels.
- `Assets/Scripts/Unity/M1Diagnostics.cs`: opt-in integration/render diagnostics.

Rebuild through `AML > M1 > Build Windows bank counter` in Unity, or batch
`-executeMethod M1ProjectSetup.Build`. M0 and the old game have separate outputs.

## Verification

3 November 2026:

- Unity Windows build succeeded: 0 errors, 0 warnings.
- 1366 x 768: 54 integration assertions passed, process exit 0.
- 1920 x 1080: 54 integration assertions passed, process exit 0.
- Covers one EventSystem, enabled pointer actions, camera bounds and production
  raycasts for all three targets, modal state, note retention, text overflow,
  all-three visitation and twelve repeated open/close cycles.
- Rendered desk/panel screenshots inspected. Initial 3D label clipping was
  corrected using bounded TMP auto-sizing and checked again in the final build.
- Final player logs contain no matching exception/error/warning messages.
- Evidence: `Docs/TestEvidence/M1-1366-final` and `M1-1920-final`, each containing
  `result.txt`, `desk.png`, `computer.png`, `folder.png` and `notebook.png`.

Diagnostics use actual Physics.Raycast and production panel methods, but do
not inject physical mouse/keyboard input. User subsequently reported all M1
checks working and accepted the milestone on 3 November 2026, then authorized
M2. This is user-reported input acceptance, separate from automated diagnostics.
