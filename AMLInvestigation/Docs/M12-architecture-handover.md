# 給 Project leader：M12 架構第（1）步交付

2026-11-28；程式盤點基線 ee9b281，仍在指定 codex/m11-home-slots worktree。**只完成文件／圖與實際依據，未開始重構、merge 或 push。** 擁有人已決定 Notebook 未重現點擊只保留風險，不再擴大測試。

## 交付

- [System architecture](SYSTEM_ARCHITECTURE.md)：現有元件、runtime物件關係、資料流／Format1／完成評核、場景與Editor builder、依賴、測試邊界、技術債、來源連結。
- [架構PNG](Architecture/M12-system-architecture.png)／[SVG](Architecture/M12-system-architecture.svg)／[Mermaid](Architecture/M12-modules.mmd)。這是依程式繪製的架構圖，不是新的遊戲截圖或尚未實作設計。
- [source inventory](Architecture/M12-source-inventory.json)／[saved-scene GUID inventory](Architecture/M12-scene-components.json)：71個C#檔的快照與實際scene接線依據；source hash核對通過。
- [Git snapshot](Architecture/M12-git-snapshot.json)：fetch後M12/main、共同祖先與另一clone未推送main的實際位置。
- [有界重構／Git整合方案](M12-refactor-and-git-plan.md)：所有後續步驟均明標未執行。

## 關鍵發現

1. Core是邏輯資料夾，不是獨立Unity assembly；內有System.IO stores，沒有虛構完整Clean Architecture／backend。UI public references與執行序仍有耦合。
2. Home.LoadSave先Resume並丟棄candidate，Presenter.RestoreFile再Resume；建議把同一prepare→apply邊界整理清楚，保留驗證先於改UI與legacywrapper。
3. 只建議額外共享RunM12與ProbeM12Pointer的啟動機制，不順帶改歷史runner、rules、saveformat或全面拆UI。
4. A101／P301／P401是帳戶標籤；實際scenario IDs是M6-L1／P-CLOSE／P-REQUEST，三個saved assets仍是M8.0。沒有修改任何ID／案例。
5. Settings、slot index、checkpoint、completed record與CSV各有自己的現有契約；相似JSON寫法不代表可直接統一復原／發布語意。

## Git實際核對及建議

已fetch：origin/M12與origin/main均為b5c4885，新M12分支尚未含本地M11/M12實作。目前sourcebranch ee9b281與遠端共同祖先8709260；另一GitHub clone的main ca2040b有未推送HANDOVER修改。兩個repo雖同remote，並非同object store／main狀態。

建議在現有worktree另建local delivery branch，保留舊checkpoint；核對後匯入另一clone main，融合b5c4885的HANDOVER consolidation／ca2040b路徑改動及M12新內容。不得整份覆寫handover或遺失ca。整合HEAD必須包含遠端M12及匯入clone main，最後只normal push到M12；遠端main不變，不force。

目前tracked及source可達歷史的指定輸出目錄／學術副檔名候選掃描皆0；Stage3仍需檢查真正publish set。Library／Temp／Builds／TestEvidence／真實存檔評核／私人學術檔不交付。

## 請核對後再開始下一步

請核對R1／R2的順序與範圍，以及M12分支整合方案。此輪只做source／scene／Git盤點、圖與文件驗證，沒有新增Unity／player測試，也沒有把既有自動證據改稱實機驗收。

![M12 現有架構](Architecture/M12-system-architecture.png)
