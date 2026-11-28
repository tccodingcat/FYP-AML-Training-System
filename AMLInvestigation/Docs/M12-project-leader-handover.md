# M12 給 Project leader 的進度交接 — 2026-11-28

M12 優先實作及自動驗證已完成，等待擁有人實機驗收。這份文件連同下列三張實際遊戲截圖交付；概念圖並非完成證據。

## Notebook 點擊根因調查結果

按有限重現方案完成：原 e9bc204 建置2輪、固定診斷建置4輪，均通過，沒有重現舊失敗。原建置293項／50次虛擬點擊各2輪；診斷建置1366 Reduce Motion293／50各3輪，1920動畫298／54共1輪。雜湊確認同組二進位固定，未改輸入守衛、事件或玩家邏輯。

只新增 opt-in 記憶體診斷，失敗才匯出逐幀狀態，另明確保留一輪成功 Notebook 對照：第77幀焦點有效、滑鼠／ray指向Notebook、無UI遮擋、抑制期限已過，OpenCount11→12。這不是舊失敗當幀的證據，根因仍未知，沒有玩家修正或RED→GREEN聲稱。診斷建置0/0、Core96/0、27保護雜湊通過。另修正測試runner重用batch可能覆寫證據的問題，已驗證拒絕重用；這不是遊戲點擊修正。

[完整調查與成功記錄](M12-pointer-investigation.md)包含重現上限、雜湊、狀態記錄及限制。此輪沒有UI修改，不另製作外觀圖；每輪正常player截圖僅作成功流程背景，不能當失敗畫面。仍需實機快速點擊／Esc／跨物件及視窗焦點驗收。

## 審閱後的小批視覺拋光

在原 M12 範圍內繼續完成：Folder 穩定畫面新增掀起的封面、鉸位及紙疊；Notebook 新增封面內襯、中央凹槽及頁邊。工作枱只修兩件物件：電腦邊框／底座，以及筆記本封面／紙頁，以簡單倒角及紙邊分隔改善外形。文字、按鈕與碰撞區保持原位，沒有寫實材質或新光影效果。

最終建置0 errors／0 warnings；兩個解像度各完成 Reduce Motion293項／動畫298項，兩種模式的重啟讀檔各9項通過。Core96項、27個保護雜湊及 Unity版本通過。新增幾何成本312個三角形、2個MeshRenderers；未量度或宣稱FPS改善。共享 runtime、舊場景／規則均未修改；M10／M11沿用此前回歸證據，本次沒有重跑其 player。

有一輪 Notebook 世界物件點擊未通過，同一建置其後四輪通過，原因尚未證實；失敗記錄已保留，請實機特別檢查快速點擊。獨立程式／資產審查未發現阻擋項。以下截圖已更新為本次實際畫面；[工作枱1920×1080](TestEvidence/M12-1920/desk.png)另可查看兩件物件外形。實機手感、原生視窗／輸入及第二台機驗收仍待擁有人確認。

## 目前版本與交付

- Worktree：`C:\Users\tc\.codex\worktrees\m11-home-slots\Fyp prototypr`
- Branch：`codex/m11-home-slots`；原 M12 實作提交：`64d6b5b`，交接329511d（由 M11 `fd85e0b` 繼續）；最新小批拋光見本文件上節及 Git log。
- Unity：6000.3.27f1；場景：`Assets/Scenes/M12DeskFocus.unity`。
- [新遊戲](../Builds/M12/Windows/Northline-M12.exe)：複製遊戲時須保留整個 Windows 資料夾。
- [測試報告](M12-test-report.md)、[技術實作](M12-desk-focus.md)、[總交接](HANDOVER.md)、[執行記錄](M12-progress.md)。

## 已實作及自動驗證

1. 三物件短距離鏡頭聚焦，電腦顯示器薄邊框、下巴及電源燈。
2. Case Folder 掀蓋及遮罩展開；Notebook 封面與雙頁展開。保留寬文件、雙頁內容及現有輸入框尺寸，概念圖沒有作為遊戲 UI 貼圖。
3. 聚焦時隱藏背景工作枱頂欄／提示／獨立存檔訊息，只保留介面內 Guide／Home／Save／Back 一組操作。過場完成後才開放互動。
4. Transactions 捲動區與固定頁腳分隔；文字、金額、筆數及標籤繼續讀取遊戲資料。
5. Reduce Motion 沿用 S1，鏡頭／FOV／封面變換不移動。支援 Esc、忙碌／重複點擊保護、跨物件切換，以及直接還原穩定存檔畫面。

| 最終檢查 | 結果 |
| --- | --- |
| Core | 96 passed / 0 failed |
| M12／M11／M10 建置 | 各 0 errors / 0 warnings |
| M12 Reduce Motion | 每個解像度 293 checks / 50 virtual clicks |
| M12 動畫開啟 | 每個解像度 298 checks / 54 virtual clicks |
| M12 重新啟動讀檔 | 每個解像度、每模式 9 checks / 0 clicks |
| 解像度 | 實際 1366×768 及 1920×1080，runner 核對尺寸 |
| M10／M11 回歸 | 兩個解像度通過；各套精確數字見測試報告 |
| 相容性保護 | 27 個保護雜湊及 Unity 版本一致；Core／格式／評分／舊場景保留 |
| 最終 M12 執行記錄 | 8 份，指定例外／失敗掃描 0 hits |

獨立 source review 的同 Folder TX／文件刷新及 idle desk 存檔對話框穿透問題已修正，新增失敗後通過的回歸驗證。測試使用隔離合成存檔；沒有使用真實 AppData 存檔或歷史評核記錄。沒有 push／merge。

## 實際遊戲截圖

**電腦／Transactions，1920×1080，清單捲到底部。** 可檢視顯示器外框、單一操作列及頁腳空間；圖中資料是測試當下遊戲狀態。

![M12 Computer Transactions 1920×1080](TestEvidence/M12-1920/transactions-bottom.png)

**Case Folder，1920×1080，開啟後的文件 E6。** 保留寬紙面、動態文件／TX 標籤及跨物件操作。

![M12 Case Folder 1920×1080](TestEvidence/M12-1920/folder-last-document.png)

**Notebook，1366×768，擁擠內容／證據連結及已輸入筆記。** 左右雙頁維持原本分工。

![M12 Notebook 1366×768](TestEvidence/M12-1366/notebook-crowded.png)

以上是實際 standalone player 截圖。其他解像度、動畫中途及重新讀檔截圖在對應 TestEvidence 目錄，動畫模式在 MotionOn 子目錄。建置與 TestEvidence 是本機忽略產物，不會隨 Git 自動傳到另一台電腦。

## 待實機驗收／下一步

自動流程使用虛擬輸入，尚未代替：真實滑鼠／鍵盤輸入、快速連點與 Esc 手感、動畫舒適度、Alt+Tab、視窗縮放／DPI／全螢幕、正常離開，以及沒有 Unity Editor 的第二台 Windows 機測試。

請以已批准的 M12 brief 與概念圖審閱畫面及實作範圍，再由擁有人確認實機體驗。大量 3D 模型／光影拋光、Level2 整合、額外 Settings 或評分修改未納入本次；未開始新的里程碑。此進度匯報不代表實機驗收或新範圍批准。

之後交接沿用「完成內容＋版本／檔案＋驗證／限制＋實際截圖＋下一步」格式，同時交付聊天文字及本機文件。
