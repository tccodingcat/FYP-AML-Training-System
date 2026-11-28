# M12 有界重構與 Git 交付方案

2026-11-28。第（1）步基線ee9b281、架構checkpoint19c50b8已核對；之後只實作批准的R1，code checkpoint c0c55df。[還原重構與回歸結果](R1-restore-refactor.md)已完成；R2留backlog。本文件後半保留安全Git交付流程，實際整合／發布狀態另附。Notebook未重現點擊只維持風險記錄，不因此擴大測試。

擁有人指定依次：架構核對 → 有界重構 → selective push，目標GitHub **M12**。Project leader已核對架構並限定R1；R1回歸後依此流程進行第（3）步，不另做R2或更新main。

## 1. 建議重構清單

### R1 — 將重複 restore 準備整理為 prepare → apply（建議優先）

**現況：** [M9HomeMenu.LoadSave](../Assets/Scripts/Unity/M9HomeMenu.cs#L296) 在改 live state 前呼叫 M2Investigation.Resume，丟棄回傳 candidate；接著 [M2CasePresenter.RestoreFile](../Assets/Scripts/Unity/M2CasePresenter.cs#L240) 再 runtime-copy scenario 並 Resume。這是有意保護「驗證先於 UI 變動」，但候選物件建立與驗證重複，Home 也知道較多 domain restore 細節。

**建議：** 讓 Presenter 提供一個 prepare 方法，回傳已驗證、獨立的 M2Investigation candidate；Home 在原本驗證位置只 prepare 一次，再在原本 applying try/finally 內 apply。保留現有 public RestoreFile wrapper，供歷史／diagnostic caller 維持原語意。apply 只做原本 UI／view 裝配，不改 SessionSnapshots／Resume／格式／規則。不在 UI fields 或 Save 裡序列化新服務。

**有界檔案：** M9HomeMenu.cs、M2CasePresenter.cs；只在需要時加 target characterization test。暫不拆整個 Presenter、Home，亦不建立通用 event bus／service locator／repository framework。

**必須保持：** invalid save 在改 GameId／Case／Home/view 前失敗；matching completed record 仍優先；applying finally、BeginRestore/EndRestore、頁面／文件／Notebook finding／filter／pin／notes 還原不變；legacy null Focus／Modern 行為不變；手動載入的 Autosave 確認及 durable-result gate 不變。

**驗證：** 先保留現在的 passing characterization；對實際缺口補 invalid-load 不改 live state、completed-record precedence 的 target checks。重構後跑 Core、native codec／Format1相關檢查，以及影響到的 M9–M12 load/save/player 回歸。這是行為等價重構，不把舊 Notebook miss 當成已找到原因或 RED→GREEN bug fix。

**停止條件：** 如果需要改 GameSave／Scenario／PolicyEngine、改其他 milestone builders／serialized fields，或無法保留 public wrapper 的現有語意，先停止擴張，交回核對。

### R2 — 只共享兩個 M12 runner 的 player 啟動機制

**現況：** [RunM12.ps1](../Tests/RunM12.ps1) 與 [ProbeM12Pointer.ps1](../Tests/ProbeM12Pointer.ps1) 重複參數引用、啟動、一次性 AppActivate、等待、結果新鮮度／尺寸等檢查；probe 另有180s上限、binary hashes、不可重用 batch。這次實際已修正一項 evidence overwrite 風險，重複實作可能再分歧。

**建議：** 一個只服務這兩個 runner 的 shared PowerShell helper，參數明確傳 exe、args、output/log、timeout；只處理啟動／等待／結果驗證機制。各 runner 保留自己的 width/mode/reload、fixture、hash／batch、bounded investigation 策略。預設保持既有行為；不要把 probe 的更嚴策略無聲套用到所有歷史 runner。

**有界檔案：** RunM12.ps1、ProbeM12Pointer.ps1、新 helper；不改 C# player、M9–M11 runners、輸入守衛或診斷按鍵時序。

**驗證：** reuse batch 在啟動前拒絕且既有 manifest 不變；參數含空白的路徑正確傳入；失敗／尺寸不符／過期結果不可算 pass；正常一輪 workflow＋reload 驗證 helper 接線。這是 runner 回歸，不恢復無限 Notebook 重現。

### 本輪不建議順帶做

- 大一統 modal／interaction manager：目前寫入時序有已驗證例外和過去真實回歸，先保留現況。
- 通用 JSON／atomic filesystem framework：各 store 恢復、backup、warning／durable semantics 不同。
- asmdef 全面切割、搬動 MonoBehaviour／改 public serialized 名稱、刪 legacy frontend／probes：會放大場景與 historical build 風險。
- AML 規則、case IDs／facts、score weights、save Format／participant encoding／product identity：禁止作為本輪重構內容。

**核對後決定：本輪只做R1；R2留backlog。** 不因架構盤點發現其他債務就全部處理。

## 2. Git 實況（已 fetch 核對）

遠端：`https://github.com/tccodingcat/FYP-AML-Training-System.git`。本階段已執行一次 `git fetch --no-tags origin`；只更新本機 objects／remote-tracking refs，沒有改 branch content／main 工作檔。以下是當時觀察，不是未來 push 前可省略的檢查。

| 位置／ref | 實際狀態 |
| --- | --- |
| 指定 M12 worktree | `C:\Users\tc\.codex\worktrees\m11-home-slots\Fyp prototypr`；branch codex/m11-home-slots，source HEAD ee9b281。架構文件提交後 HEAD 會向前。 |
| Git common dir | `C:\Users\tc\OneDrive\Documents\ChatGPT\Fyp prototypr\.git`；這是 linked worktree，不是獨立 repo。其本地 main8709260 仍在原 OneDrive checkout。 |
| 實際 origin/main | `b5c48857cb8b2a317c46cfc7337e2196e8a02bab`。 |
| 實際 origin/M12 | **同為 b5c48857cb8b2a317c46cfc7337e2196e8a02bab**，新 branch 已出現，起點是原 M10 repo＋handover consolidation，尚不含本地 M11/M12實作。不能按分支名稱推斷內容。 |
| 另一個 clone | `C:\Users\tc\Documents\GitHub\FYP-AML-Training-System`；main ca2040b，在 b5c4885 上多一個未推送的 HANDOVER 修改；開始檢查時工作樹乾淨。 |
| 共同祖先 | fetch 後 `git merge-base HEAD origin/main` 精確為87092609d68b9ede507ac2c5a10a674fce2eebf0；source ee9b281 相對遠端 b5 是7個本地／1個遠端獨有提交。 |

```mermaid
flowchart LR
  Base["8709260 shared base"] --> Remote["b5c4885 origin/main + origin/M12"]
  Remote --> LocalDoc["ca2040b other clone main; unpublished"]
  Base --> Phase0["d4be03a / e14ccbe"]
  Phase0 --> M11["fd85e0b M11"]
  M11 --> M12["64d6b5b /329511d /e9bc204 /ee9b281 M12"]
  M12 -. future, not executed .-> Integration["codex/m12-delivery + reviewed merges"]
  LocalDoc -. preserve ancestry / content .-> Integration
  Remote -. re-fetch before push .-> Integration
  Integration -. normal fast-forward push only .-> Target["remote M12; main untouched"]
```

同 remote 不代表同 object store 或同 main。fetch 前目前 worktree 沒有 b5c4885 object，另一 clone 沒有 ee9b281 object；現在 worktree 已有 remote object，仍未把 ca2040b 匯入或合併。沒有在別人的 clone 改檔／切分支。

### 已識別的內容衝突

遠端 b5c4885 相對8709260 **只**改 `Docs/HANDOVER.md` 並刪 `Docs/HANDOVER_FULL.md`，意圖整合為單一完整交接。ca2040b 又把 active path 改到 GitHub clone、改成 relative links，並註明 clone 不含 build。M12 branch 的短 HANDOVER 則包含新里程碑、測試／風險，仍引用 HANDOVER_FULL。

因此不能整份選 ours/theirs：要保留 consolidated technical context、ca 的可攜連結／clone build 說明，更新為實際 M12狀態和可切換路徑，修正 HANDOVER_FULL stale links。GitHub clone 在本次盤點仍是M10 source，不應把它寫成已含最新M12；推送M12後，協作者須 checkout該分支並本機重建。

## 3. 後續安全整合方案（本階段不執行）

1. **先過架構核對 gate，再完成有界重構／回歸並做本機 checkpoint。** 保持目前 worktree 路徑，避免多開 Unity project；不重寫或 reset 原 main。
2. **重新 fetch origin，核對遠端 M12 是否多了他人工作。** 普通 fetch／merge，不使用 force push。若 branch 起點／差異已改，更新方案，不套用今天的 SHA 假設。
3. **唯讀匯入另一 clone 的 main 到 local tracking ref**（如 refs/remotes/local-github/main），不修改它的 main／工作檔。確認 ca2040b 仍存在且是否有新 local commits；保留其全部工作，不只按檔案複製。
4. **在同一 worktree 建本地 `codex/m12-delivery` 整合 branch**，保留原 codex/m11-home-slots checkpoint。若其他 clone main 仍包含 remote M12 tip，merge 該 main 可一次包含 b5／ca；否則將 remote M12 新提交及 clone main 都合併。只解已檢視內容衝突，不做整份覆蓋。
5. **驗證祖先與 diff。** 必須確認 fetched origin/M12 和匯入的 clone main 都是交付 HEAD 的祖先；main 本身不作 push 目標。再檢查整合引起的 source／scene／meta 變更、文件連結與 relevant regression。M9–M12 behavior／case／save契約不得變。
6. **檢查實際 tracked publish set 與可達歷史。** `.gitignore` 不能排除早已 tracked 的檔案；不能把「selective push」理解為 push 指令自動挑幾個檔。應先做好正確 commits／merge，再 normal push 完整交付分支。
7. **僅正常推送 HEAD 到遠端 M12。** 擬用 `git push origin HEAD:refs/heads/M12`，不推 main、不 `--all`、不改 remote、不 force。push 前若遠端已前進，正常拒絕就 fetch／核對／整合，禁止覆寫。之後以 ls-remote確認遠端M12等於交付commit。

以下只作核對清單，**尚未執行 merge/push**：

```text
git merge-base --is-ancestor origin/M12 HEAD
git merge-base --is-ancestor refs/remotes/local-github/main HEAD
git diff --name-status origin/M12...HEAD
git status --short
git push origin HEAD:refs/heads/M12
git ls-remote --heads origin M12 main
```

## 4. Selective publish 範圍

**應包含：** 專案需要的 Assets（Scripts／Editor／Scenes／ScenarioAssets／UI／materials／meshes及全部相應 `.meta`）、Packages manifest／lock、ProjectSettings、Tests的source／runners／csproj、根 README／AGENTS／ignore、必要 Docs（契約／架構／build／協作／人工驗收說明及批准的設計參考）。保留先前 milestone 必需資產與 GUID；不能只上傳新的 .cs。

**排除：** Library、Temp、Obj、Logs、UserSettings、Builds、Tests/bin／obj、Docs/TestEvidence、真實 AppData saves／Attempts／exports、學術／私人根檔（Word／PDF／PPT／私人腳本等）、環境秘密。生成的遊戲 build 不走 Git 交付；clone 後按固定版本重建。

本階段 `git ls-files` 及 `git rev-list --objects HEAD` 的禁用輸出目錄／docx-pdf-pptx-xlsx候選掃描各為0；[Git snapshot](Architecture/M12-git-snapshot.json)記錄觀察。這不是內容秘密全掃，也未覆蓋未來整合後的完整交付歷史。Stage3還要檢查新增 commits／merge結果和可達歷史，保留人工必要文件清單。文件用的 authored 架構SVG／PNG不是player TestEvidence，應隨必要架構文件交付。

## 5. 第（1）步交付與核對項

- [SYSTEM_ARCHITECTURE.md](SYSTEM_ARCHITECTURE.md)＋[架構圖SVG](Architecture/M12-system-architecture.svg)／[PNG](Architecture/M12-system-architecture.png)／[Mermaid](Architecture/M12-modules.mmd)。
- Source inventory、saved-scene GUID inventory 提供實際程式／場景依據；文字明列 source／歷史自動證據／待實機驗證／未實作方案。
- 架構及 Git 方案已核對，R1 已完成。2026-11-29 已驗證整合祖先、檔案及可達歷史並正常推送 M12，詳見[交付報告](M12-delivery-report.md)。R2 留待日後決定。
