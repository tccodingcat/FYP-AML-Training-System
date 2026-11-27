# M11 Unity 修改規格：Home、8 存檔位、Records、Settings 與 UI 動畫

供 Codex 實作前審閱｜2026-11-28｜基線：M10（歷史記錄：69 core tests、Windows build 0 errors / 0 warnings、兩解析度共 1,398 項 player checks）｜狀態：補完的規格草案，尚未核准或實作

依據文件：M10-save-management.md、HANDOVER.md、Gemini 的 aml\_investigation\_trainer\_ui.md。本次補完另抽查 GameSaveStore.cs、GameSave.cs、M9HomeMenu.cs、TrainingRecordBook.cs、M9ProjectSetup.cs、M10ProjectSetup.cs 與測試入口；見 §14。未重跑 Core、Unity build 或 player tests；標「Phase 0 驗」的其餘項目仍須在實作前確認。

## 0. 已確認與待定

1. **你已確認**：方向 B，但要與現有遊戲一致，呈現現代、圓滑的遊戲卡通風；7 個手動位已滿時顯示「存檔已滿」，新增手動存檔須先選位並確認覆蓋。超過 7 個的舊存檔不可因新容量限制而遺失。
2. **Settings 仍待你確認**：見 §9，S1 / S2 / S3 是草案方案。
3. **實作細節仍待 Phase 0 核對**：§1.3 的 D3（旁路索引）和 D8（里程碑命名）是可調整的技術提案；超額舊存檔的獨立入口是相容性安排，畫面須讓玩家看得見。

## 1. 範圍、硬性規則、決定

### 1.1 範圍

- 範圍內：Home 四個入口、Load Game（1 Autosave + 7 手動位）、移除改名操作、Records 入口與外觀、Settings、適量 UI 動畫、舊存檔／舊記錄相容；對 M11 調查桌面現有 HUD、按鈕與面板做必要的配色／圓角協調，讓 Home 與遊戲內看起來屬同一作品。
- 範圍外：重排調查桌面（電腦／檔案夾／筆記本）與重畫全部 3D／2D 素材、評分／規則／scenario 版本（維持 M8.0）、Level 2 網絡、雲端存檔、新套件、背景視差與環境循環動畫。

### 1.2 硬性規則（Codex 不得違反）

- **R1** M11 不得主動刪除、改寫、搬移、重命名既有存檔、備份（.bak）或 Attempts 記錄；只有玩家明確確認的 Delete / Overwrite 才可更動目標存檔。例外：現有 GameSaveStore.List 在主檔損壞而備份有效時會從 .bak 復原主檔，屬既有復原行為，須保留並在測試中獨立記錄。一般健康存檔的列表、載入及 Records 瀏覽不得改寫檔案；新欄位索引亦不得在單純瀏覽時寫入。
- **R2** M9 / M10 player 與 M11 共用同一資料夾。M11 新增的任何檔案，M9 / M10 必須能忽略且不出錯；GameSave.Format 維持 1，不重排 enum、不改既有序列化欄位名。
- **R3** 不改評分、PolicyEngine、規則版本；舊記錄不重新計分。
- **R4** 以新增程式為主，避免改動共用腳本而改變舊場景行為。M10 場景與 M10ProjectSetup 不可變更。必要的掛鉤用 nullable 參考並預設舊行為（沿用既有做法）。
- **R5** 不新增套件、不改 Unity 6000.3.27f1、manifest / lock 不變。動畫用自寫輕量 tween（unscaled time），不引入 DOTween / PrimeTween。
- **R6** 保留單一 EventSystem、Input System UI module、Canvas 射線；裝飾 Graphic 一律 raycastTarget = false；保留 M2CasePresenter 50 / M8TransactionEvidence 70 / BranchShift 80 / M9HomeMenu 90 的執行順序，以及 deletedAutosaveAttempt 防重建邏輯。
- **R7** 測試只用生成的 fixture（Temp/M11-tests）；不得觸碰真實 AppData\\LocalLow\\FYP 內資料；不推送、不改遠端、不改學術文件與 synced 檔案。
- **R8** 保留 .meta / GUID；新資產放 Assets/UI/M11/。

### 1.3 決定與假設

