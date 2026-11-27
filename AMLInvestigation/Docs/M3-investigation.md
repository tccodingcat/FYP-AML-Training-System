# M3.1 investigation demo

Open `Builds/M3/Windows/AMLInvestigation-M3.exe` with the rest of its Windows
folder alongside it. In the Unity Editor, use **AML > M3 > Build Windows investigation**
to regenerate the M3 scene and build it.

## Playtest

1. Open **Transactions**. Select T02, inspect its time, amount, sender and
   destination, then open **Source E2**. Use **Transactions** in the folder to
   return to T02. The register has three pages and 15 entries.
2. Click the flow, channel and minimum buttons to cycle their filters. The count
   and HKD totals apply to matching entries. Try Outgoing with FPS to see the
   empty result, then **Clear Filters** to recover the full register.
3. Open **Requests**. Confirming the occupation records a reply. Asking for
   invoices and relationship details also unlocks the E6 branch record. Each
   request can be sent once and its reply can be read again in the same attempt.
4. In the notebook, use **Link** to attach documents to a finding and **Done**
   to finish. A101 has six document slots. E1–E5 are initially available. Review
   the selected findings on **Decision** and choose Close Alert or Escalate.
5. Read the feedback and use **Start Again**. Check the fresh notebook, locked
   E6, empty request history and reset transaction filters. Notes and progress
   last for one running attempt.

The initial register includes HKD 280,000 in third-party receipts and a separate
HKD 12,000 salary credit. Its full incoming total is HKD 292,000 and its outgoing
total is HKD 273,000. Referral means internal review of this synthetic case.

## Verified on Windows

- Unity build succeeded with zero reported build errors or warnings.
- The core suite passed 40 tests, including reconciliation, combined filters,
  both request orders and direct referral without obtaining E6.
- At both 1366×768 and 1920×1080, the player passed 155 checks with 41 simulated
  pointer clicks through the Unity input module, raycaster and buttons. Test
  evidence is in `Docs/TestEvidence/M3-1366` and `Docs/TestEvidence/M3-1920`.
- Run `Tests/RunM3.ps1` to rebuild and repeat the two standalone tests. Physical
  mouse feel, readability and navigation are the user playtest items.
