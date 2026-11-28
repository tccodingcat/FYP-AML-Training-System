# R1 — 共用已驗證的 restore candidate

2026-11-28；架構核對 checkpoint19c50b8，程式基線ee9b281。Project leader核對後只批准R1；R2 runner抽取保留backlog。這是行為等價重構，不是Notebook點擊問題修復。

## 問題與結果

Home.LoadSave原本先呼叫M2Investigation.Resume驗證並丟棄結果，接著Presenter.RestoreFile再runtime-copy scenario／Resume一次。現在Home透過Presenter.PrepareFileRestore只取得一次獨立、已驗證candidate，然後在原本applying try/finally內交給ApplyFileRestore。既有public RestoreFile仍保留，內部prepare→apply，歷史caller無需換API。

驗證依然先於GameId／Case／FileIndex／Home／view的改動。matching final record的選擇與優先權、durability處理、Home.LoadSelected確認、nullable Focus／Modern、BeginRestore與finally EndRestore、原本serialized fields與順序均不變。Core／AML規則／案例事實／Format1／participant路徑編碼／product identity／舊場景與builder未改。

## 修改範圍

- 玩家日常還原邏輯：`Unity/M9HomeMenu.cs`、`Unity/M2CasePresenter.cs`。
- 目標驗證：M12Diagnostics新增明確的`--r1-restore-checks`分支；只有這個分支執行新contract checks，不包含world pointer呼叫。
- `Tests/RunR1Restore.ps1`使用新隔離fixture與不可重用evidence phase；`Editor/R1ProjectVerification.BuildSavedM9`只開／build saved M9，不重新產生或save場景。
- 文件／架構／handover按最終狀態更新。沒有做R2，也沒有改輸入守衛、滑鼠注入時序或新建通用儲存framework。

## 目標 characterization

同一組檢查在重構前／後均通過：**26 checks／1 virtual click／實際1366×768**。覆蓋：

1. 無效reference存檔帶不同有效GameId，Home拒絕後live Case reference／GameId／FileIndex／active狀態／完整draft-view保持原樣，並顯示錯誤。
2. public RestoreFile wrapper同樣在修改live state前拒絕無效資料。
3. 有效草稿還原為獨立instance，但保留AttemptId／GameId、notes、未選action、pins、Folder／document與stable focus。
4. 已durably完成的canonical record優先於同AttemptId舊草稿；Submission／score／completed身份保留，不新增重複評核，清除自己的rolling draft Autosave。
5. 舊public wrapper直接還原final record仍保持同一契約。

最初fixture漏了既有提交必需的finding／support link，所以原版本正確拒絕Submit；補齊fixture後baseline通過。失敗evidence保留，不當作玩家bug或R1的RED→GREEN。這輪是passing characterization→refactor→same passing checks。

Evidence：`Docs/TestEvidence/R1-restore/before-refactor-valid/`與`after-refactor/`；最初setup failure在`before-refactor/`。Build／player logs都在TestEvidence，避免Unity清理Temp。儲存fixture仍在Temp/M12-tests，從未使用真實AppData記錄。

## 回歸驗證

Core：96 passed／0 failed。M12 protected27 byte hashes＋exact Unity pin通過。M9／M10／M11／M12均從saved scene重新build，BuildReport各0 errors／0 warnings。

| Suite | 每個實際1366×768／1920×1080的結果 |
| --- | --- |
| M9 workflow／fresh reload | 292 checks／55 virtual clicks；200／9 |
| M10 workflow／backup reload | 488／81；211／9 |
| M11 Reduce Motion workflow／reload／recovery | 706／55；63／6；65／6 |
| M11 animated workflow／reload／recovery | 703／54；63／6；65／6 |
| M12 Reduce Motion／animated／fresh reload | 293／50；298／54；每模式reload9／0 |

各套數字是各自檢查，不應加總宣稱unique coverage。Fresh-context唯讀source reviewer未發現阻擋項，核對了prepare先於live mutation、try/finally與public wrapper；reviewer沒有執行tests／build。

M12動畫1366有一輪在送出world pointer前因Application.isFocused=false停止；原生焦點前提失敗已存`R1-regression/discarded-native-focus`，只補跑同一動畫組一次後兩解像度通過。沒有改guard／runner或新增Notebook重現。它不是歷史OpenCount miss的根因證據。最終28份accepted regression logs指定例外／失敗掃描0hits，結果另存`R1-regression/accepted-results.json`；所有結果字串核對實際解像度。舊場景／Core byte guards再次通過。

## 重現命令與限制

從repository root：

```powershell
./AMLInvestigation/Tests/RunR1Restore.ps1 -Phase <fresh-phase-name>
dotnet run --project AMLInvestigation/Tests/CoreTests.csproj -p:UseSharedCompilation=false
./AMLInvestigation/Tests/VerifyM12Guards.ps1
./AMLInvestigation/Tests/RunM9.ps1
./AMLInvestigation/Tests/RunM11Phase0.ps1
./AMLInvestigation/Tests/RunM11.ps1
./AMLInvestigation/Tests/RunM11.ps1 -MotionOn
./AMLInvestigation/Tests/RunM12.ps1
./AMLInvestigation/Tests/RunM12.ps1 -MotionOn
```

Core的TEMP/TMP設於本checkout的Temp/M12-tests/core。Pinned Unity6000.3.27f1，CLI build methods：M12ProjectSetup.BuildSaved、R1ProjectVerification.BuildSavedM9、M11Phase0Verification.BuildM10Baseline、M11ProjectSetup.BuildSaved。R1 build logs位於TestEvidence/R1-restore與R1-regression；既有runner runtime logs在各自Temp，原有結果文字已另存R1-regression/pre-refactor-results。

這些是虛擬輸入／callback層及持久化回歸，不是實機舒適度、DPI／原生退出、第二台機或學習成效驗收。依擁有人決定，Notebook舊miss只保留未知風險，不在此輪擴大重現；常規M12回歸是還原變更的相容性驗證，不是新的pointer調查。

R1通過後按已核對方案整合ca2040b與最新origin/M12，再只normal push至M12；main與另一clone工作保持。最後publish狀態另記，不能把計畫當已推送。