| # | 預設決定 | 理由／若不同意 |
| --- | --- | --- |
| D1 | **已確認**：方向 B，現代遊戲卡通風；沿用現有桌面、紙張、深墨色與青綠主色作銜接 | 不直接照搬木紋插畫示意；見 §3 |
| D2 | 8 位 = 1 Autosave + 7 手動（Save 1–7）；Autosave 獨立，不佔手動位 | 沿用 Gemini 共通架構與「單一滾動 Autosave」。這取代 M9 / M10「手動存檔不設上限、每頁 5 列分頁」，也取代 handover 決定 11（改名）與決定 8 的「不設上限」，依據是你這次的指示 |
| D3 | **待核准**：欄位指派存於旁路索引 DataRoot/SaveSlots/p-\<hex>.json | 不改動舊存檔；現有 GameSaveStore.List 只列舉 Saves/p-\<hex>/ 下的 *.json 與 *.json.bak，因此旁路目錄不會被它當成存檔。索引的寫入時機與失敗復原須按 §5、§11 驗證 |
| D4 | **已確認滿位提示**：7 個手動位被佔用時顯示「存檔已滿」；若舊手動存檔超過 7 個，主格仍只顯示 7 位，另設可見的「舊存檔 (k)」入口供讀取／刪除，不隱藏或自動刪舊檔 | 獨立入口是為兼容現有無上限存檔而採用的呈現方式；舊存檔不可作覆蓋目標 |
| D5 | **已確認滿位操作**：有空位 → 存入最小編號空位；7 位全滿 → 顯示「存檔已滿」並開欄位選擇器，玩家選一欄且再次確認才覆蓋 | 絕不自動覆蓋；空位時的快捷儲存維持現有手感 |
| D6 | M11 對玩家只在 Home 提供 Records 入口；調查桌面不顯示 Records tab | 這符合你「放在外面，就是 Home UI 的 Records」的要求。可在 M11 內部重用舊 Records 資料／呈現程式，但 Home 開啟 Records 不應先建立或恢復一個調查 session；M10 舊場景維持原貌。Phase 0 須找出舊測試依賴並另設 M11 測試 |
| D7 | Core 的 GameSaveStore.Rename 與其測試保留，M11 UI 不再呼叫 | 避免破壞 M10 場景與 69 個 core tests；日後另案清理 |
| D8 | 里程碑命名 M11：場景 M11HomeAndSlots.unity，builder M11ProjectSetup，輸出 Builds/M11/Windows/Northline-M11.exe | 沿用 M10 builder 經 M2ProjectSetup.BuildWindows，產品名相同，資料夾因此相同 |

## 2. 現有功能核對

| 功能 | 現況（依文件） | M11 處理 |
| --- | --- | --- |
| Home | M9HomeMenu 負責；入口數量、Save Game / Quit / participant code 位置：Phase 0 驗 | 重做為 4 主按鈕；已存在的 Quit 保留為角落次要鈕，不新增 |
| New Game | 新 GameId、從 A101 起；覆蓋未完成 Autosave 前警告 | 行為不變，換皮 |
| Load Game | 選列 + Load Selected；每頁 5 列；Autosave 與手動同一列表；無 Continue Autosave | 改為 2×4 欄位格；手動存檔不再分頁（舊溢出除外） |
| 載入規則 | 載入手動進度會警告覆蓋未完成 Autosave；AttemptId 已有完成記錄則唯讀開啟最終記錄；版本不符拒絕 | 完全保留 |
| Autosave | 每參與者 1 個滾動檔；約 1 秒檢查、0.3 秒 dirty；Home／失焦／暫停／完成／正常離開 flush；未變不重寫 | 完全保留 |
| 手動存檔 | Save Game 建 GUID 新檔；名稱可改（1–64 字、單行）；無上限 | 改為固定 7 欄、名稱 Save n |
| 刪除 | 右鍵 → DELETE SAVE → 確認；同時刪 .bak；Home 刪 Autosave 後抑制重建 | 保留，套用欄位語意 |
| 改名 | M10SaveEntry 的 EDIT + 行內編輯；GameSaveStore.Rename | UI 移除；Core API 保留（D7） |
| Records | M10 Home 的 Records 會透過 M9HomeMenu.OpenRecords 進入電腦內的 Records page；沒有 active session 時只找有 GameId 且屬現有案例的最近記錄，找不到便提示到桌面查看。TrainingRecordBook.RenderHistory 亦依賴當前 session / scenario | M11 應在 Home 直接瀏覽同一批已保存記錄，無須先進入調查；見 §7 |
| Settings | 文件未記載任何設定畫面（Phase 0 驗） | 新增，見 §9 |
| UI 動畫 | 文件未記載 | 新增，見 §8 |
| 音訊 | 文件未記載遊戲音效（Phase 0 驗） | 因此不建議把音量放進 Settings |

**Gemini 假設與現況的落差**（避免誤實作）：

- Gemini 假設存檔名固定為 Save 1–7；現況是 GUID 檔加任意標題，因此需要 §5 的欄位指派。
- Gemini 卡片示例「Case 02 • Evidence Review」：存檔沒有「階段」欄位。卡片只可由既有 InvestigationProgress 推導（案件 ID／標題、已選 findings 數、已連結證據數、是否已發 request、是否已有最終行動），不新增序列化欄位。
- Gemini 的音量、解析度、文字大小設定在現有專案沒有依據（見 §9）。

## 3. 視覺系統（方向 B，與現有調查桌面銜接）

