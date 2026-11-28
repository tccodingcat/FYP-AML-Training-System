# 給 Project leader：M12 架構與 R1 交付

2026-11-28；第（1）步架構已核對，之後只完成批准的R1（code checkpoint c0c55df）；R2留backlog。仍在指定worktree，Git整合／發布另記。Notebook舊miss只保留未知風險，不再擴大調查。

## 交付

- [System architecture](SYSTEM_ARCHITECTURE.md)：現有元件、runtime物件關係、資料流／Format1／完成評核、場景與Editor builder、依賴、測試邊界、技術債、來源連結。
- [架構PNG](Architecture/M12-system-architecture.png)／[SVG](Architecture/M12-system-architecture.svg)／[Mermaid](Architecture/M12-modules.mmd)。這是依程式繪製的架構圖，不是新的遊戲截圖或尚未實作設計。
- [source inventory](Architecture/M12-source-inventory.json)／[saved-scene GUID inventory](Architecture/M12-scene-components.json)：R1後72個C#檔的快照與實際scene接線依據。
- [Git snapshot](Architecture/M12-git-snapshot.json)：fetch後M12/main、共同祖先與另一clone未推送main的實際位置。
- [有界重構／Git整合方案](M12-refactor-and-git-plan.md)：所有後續步驟均明標未執行。

## 關鍵發現

1. Core是邏輯資料夾，不是獨立Unity assembly；內有System.IO stores，沒有虛構完整Clean Architecture／backend。UI public references與執行序仍有耦合。
2. 盤點發現Home／Presenter重複Resume；R1已重用同一candidate，保留驗證先於改UI與legacywrapper。沒有改格式或規則。
3. 只建議額外共享RunM12與ProbeM12Pointer的啟動機制，不順帶改歷史runner、rules、saveformat或全面拆UI。
4. A101／P301／P401是帳戶標籤；實際scenario IDs是M6-L1／P-CLOSE／P-REQUEST，三個saved assets仍是M8.0。沒有修改任何ID／案例。
5. Settings、slot index、checkpoint、completed record與CSV各有自己的現有契約；相似JSON寫法不代表可直接統一復原／發布語意。

## Git實際核對及建議

已fetch：origin/M12與origin/main均為b5c4885，新M12分支尚未含本地M11/M12實作。目前sourcebranch ee9b281與遠端共同祖先8709260；另一GitHub clone的main ca2040b有未推送HANDOVER修改。兩個repo雖同remote，並非同object store／main狀態。

建議在現有worktree另建local delivery branch，保留舊checkpoint；核對後匯入另一clone main，融合b5c4885的HANDOVER consolidation／ca2040b路徑改動及M12新內容。不得整份覆寫handover或遺失ca。整合HEAD必須包含遠端M12及匯入clone main，最後只normal push到M12；遠端main不變，不force。

目前tracked及source可達歷史的指定輸出目錄／學術副檔名候選掃描皆0；Stage3仍需檢查真正publish set。Library／Temp／Builds／TestEvidence／真實存檔評核／私人學術檔不交付。

## R1 驗證與下一步

R1前後同樣26checks／1virtualclick，Core96／27guards通過；saved M9–M12各build0／0，兩解像度相關workflow／reload／recovery均通過（M11／M12兩motion模式）。詳細數字與一次native-focus前提失敗的保留／補跑見[R1報告](R1-restore-refactor.md)。下一步依已核對方案整合ca2040b／最新origin/M12，僅normal push M12；不做R2，不推main。

![M12 現有架構](Architecture/M12-system-architecture.png)