方向 B 的重點是溫潤、可觸摸的紙張／案件卡，而不是把既有調查桌面換成另一幅木紋插畫。M9/M10 已使用深墨色、暖紙白與青綠的銀行工作桌語言；M11 的 Home、Load、Records、Settings 及遊戲內 HUD 共用同一組色彩、邊框、字級、圓角與按鈕狀態。先抽查現有場景截圖與素材，再定最終 token；以下為設計目標，非已驗證畫面。

| Token | M11 候選值 | 使用與銜接 |
| --- | --- | --- |
| 暖紙底／案件卡 | #F5F0E6；現有 Paper 約 #FAF5E6 | Home 主面板、8 張存檔卡、Records 紙面；按現有場景實測選定一個最終值 |
| 深墨文字／桌面底 | 現有 Ink 約 #172B33 | 沿用既有 HUD 與文件文字色，不突兀轉為全黑／冷色科技介面 |
| 主要互動 | 現有青綠約 #0A6663；B 的銀行綠 #1B4332 作輔助 | 主按鈕先沿用現有青綠；深綠只作層次／標籤，避免 Home 與遊戲內兩套主色 |
| 紙邊／卡片描邊 | 由暖紙底加深的中性色，Phase 0 後定值 | 邊界清楚、柔和，不用厚重黑描邊或擬真紙紋 |
| 金屬強調 | #C89B3C | Autosave 迴紋針、選中卡的少量細節；只作圖示／邊線，不作細字 |
| 危險操作 | 暗陶紅候選 #A63B2B | Delete／Overwrite；檢查白字對比，不把警告紅色用作一般導覽 |
| 文字主／次 | Ink #172B33；次要色待實測 | 案件資訊優先易讀；一般文字對比 ≥ 4.5:1，大字 ≥ 3:1 |
| 造型 | 卡片 12px、按鈕 10px 圓角為起點 | 檔案卡、紙籤、圓滑按鈕共用形狀；用程式生成 9-slice sprite，避免拼湊不同來源素材 |
| 陰影／材質 | 輕微分層陰影、單色紙面 | 不使用即時毛玻璃、照片木紋或未統一授權／畫風的圖庫 |
| 字體 | Phase 1–3 沿用專案 TMP 字體 | 先統一字級與粗細；Outfit / DM Sans 等僅作日後可選方案，須確認字檔授權與字形；截斷用 ASCII `...` |

具體畫面：Home 像放在現有銀行桌上的一張圓角案件封面，四個大按鈕是同一組紙籤；Load 是同色系抽屜／檔案卡，Autosave 用小型金色迴紋針作標記；Records 與 Settings 保持相同卡片、間距與文字層級。案件內容、銀行系統和正式文件仍保持專業可讀，卡通感主要來自形狀、色塊、圖示與輕微動態，不把 AML 案件內容畫成玩具。

Phase 0 須擷取現有 Home 與調查桌面畫面作並排基線；Phase 2 的 M11 截圖要並排審閱 Home、Load、Records、Settings、調查桌面。若任何新增面板與現有桌面明顯不一致，先調整共用 token 與 HUD 外觀，才進動畫階段。

## 4. 需修改的畫面與程式

### 4.1 畫面

| 畫面 | 變更 |
| --- | --- |
| Home | 標題 + 4 主按鈕；Home 主面板依 §3 做成與現有桌面一致的圓角案件封面；Load Game 顯示 (n/8)，滿位時另顯示滿位狀態 |
| Load Game 面板 | 同風格抽屜／檔案卡；2×4 欄位格；頁腳：LOAD SELECTED、BACK；滿位時顯示 `SAVE SLOTS FULL`（即「存檔已滿」）；有超額舊檔時顯示明顯的 `OLDER SAVES (k)` 入口 |
| 新增小視窗 | 右鍵選單、刪除確認、Save 欄位選擇器（僅 7 位全滿）、覆蓋確認、儲存成功 toast |
| Records | Home 入口 + 換皮 |
| Settings | 新面板 |
| 調查桌面 | 保留調查互動與版面；M11 隱藏 Records tab，Save 按鈕改用 D5 的欄位流程；必要時調整 M11 的 HUD／按鈕／面板外觀，使其與 Home 共用 §3 風格。M10 場景不變 |

### 4.2 程式

| 檔案 | 動作 |
| --- | --- |
| Core/SaveSlots.cs | 新增：欄位模型、指派演算法、旁路索引編解碼介面 |
| Core/AppSettings.cs | 新增：設定模型與編解碼 |
| Core/GameSaveStore.cs | 僅新增方法（列出欄位視圖、存入欄位／覆蓋）；現有方法簽名與行為不變 |
| Core/GameSave.cs、LocalStorage.cs、PolicyEngine.cs、M2Investigation.cs | 不修改；若 Phase 0 發現必須改，先回報 |
| Unity/M9HomeMenu.cs | 僅加 nullable 掛鉤，讓 M11 元件接管列表、Save 與 Records 入口；舊場景預設行為不變 |
| Unity/M10SaveEntry.cs | 不修改；M11 場景改用新的 M11SaveSlotCard（保留右鍵處理，無 EDIT） |
| Unity/M11Theme.cs、M11Motion.cs、M11SlotPanel.cs、M11SaveSlotCard.cs、M11SettingsPanel.cs | 新增 |
| Unity/TrainingRecordBook.cs | 保持持久化與 M10 路徑；M11 可新增唯讀 Home Records presenter，或加入只在 M11 使用的可選掛鉤。不能只換按鈕外觀，因現有 RenderHistory 依賴當前 Session / Scenario |
| Unity/M11Diagnostics.cs 或擴充 M9Diagnostics.cs | 保留既有旗標與 \[M9\] 日誌前綴；執行順序 > 110 |
| Editor/M11ProjectSetup.cs | 新增：開啟已存的 M10 場景 → 生成 M11 場景 → 委派 M2ProjectSetup.BuildWindows；不改 M10ProjectSetup.cs |
| Tests/M11Tests.cs、Tests/RunM11.ps1 | 新增（M11Tests 加入 csproj 與 Program.cs 的測試清單） |
| Docs：M11-slots-and-home.md、Implementation-ledger.md、HANDOVER.md、TASKS.md | 完成後更新 |

## 5. 存檔位模型與相容

### 5.1 模型

- 每位參與者：Autosave（1）+ 手動欄位 Save 1–7 = 8。「n/8」為已佔用欄位數（Autosave 計入；超額舊檔不計入 n）。手動 7 位佔滿即顯示 `SAVE SLOTS FULL`，即使用戶仍有超額舊檔也不把數字顯示為 9/8。
- 欄位指派存於旁路索引 DataRoot/SaveSlots/p-\<hex>.json（hex 與 Saves 資料夾同編碼），內容含 Format 與 Assignments（Slot、SaveId）。此路徑不在 Saves/ 內，不符合 M9 / M10 列舉樣式（Phase 0 驗 List 的列舉規則；有疑慮則換副檔名）。
- 索引可採 .tmp + .bak 寫法，但不能假設現有 Persist 對所有失敗情況都有原子性；Phase 0 須決定與測試索引寫入／復原策略。索引不存在、損壞或過期都不得影響存檔本身；失效指派先在記憶體內忽略，於下一次玩家明確 Save / Delete 後才持久化修正。

### 5.2 指派演算法（決定性）

輸入：該參與者所有可讀手動存檔（含由 .bak 復原者）。

1. 先套用有效索引項（SaveId 仍存在、Slot 為 1–7、不重複）。
2. 其餘未指派存檔依 UpdatedUtc 由新到舊（相同則按 SaveId 排序），逐一填入最小編號空位。
3. 填滿 7 位後剩下者為超額舊存檔；主格顯示滿位狀態，另用 `OLDER SAVES (k)` 清楚提供入口。超額檔可載入、可經確認刪除，不得因新容量限制自動刪除或成為覆蓋目標。
4. 單純開啟 Load Game 時只在記憶體內計算指派，不建立或修復索引。首次成功手動 Save、已確認的 Delete 或 Overwrite 後才嘗試寫出索引；寫入失敗要提示且不把已成功的存檔誤報為未儲存，下一次仍可由存檔掃描重建視圖。
5. 新存檔取最小空位；刪除後其餘已持久化指派不重新編號。若有超額舊存檔，按第 2 步由最新的未指派舊檔補入空位並維持滿位提示；否則該位顯示 Empty Slot，滿位提示消失。剩餘超額檔仍可於 `OLDER SAVES` 找到。

### 5.3 顯示名稱

- 新存檔 Name = Save n（寫入存檔 Name 欄位）。
- 舊存檔的 Name 不改寫。若 Name 與 Save n 不同，卡片在主標籤下以次要行（單行、ASCII ... 截斷）顯示原標題。

### 5.4 覆蓋（Overwrite）

**待 Phase 0 驗證後實作**：玩家確認後才更換該欄位存檔內容（沿用既有 SaveId），Name 改為 Save n；不產生新 GUID、不刪其他檔案，溢出項目不可作為覆蓋目標。現有 GameSaveStore 只有 SaveManual（新 GUID）、SaveAutosave、Rename 與 Delete，沒有覆蓋手動 SaveId 的公開 API；必須新增並用生成 fixture 驗證成功、I/O 失敗、.bak 復原與索引一致性。不能只因 SaveManual 回傳 false 就假設磁碟主檔必然未變。

### 5.5 M9 / M10 共存

- M9 / M10 player 在同資料夾新建的手動存檔：M11 視為未指派，依 5.2 納入；7 位已滿則進溢出。
- M9 / M10 刪除了 M11 已指派的存檔：M11 下次列表時在記憶體內忽略失效指派；按 §5.2 的寫入時機更新索引。

## 6. 操作規格

| 操作 | 預期行為 | 失敗／邊界 |
| --- | --- | --- |
| Home 顯示 | 標題 + 4 按鈕，固定順序：New Game / Load Game (n/8) / Records / Settings；7 個手動位被佔用時在 Load 入口或旁邊顯示 `SAVE SLOTS FULL` | 超額舊檔不令 n 大於 8；不顯示其他主入口 |
| New Game | 沿用既有：新 GameId、A101；有未完成 Autosave 先警告；不佔手動位；不動手動存檔與記錄 | 取消 = 無變化 |
| 開啟 Load Game | 8 欄：Autosave 第 1 格（AUTO 標籤，無則 Empty Slot）+ Save 1–7；每格顯示標籤、案件標題、進度摘要、最後儲存時間（本地時區）；空格顯示 Empty Slot；手動位滿時顯示 `SAVE SLOTS FULL`，有超額舊檔時顯示 `OLDER SAVES (k)` | 損壞無備份者略過、有備份者復原（沿用既有行為） |
| 選取 | 點已佔欄位 = 單選高亮、LOAD SELECTED 啟用；空欄不可選、Load 禁用 |  |
| LOAD SELECTED | 走既有載入路徑：載入手動進度前警告覆蓋未完成 Autosave；已有最終記錄者以唯讀最終記錄開啟；版本不符拒絕並顯示原因 | 失敗訊息顯示在面板內，保持選取 |
| 右鍵刪除 | 右鍵已佔欄位（含 Autosave 與 Older saves 項目）→ 選單 DELETE SAVE → 確認視窗（顯示標籤／案件／時間；說明移除此存檔及其復原備份、其他存檔與已完成評核記錄保留；Autosave 加上既有「Home 期間不重建」說明）→ 確認後刪除目標；若是手動欄位且有 Older saves，依 §5.2 補位，否則顯示 Empty Slot；其餘已指派欄位編號不變 | 空欄右鍵無反應；取消／Esc／點外部 = 無變化；刪除失敗保留原狀並顯示訊息 |
| Save（調查桌面） | 有空位：存入最小編號空位並 toast「Saved to Save n」。7 位全滿：先顯示 `SAVE SLOTS FULL`，開欄位選擇器（只列 7 欄）→ 玩家選欄 → 覆蓋確認（顯示被覆蓋存檔的案件／進度／時間，警告色）→ 再確認才覆蓋 | 超額舊檔不列為覆蓋選項；取消不寫任何檔案；寫入失敗顯示訊息，按實際檔案狀態復原 UI，不能假設磁碟必然未變 |
| Home 上的 Save Game | M10 Home 確有 SAVE GAME；M11 不將它列為第 5 個主按鈕。可放入 Load 面板頁腳作次要動作 SAVE CURRENT，與調查桌面 SAVE GAME 共用欄位流程 | 沒有可儲存的未完成調查時禁用；具體擺位待視覺方向核准 |
| 改名 | 無任何入口：不顯示 EDIT、不可行內編輯 |  |
| Records / Settings | Home 直接開各自面板；Records 不先進入調查桌面，Settings 見 §9 | 關閉面板返回 Home；M11 調查桌面不顯示 Records tab |

Esc / 返回沿用既有 modal 規則；面板開啟時，Home 其他按鈕不可互動。

## 7. Records 相容

- 範圍：只換入口與外觀，不改持久化格式、不重算分數、不改匯出（CSV / JSON）。
- Home Records 直接以既有 Records 集合讀取目前 participant 的已保存結果，無須啟動／恢復調查。預設顯示 All Games / All Cases，並提供明確的空狀態；可另設 This Game 篩選，但沒有 GameId 時不可遮住舊記錄。現有 RenderHistory 以當前 session 與 scenario 篩選，不能原封不動當作 Home Records。
- 無 GameId 的舊記錄：以「Earlier records」分組顯示；不寫入 GameId、不搬移 Attempts/ 檔案。Phase 0 用 fixture 核對實際可讀的舊格式，不能單憑里程碑名稱推定全部兼容。
- 分數明細以 M10 現有四項為準：Evidence / Findings / Decision / Links；M8 的 document links 與 transaction links 共用 Links（20 分），後者在現有 Records 另顯示連結數量，不應捏造第五個獨立分數。規則版本及可用的 supervisor feedback 保持原值。
- 既有失敗保留行為不變：未持久化的失敗結果仍顯示 retry，且不解鎖下一檔案。

## 8. UI 動畫

原則：單一轉場 150–280ms；ease-out（對話框可用 ≤ 3% 微彈）；全部使用 unscaled time；無環境循環、無視差。**Reduce Motion 開啟時只做即時狀態切換**（無位移／縮放，透明度變化 ≤ 100ms）。

| 元素 | 動畫 | 時長 |
| --- | --- | --- |
| Home 首次顯示：案件封面 + 4 個紙籤按鈕 | 封面淡入、按鈕由下 8px 淡入，錯開 50ms（整段 ≤ 450ms）；從桌面返回 Home 只做淡入 | 220ms／150ms |
| 按鈕 hover | 底色／邊框漸變，紙籤上浮 2–4px；按下為即時色變 | 150ms |
| 面板（Load / Records / Settings） | 同一桌面上的抽屜／案件卡由右 24–32px 滑入 + 淡入；關閉反向 | 開 240ms／關 180ms |
| 存檔欄位卡 | 面板開啟後依序淡入，錯開 30ms，不位移 | 每張 180ms |
| 選取狀態 | 邊框／底色交叉淡化，不做移動高亮 | 150ms |
| 右鍵選單 | 淡入 | 150ms |
| 確認對話框 | 縮放 0.96 → 1 + 淡入；遮罩淡入 | 200ms |
| 刪除後 | 該卡淡出，Empty Slot 淡入 | 200ms |
| Save toast | 滑入／停留 1.8 秒／淡出 | 200ms／—／200ms |

互動規則：

- 面板按鈕在轉場完成後才 interactable（≤ 280ms）；轉場中被關閉或重開須安全取消，不疊加。
- 提供 M11Motion.IsAnimating 供測試等待；測試預設以 Reduce Motion 跑，另設一輪動畫開啟的檢查。
- 不直接補間 LayoutGroup 子物件（用 CanvasGroup + 包裝層），避免每幀重算版面。
- 不做：背景視差、咖啡蒸氣／日光等持續循環、桌面螢幕脈衝、粒子、大幅紙張旋轉。方向 B 提到的證據書籤與決定蓋章動畫只在日後另案評估；M11 先確保 Home 與遊戲內介面同風格且不拖慢調查。

## 9. Settings（待你確認）

設定為裝置級，存於 DataRoot/settings.json（不在 Saves/、Attempts/ 內，不隨匯出）。檔案缺失或損壞 = 預設值，不拋例外、不阻擋啟動。

| 方案 | 內容 | 評語 |
| --- | --- | --- |
| **S1（建議）** | Reduce Motion（Off / On，預設 Off）+ Display Mode（Windowed / Fullscreen，預設 Windowed） | 新增動畫後必須有 Reduce Motion；視窗模式有實際用途，風險低 |
| S2（最精簡） | 只有 Reduce Motion | 最小；面板只有一項 |
| S3 | S1 + Master Volume | 文件未記載任何遊戲音效，會變成無作用控制；除非 Phase 0 證實有音訊，不建議 |

暫不建議：文字大小與自訂解析度（版面只驗證過 1366×768 與 1920×1080，縮放需重做版面與全套驗收）；語言（現為英文單語）。

行為（以 S1 為例）：變更立即套用並寫檔；Display Mode 於啟動時套用，但命令列含 -screen-width / -screen-height / -screen-fullscreen 時不套用（測試 harness 使用這些旗標）；自動化測試不切換全螢幕，改由你實機驗收。

## 10. 分階段工作

每階段結束須回報：變更檔案清單、實際執行的指令與結果、未驗證事項。閘門通過才進下一階段。

| Phase | 內容 | 閘門 |
| --- | --- | --- |
| 0 | 先唯讀檢查程式與場景，擷取現有 Home／調查桌面作視覺基線；再在授權 checkout 用生成 fixture 重跑 Core 測試（歷史值 69/0）、M10 build 與 RunM10。測試及建置會產生檔案，不能稱作「不改檔」。建立可回復的 Git 基線，回答 §12，回報 §2 各待驗項，並提出對 §5–§9 的修正 | 你看過核對報告；方向 B、滿位提示與確認覆蓋已確認，Settings 及技術實作細節仍須定案 |
| 1 | Core：SaveSlots、索引、GameSaveStore 新增方法、AppSettings；Core 測試（AC-S / AC-C）；不動 UI | 既有 69 測試 + 新測試全過；原檔案 SHA-256 不變 |
| 2 | M11 場景骨架 + 方向 B 的 Theme + Home + Load Game（2×4、右鍵刪除、滿位提示、舊存檔入口、Save 流程、移除 EDIT）；協調 M11 調查桌面的 HUD／按鈕／面板；M11ProjectSetup；harness 更新 | 兩解析度 player / reload 全過；Home 與調查桌面截圖並排審閱 |
| 3 | Records（§7）+ Settings（§9）；3b 可選字體 | 同上，加 AC-R / AC-T |
| 4 | 動畫 + Reduce Motion；動畫開／關兩輪檢查 | AC-A |
| 5 | 全套回歸、證據 Docs/TestEvidence/M11-1366 與 M11-1920、更新文件、列出實機驗收清單 | 你實機驗收：右鍵、Esc、Alt+Tab、縮放、正常離開、無 Unity 的第二台 Windows |

## 11. 驗收條件

通用：測試計數須分開列出（Core / player / reload、每解析度），不與其他里程碑合併；虛擬輸入結果不等於實機驗收。

### 存檔位（AC-S，Core）

- **S1** 無存檔：顯示 Autosave（空）+ 7 個 Empty Slot，計數 0/8。
- **S2** 手動存檔數 k < 7：Save 後新檔寫入最小編號空位，計數 +1，名稱 Save n，其他檔案位元組不變。
- **S3** 7 位全滿：確認覆蓋前不寫任何檔案；取消後所有檔案 SHA-256 不變；確認成功後只有目標存檔主檔及其備份可改變，Autosave 與其餘 6 位不變；不產生新 GUID。I/O 失敗須有專門故障注入測試，確認可復原且 UI 不誤報成功。
- **S3a** 7 位全滿時，Home 與 Load 都顯示 `SAVE SLOTS FULL`；按 Save 先看見滿位提示，再選手動欄位並確認覆蓋。Autosave 獨立，不可選作手動覆蓋目標。
- **S4** Autosave 永不佔手動位；仍是單一 autosave.json；進度未變不重寫（沿用既有測試）。
- **S5** 刪除手動欄位：目標主檔與 .bak 均消失、索引項清除、其餘已指派欄位編號不變；若有 Older saves，按 §5.2 補位，否則該欄為 Empty Slot；新程序重啟後被刪目標不復活。
- **S6** M11 場景中無 EDIT 控制項、無行內編輯入口；harness 斷言 M11 UI 不呼叫 Rename。

### 相容（AC-C，使用生成 fixture）

Fixture：F0 空資料夾；F1 M9 格式 3 個手動存檔含自訂標題；F2 10 個手動存檔（含 64 字元標題）；F3 索引建立後以 M10 風格再新增 1 個存檔；F4 索引損壞；F5 索引指向已刪存檔；F6 主檔損壞 + 有效 .bak；F7 AttemptId 已完成的快照；F8 另一參與者資料夾。

- **C1** 對健康 fixture，直接列舉與讀取存檔、瀏覽 Records、開啟 Settings（不改設定）前後，Saves/ 與 Attempts/ 內既有檔案 SHA-256 完全相同；單純瀏覽也不建立 SaveSlots/ 索引或 settings.json。真正進入遊戲的 Load 流程可能觸發既有 Autosave，另用 U5 和回歸測試核對，不能納入唯讀斷言。F6（損壞主檔 + 有效 .bak）須獨立驗證現有 List 的復原寫入。
- **C2** F2：7 個進主欄位、3 個進 `OLDER SAVES`，同時顯示 `SAVE SLOTS FULL`；10 個都可在 UI 找到、可載入、可經確認刪除，超額舊檔不可作覆蓋目標；Home 計數上限為 8/8。
- **C3** F3：新增存檔依 5.2 納入；F4：損壞索引在記憶體內重建視圖，於下一次明確 Save / Delete / Overwrite 才持久化；F5：失效指派惰性忽略；F6：如 M10 復原主檔並記錄警告；F7：沿用既有完成 Attempt 的載入路徑，不重算；F8：參與者互不影響。
- **C4** M10 風格的 List 對含索引與 settings 的資料夾仍列出全部存檔且無錯誤（驗證 R2）。
- **C5** 沒有任何自動刪除或隱藏舊存檔。

### UI（AC-U，1366×768 與 1920×1080 各跑）

- **U1** Home 恰有 4 個主按鈕且順序正確。
- **U2** Load 面板 8 欄全部可見、無捲動；幾何檢查無重疊；文字不被裁切（含 64 字元舊標題的次要行）。
- **U3** 空欄不可選、LOAD 禁用。
- **U4** 右鍵 → 確認 → 刪除，以及取消路徑（虛擬滑鼠）。
- **U5** 載入 Autosave 與手動存檔後，調查畫面還原至保存時的視圖。
- **U6** 截圖人工審閱並存證據。
- **U7** 兩解析度並排審閱 Home、Load、Records、Settings 與調查桌面：暖紙白／深墨／青綠及卡片圓角一致；文字與案例資料易讀，無突兀木紋、寫實插畫或另一套冷色控制台風格。

### Records（AC-R）

- **R1** 以 fixture（含無 GameId 的舊記錄、不同規則版本記錄）比對 M10 與 M11 的分數明細與規則版本，數值一致。
- **R2** 從新啟動的 Home、沒有 active session / GameId 時，現有 participant 的舊記錄（含無 GameId fixture）仍可見；開 Records 不建立或恢復一個調查 session，M11 調查桌面不顯示 Records tab。
- **R3** 匯出結果與 M10 同 fixture 相同。
- **R4** 持久化失敗的 retry 路徑仍可用。

### Settings（AC-T）

- **T1** 值缺失或損壞 → 預設值且無例外。
- **T2** 新程序重載後設定保留。
- **T3** 命令列 -screen-\* 優先於 Display Mode。
- **T4** Reduce Motion 即時生效，且下次啟動仍生效。

### 動畫（AC-A）

- **A1** 各單一轉場設計時長 150–280ms；以可控時鐘／穩定影格檢查起止狀態與時長範圍，避免用真實執行時的 ±1 幀作為脆弱的硬門檻。
- **A2** Reduce Motion：轉場期間零位移、零縮放。
- **A3** 轉場中連點／關閉／重開：無疊加、無卡死、最終狀態正確。
- **A4** 不受 Time.timeScale 影響。
- **A5** 動畫開啟下，harness 虛擬點擊（等待 IsAnimating）仍全過。

### 建置與回歸（AC-B）

- **B1** M11 build 0 errors / 0 warnings（Windows x64、Unity 6000.3.27f1）。
- **B2** 既有 69 個 Core 測試全過 + 新增測試全過。
- **B3** M10 場景、M10ProjectSetup 無變更，M10 仍可重建。
- **B4** M11 與 M10 的 data root 相同。
- **B5** manifest / lock 無變更。
- **B6** 最終日誌無 runtime exception。

## 12. Phase 0 必須回答的問題

1. 已核對：M9ProjectSetup 有 Home 的 SAVE GAME、QUIT、participant code 控制項；Phase 0 仍須在實際 M10 場景確認位置、尺寸與 CanvasScaler。
2. 已核對：M9HomeMenu.Render 與 M10SaveEntry 顯示名稱、案件及更新時間；手動存檔由 GameSave.Create／畫面輸入產生名稱，現況並非 Save 1–7。Phase 0 須核對 M10 實際畫面。
3. 已核對：GameSaveStore.List 僅在 Saves/p-\<hex>/ 掃描 *.json 與 *.json.bak；有效備份可覆寫損壞主檔。Phase 0 須驗證新索引與 settings 目錄在同資料根下仍完全隔離。
4. Home 是否覆蓋在 3D 桌面場景上；CanvasScaler 設定；並以實際截圖確認紙白、深墨、青綠與目前檔案夾／電腦／筆記本外觀，定下 §3 最終 token。
5. 已確認 M10 Home Records 依賴有 GameId 的最近完成記錄並進入調查電腦頁；TrainingRecordBook.RenderHistory 依賴當前 session / scenario。Phase 0 仍須核對所有舊記錄格式及 M11 Home 獨立瀏覽所需的最小唯讀資料介面。
6. 專案內是否有音訊來源或 Settings 相關程式。
7. 已核對 RunM10.ps1 以 `-Milestone M10` 呼叫 RunM9.ps1；Phase 0 須確認 M11 harness 是否能安全沿用旗標、fixture 與診斷，不因重用而漏測新 UI。
8. 已核對 M10ProjectSetup.Build 會從已存的 M9 場景產生 M10 場景；Phase 0 須設計 M11 builder 只讀取 M10 場景並輸出新場景，確認過程不覆寫 M9 / M10 檔案或 GUID。

## 13. 每次交接回報格式

branch / commit、目標、已核准決定、變更檔案、build / rule / save 版本（rule 仍 M8.0、Format 仍 1）、確切指令與結果、虛擬輸入與實機的界線、未解風險、下一個閘門。

## 14. 本次補完的核對與剩餘決定

本次只完成規格審閱，沒有執行、修改或驗證 M11 遊戲。現有程式提供以下事實基礎：

- `Core/GameSaveStore.cs`：SaveManual 每次產生新 GUID；List 只讀 Saves/ 參與者目錄的 JSON 與備份，且可在主檔損壞時把備份複製回主檔；目前沒有「覆蓋指定手動 SaveId」API。
- `Core/GameSave.cs`：GameSave.Format 現為 1，Name、Id、UpdatedUtc 與 Progress 為現有欄位；M11 不應假設固定欄位已存在。
- `Unity/M9HomeMenu.cs`：Home 有 SAVE GAME、QUIT、代碼輸入；OpenRecords 會打開調查電腦內的 Records page，沒有 active session 時尋找最近的有 GameId 記錄。
- `Unity/TrainingRecordBook.cs`：RenderHistory 依賴目前 session / scenario；目前顯示 Evidence、Findings、Decision、Links 四個分數項，另顯示 M8 transaction links 數量。
- `Editor/M10ProjectSetup.cs`：M10 builder 從 M9 場景複製建立 M10 場景；M11 的獨立 builder 必須避免覆蓋舊場景。

2026-11-28 追加的使用者決定：方向 B，但要與現有遊戲風格銜接，呈現現代、圓滑的遊戲卡通風；手動位滿時顯示「存檔已滿」；滿位後玩家可選 1–7 其中一位並再次確認覆蓋。超額舊存檔保留可見的獨立入口，是為保障舊檔而採用的相容性安排，不能因顯示滿位就讓它們消失。

仍待你確認：Settings 選 S1 / S2 / S3。旁路索引格式、最終視覺 token 和 M11 輸出命名須在 Phase 0 對照現有程式／畫面後確定。Gemini 提供的 `aml_investigation_trainer_ui.md` 已足夠作本次設計依據；目前不需要其完整聊天回覆。
