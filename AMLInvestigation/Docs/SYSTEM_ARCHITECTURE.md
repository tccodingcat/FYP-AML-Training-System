# M12 System Architecture — 現有實作盤點

版本依據：R1 code checkpoint `c0c55df`，2026-11-28。架構第（1）步在19c50b8已經Project leader核對；之後只執行批准的R1，沒有做R2、改規則或新建服務。本文件已更新為R1後實際結構；驗證見[R1-restore-refactor.md](R1-restore-refactor.md)，Git交付見[M12-refactor-and-git-plan.md](M12-refactor-and-git-plan.md)。

## 1. Module Dependency Graph

![目前 M12 架構](Architecture/M12-system-architecture.png)

[可縮放 SVG](Architecture/M12-system-architecture.svg)；[Mermaid 原稿](Architecture/M12-modules.mmd)。實線表示程式依賴／存取，虛線表示 Editor 產物、場景裝配或測試關係。以下是原稿的文字版本：

```mermaid
flowchart TD
  Editor["Editor-only milestone builders"] --> UI["Unity runtime presentation"]
  Editor --> Domain["Core models / investigation / policies"]
  Editor -. writes M12 only .-> Scene["Saved scene + scenario assets + meta GUIDs"]
  Scene -. wires serialized references .-> UI
  UI --> Domain
  UI --> Storage["Core stores + codec interfaces"]
  UI --> Clock["Pure M11Timeline / M12FocusFlow"]
  UI --> Engine["Unity / uGUI-TMP / Input System / URP"]
  Storage --> Domain
  Storage --> IO["System.IO / local JSON + CSV"]
  Tests["Source-linked .NET + player runners"] -. tests .-> Domain
  Tests -. tests .-> Storage
  Tests -. tests .-> Clock
  Tests -. flags + virtual input .-> Diagnostics["Opt-in Unity diagnostics"]
  Diagnostics --> UI
```

**這是邏輯分組，不是已完成的 Clean Architecture／多 assembly 分層。** 專案 Assets 沒有自訂 `.asmdef`；Core、Unity UI、純時鐘與 runtime diagnostics 一起進入預設 runtime assembly，Editor 目錄另屬 Editor assembly。Core 沒有 UnityEngine 引用，但 `GameSaveStore`、`LocalStorage`、`SaveSlotIndexStore`、`AppSettingsStore` 直接使用 System.IO；不能把整個 Core 宣稱為無副作用 domain layer。

## 2. 系統範圍與實作狀態

現有產品是離線、英文、Windows x64 的 AML 教學遊戲。玩家檢視資料、選取及 pin 交易、將文件／交易連到 findings、要求補充資料，最後選 Close 或 internal Escalate。資料是虛構教學資料，內部升級不是對外提交 STR。沒有登入後端、遠端資料庫、同步存檔、多人服務或 AI 語意評分。

- **已實作並有自動驗證證據：** Core調查／評分、M8交易證據、M9–M11存檔／Records／S1 Settings、M12聚焦／裝飾／Format1還原。原證據見[M12-test-report.md](M12-test-report.md)；R1後另完成有界M9–M12回歸，見[R1-restore-refactor.md](R1-restore-refactor.md)。
- **已實作但仍待實機／外部驗證：** 真實輸入、轉場舒適度、原生視窗／DPI／正常離開、第二台 Windows 機、學習成效。Notebook 一次未重現點擊失敗維持未知風險；依最新決定只保留記錄，不再為它擴大測試。
- **已實作並回歸：** R1共用已驗證restore candidate，保留public wrapper。**仍未實作：** R2 runner抽取及其他架構建議。Git整合／發布按交付方案記錄；圖不把提議服務畫成現有元件。
- **未整合／非本輪範圍：** 原型的 network Level2 尚未整合進 M12 桌面；新增規則、案例、Settings、雲端服務或全盤重寫都不是本輪重構。

## 3. 目錄、場景與執行入口

目前盤點為72個 C# production/tooling 檔：Core15、Unity34、Editor23（包括saved-M9 regression entry point）；Assets/Scenes 有15個 `.unity`。這是指定三個程式目錄的盤點，沒有將套件／Library 或 Tests 當產品程式。完整清單、工作樹 SHA256 與詞彙型別引用見 [source inventory](Architecture/M12-source-inventory.json)。引用數是移除基本註解／字串後的詞彙分析，不是 Roslyn call graph，也不包含 Inspector 裝配邊。

| 位置 | 實際責任與閱讀入口 |
| --- | --- |
| `Assets/Scripts/Core/` | Serializable 資料、M2Investigation 草稿、SessionController 生命週期、PolicyEngine、案例工廠、儲存類別。先讀 Model.cs → M2Investigation.cs → PolicyEngine.cs。 |
| `Assets/Scripts/Unity/` | MonoBehaviour 呈現／輸入與 Unity JsonUtility adapters；也混放兩個可脫離 Unity 測試的時鐘和 opt-in diagnostics。 |
| `Assets/Editor/` | 場景／介面產生與 Windows build；不是 player 的 runtime 啟動碼。保留歷史 builder，不從頭重建早期里程碑。 |
| `Assets/Scenes/` | M12DeskFocus 是目前交付場景；M9HomeAndSaves、M10SaveManagement、M11HomeAndSlots 和其他歷史場景保留。 |
| `Assets/Scenarios/` | 版本化 ScenarioAsset；M12 引用三個 M8 資料資產，不在 runtime 自動重新產生案例。 |
| `Assets/UI/M11/`、`Assets/M12/` | 現有圓角 sprite，以及 M12 原創低多邊形 mesh/material。概念圖只在 Docs，沒有作遊戲面板貼圖。 |
| `Packages/`、`ProjectSettings/` | 固定 Unity／套件／輸入／圖形設定。`.meta` GUID 是場景與資產身份的一部分。 |
| `Tests/` | .NET10 harness、player runners、場景保護 hash checks；不會編入一般 Unity player。 |
| `Docs/` | 契約、決策、測試報告、架構／協作文件；TestEvidence 是本機忽略產物。 |

原型 `Investigation.unity` 的 `TerminalUI` 會在 runtime 建立自己的介面並支援 network view；這是另一個歷史前端，並非 M12 額外隱藏的一頁。不能刪除它來「清理未使用程式」，也不能宣稱 M12 已包含它的全部功能。

### M12 場景裝配與啟動

[場景 component GUID 盤點](Architecture/M12-scene-components.json) 從實際 `.meta` 對照 saved scene，而非只讀 builder。場景內各一個 M1DeskController、M2CasePresenter、M3DeskTools、M8TransactionEvidence、TrainingRecordBook、BranchShift、M9HomeMenu、M11HomeShell／SlotPanel／SettingsPanel／HomeRecords、M12DeskFocus／Visuals／Diagnostics，以及3個 M1DeskObject。19個 SaveSlotCard 是各介面重用的呈現物件，**不是19個存檔位**。

M11Motion 由 M11HomeShell.Start 動態 AddComponent；M11Timeline、M12FocusFlow 是純 C# instance，不是 scene component。舊 M3Diagnostics 與 RecordReloadProbe 仍附在 M12 場景，依各自旗標啟動，並非獨立 test assembly。M12PointerTrace 只在明確診斷旗標下建立。

啟動順序有實際契約：M2CasePresenter 的 Awake 初始化 RecordBook 並複製 Scenario；Start 執行序依 M2=50、BranchShift=80、M9HomeMenu=90、M11HomeShell=95、M12DeskFocus=100、M12Diagnostics=130。M1DeskController 沒有自訂 order。不是所有方法都只靠這個順序：Ready、nullable hooks、restore finally 也在保護過渡狀態。重構不可悄悄更換 Start／Awake 或同幀處理順序。

## 4. Runtime 物件責任與耦合

```mermaid
flowchart LR
  Presenter["M2CasePresenter"] <--> Home["M9HomeMenu"]
  Home <--> Shell["M11HomeShell"]
  Home <--> Shift["BranchShift / Guide"]
  Presenter <--> Desk["M1DeskController"]
  Desk <--> Focus["M12DeskFocus (optional)"]
  Focus --> Presenter
  Focus --> Flow["M12FocusFlow"]
  Focus --> Visuals["M12Visuals"]
  Visuals --> Presenter
  Presenter <--> Tools["M3DeskTools + M8TransactionEvidence"]
  Presenter <--> Book["TrainingRecordBook"]
  Presenter --> Draft["M2Investigation"]
  Draft --> Session["SessionController"]
  Session --> Policy["PolicyEngine"]
```

箭頭是 runtime 參考／呼叫，不是 assembly import cycle。這些 UI 雙向關係存在於同一 runtime assembly，由場景公有欄位接線；不能以「Core 沒有 Unity import」推論 UI 已解耦。

- **M1DeskController：** 原生焦點、GraphicRaycaster、Physics ray、hover、三物件 Open／Close、Esc fallback。M12 Focus 是 nullable adapter；舊場景沒有它時走原路徑。
- **M2CasePresenter：** 持有 M2Investigation，將 UI 事件轉成調查操作，刷新文件／Notebook／頁面，capture／restore view；完成後交 RecordBook 寫評核。
- **M3DeskTools／M8TransactionEvidence：** 篩選、清單、request UI；staged selection、pin extract、文件／交易分頁與分頁索引。核心交易 pin/link 狀態在 M2Investigation，staged／頁面狀態在 UI，透過 DeskViewState 保存。
- **M9HomeMenu：** 遊戲身份、開始／載入、rolling Autosave、fingerprint／dirty debounce、Home、退出保存，以及 M10 legacy rename/delete 路徑。M11 經 Modern hook 接管手動 slot UI；M11/M12 沒有 rename UI，舊 API／場景仍保留。
- **M11HomeShell：** Home 頁導航、ManualSlotService、確認／覆蓋／刪除對話框、焦點與 Esc 仲裁；SlotPanel／HomeRecords／SettingsPanel／Motion 已各有責任。M11JsonCodec 同時實作 save/index/settings codec。
- **TrainingRecordBook：** LocalStorage 的 Unity adapter、participant PlayerPrefs、評核 retry／CSV export、舊案分頁；M11HomeRecords 是讀取同一 raw records 的獨立 Home 呈現。
- **M12DeskFocus：** camera／視覺過場、互動 gates、restore／snapshot stabilization。M12FocusFlow 只決定 DeskIdle→Opening→Focused→Closing；M12Visuals 只負責 shell／cover／mask。沒有將 camera pose 寫入 save。

讀取關係的詞彙引用數例子為 M11HomeShell17、M9HomeMenu12、M2CasePresenter13；這是線索，不是品質分數或實際 fan-out。高耦合的具體證據是 Presenter.HomeMenu／Home.Presenter、Focus→Home.Modern.Settings、Home.Shift、Scene public fields，以及多個模組共同寫 CanvasGroup gates。

## 5. 核心模型、案例與評分邊界

| 模型 | 資料／責任 |
| --- | --- |
| ScenarioDefinition | Id／Version／RuleVersion、Accounts、Transactions、Evidence、Requests、Reasons、Rules、Policies、RapidExamples、TransactionLinkRules。 |
| M2Investigation | 活躍草稿：Action?、Notes、Reasons、文件 links、PinnedTransactions、transaction links；capture／resume 與 UI 操作入口。 |
| InvestigationSession | GameId／AttemptId／ParticipantCode、ScenarioId／版本、時間、Available／ViewedEvidence、Requested、Events、RequestRecords、Submission／Result、Completed／FeedbackViewed。 |
| DecisionSubmission | 不可透過可變集合別名回寫的提交 snapshot；包含 evidence/reason IDs、pairs、pins、transaction links、action、request、notes。 |
| EvaluationResult | 四個分項、Total、TriggeredRules、Feedback。PolicyEngine 計算，不由 UI 的 Selected 字樣決定。 |
| InvestigationProgress | Session snapshot + Draft + HasAction + DeskViewState；保留「尚未選 action」與 Disposition enum 預設值的差別。 |
| GameSave | Format1、Id、Name、UpdatedUtc、Progress；checkpoint 與完成評核分開。 |
| SaveSlotIndex／AppSettings | 各有自己的 Format1 sidecar；不是修改 GameSave Format。 |

M12 saved scene 的 Scenario GUID 精確對應：

| 畫面帳戶標籤 | ScenarioDefinition.Id | 資產 | Version／RuleVersion |
| --- | --- | --- | --- |
| A101 | `M6-L1` | `Assets/Scenarios/M8-M6-L1.asset` | M8.0／M8.0 |
| P301 | `P-CLOSE` | `Assets/Scenarios/M8-P-CLOSE.asset` | M8.0／M8.0 |
| P401 | `P-REQUEST` | `Assets/Scenarios/M8-P-REQUEST.asset` | M8.0／M8.0 |

ScenarioAsset.CreateRuntimeCopy 使用 JsonUtility deep copy。Editor 的工廠沿 ScenarioCatalog／M6Cases／M8Cases 演進，保留舊 scenario IDs；player 使用 saved asset 的 Definition，不會每次開遊戲重建 M8Cases。改工廠不等於 saved scene／asset 自動更新。

身份／用語不可混用：GameId 是一局跨案件進度身份，AttemptId 是一次案件調查／評核身份，SaveId 是 checkpoint 檔案身份；它們不是同一個 GUID。Finding 對應 ReasonData 的玩家選擇，SELECTED 不代表答案正確。Evidence 是 authored supporting document；Pinned extract 是從 transaction register 衍生的摘錄，不是另一份獨立來源文件。Staged selection 只是待 pin 的 UI 選取，PinnedTransactions／TransactionLinks 才是草稿內的證據選擇。這些區別會影響 capture／restore 與評分，不能在重構時合併為一個 selectedIds。

SessionController.Request 先 snapshot／evaluate request，再揭露 authored evidence 並返回調查；不是終局提交。Submit snapshot 後鎖定 Completed。PolicyEngine 依 available evidence 啟用規則；M8 linking 為12文件＋8交易，總體25／25／30／20。Pinning 本身沒有分數，notes 不做語意評分。M6Cases／M8Cases 的 policy helpers 是現有 domain 依賴，不在本輪「解耦」時改寫。

## 6. 資料流與持久化契約

```mermaid
sequenceDiagram
  participant UI as Presenter / Home UI
  participant Draft as M2Investigation
  participant Controller as SessionController / PolicyEngine
  participant Store as Save / Record stores
  UI->>Draft: 選 finding / links / notes / request
  Draft->>Controller: Request or Submit(snapshot)
  Controller-->>Draft: available evidence / result / completed state
  UI->>UI: capture view + stabilize transient M12 focus
  UI->>Store: unfinished GameSave OR completed InvestigationSession
  Store-->>UI: success / error / durable result + warning
  UI->>Store: load checkpoint + find completed record by AttemptId
  UI->>Draft: validate/resume before changing live UI
  Draft-->>UI: independent restored investigation
  UI->>UI: restore page/doc/links; end in stable focus
```

### 儲存位置與身份

`TrainingRecordBook.DataRoot` 正常為 Application.persistentDataPath；code 存於 PlayerPrefs key `northline.trainee`。參與者代碼是本機匿名標籤，不是帳戶認證。

```text
DataRoot/
  Attempts/<AttemptId>.json          # 完成評核；備份 .json.bak
  Saves/p-<UTF8 participant hex>/
    autosave.json                   # 一個 rolling slot
    <manual GUID N>.json            # 每個手動 checkpoint 的原身份
  SaveSlots/p-<UTF8 participant hex>.json  # 七個手動位的 sidecar mapping
  settings.json                     # 裝置 S1 ReduceMotion / Fullscreen
  Exports/                          # CSV，依實際 export path
```

各 store 另可能留下 `.tmp`／`.bak`；備份不是額外可選存檔位。Hex 編碼保留 participant 大小寫差異並避開 Windows 保留名稱。M9/M10 方法仍可列出／建立歷史數量的 manual GUID 檔；M11 ManualSlotService 在其 UI 路徑限制七個 manual＋Autosave，超額舊檔仍可 load/delete。這不是全域變更舊格式的七檔硬上限。

**不要硬編碼 AppData 絕對路徑。** 版本化 ProjectSettings 的 productName 是 AML Investigation Trainer；M9–M12 build helper 暫設為 Northline AML Trainer，finally 還原。companyName 是 FYP。因此 Editor／不同歷史 product 的 persistentDataPath 不應假定相同；M9–M12 player 身份則須保留。診斷只在特定旗標下允許 `--record-test-root` override，runner 選用 Temp fixture；目前不是一個強制驗證「只能位於 Temp」的路徑安全服務。

### 保存、還原及失敗處理

- 自動保存：M9HomeMenu 的 .3s dirty debounce／1s polling，用 Progress JSON fingerprint 避免無變更重寫。Home、modal、transient focus 會阻擋相應保存；explicit capture 先穩定 focus。Home 停泊的 view 與目前顯示 Home 是不同狀態。
- 手動保存：M11 shell → ManualSlotService → GameSaveStore.SaveManualAtId；空位取最低位，滿位必須選位確認。確認綁定完整 expected target；覆蓋保留 ID，改變的是該 checkpoint 內容。成功寫檔後會重新掃描，區分 durable data 與 cleanup/index warning。
- 檔案發布：實作用 UTF8、temp、backup、File.Copy／Move；**不是宣稱原子 transaction**。各 store 的復原／寫回策略不同：GameSaveStore.List 和 LocalStorage.Load 可把 backup 還原到 primary；slot index Read 復原保持唯讀，explicit operation 才 commit；Settings.Read 錯誤退預設，不自動改檔。不能無差別抽成一個新「atomic JSON writer」。
- 完成評核：RecordBook.Complete → LocalStorage.Save；失敗留 pending／memory 可 retry，durable completion 才能解鎖後續案件；分數高低不當作解鎖條件。完成記錄與 rolling autosave 分離，舊草稿載入時 matching final record 優先，避免改寫既有完成結果。
- 還原：R1後Home.LoadSave先呼叫Presenter.PrepareFileRestore建立／驗證一次candidate，再在原applying try/finally內ApplyFileRestore；public RestoreFile保留prepare→apply wrapper。SessionSnapshots檢查case/rule version、identity、references、available evidence／pins／links；改live UI之前必須成功。沒有變更驗證規則或格式。
- View：DeskViewState.Surface 的 -1／0／1／2 是既有 desk／computer／folder／notebook 契約；頁面、文件、finding、filter／scroll／staged/extract/link page 等保留。M12 BeginRestore／finally EndRestore 直接落在 stable Focused，不重播 camera animation。

## 7. Editor builder 與資產邊界

`M12ProjectSetup.Build()` 執行 Prepare：打開 saved M11 → 先另存 M12 → 加上 nullable focus／shell／masks／M12PolishSetup → 保存 M12 → 呼叫共用 M2ProjectSetup.BuildWindows。**它不呼叫 M11／M10 regenerators。** `BuildSaved()` 只打開現存 M12 並 build，適合保留手工調整；它也不會自動套用新 Prepare 程式。

M11 builder 同樣從 saved M10 fork；M10 builder 從 saved M9 fork。較早 builder 可能產生情景資產，因此「為了 build latest 而依次重跑 M0–M12」會產生非預期變動。BuildWindows 明確傳單一 scenePath 到 BuildPlayerOptions，故 EditorBuildSettings 的勾選清單不是本次 player 場景的唯一依據。

M12PolishSetup 的五個60-triangle mesh／一個 material 是原創小型裝飾；同路徑用 CopySerialized 保留資產 GUID。支持的 Prepare 會先開 saved M11，避免重跑累加裝飾。這不是對任意 scene 反覆呼叫 Apply 都冪等的承諾。M12 source audit 認定增加312 triangles／2 MeshRenderers，不代表量度過 FPS 或畫面效能改善。

## 8. 關鍵依賴與測試邊界

| 依賴 | 已核對狀態 |
| --- | --- |
| Unity Editor | 6000.3.27f1，revision672d562a42a7。不要用套件文件較新範例自行升版。 |
| uGUI／TMP | com.unity.ugui2.0.0；現有 Canvas／TMP、rounded sprite、GraphicRaycaster。沒有轉 UI Toolkit。 |
| Input | com.unity.inputsystem1.20.1；activeInputHandler1；世界點擊保留 Application.isFocused 與 suppression guard。 |
| Graphics | URP17.3.0；Windows build helper 明確用 Direct3D11。 |
| Tooling | com.unity.pipeline0.9.0-exp.1；Unity CLI 是外部工具，不是 gameplay dependency。 |
| .NET tests | net10.0，CoreTests.csproj 直接 Compile Include 全部 Core＋M11Timeline／M12FocusFlow，不建立 UnityEngine stub。 |
| Installed ≠ used | AI Navigation2.0.16、Timeline1.8.13、Multiplayer Center1.0.1、Visual Scripting1.9.12 已宣告；不能因此宣稱 M12 使用導航、Unity Timeline 或多人功能。M11Timeline 是自寫純 C# 時鐘。 |

Unity adapters 用 JsonUtility；Core tests 用各測試 codec（System.Text.Json），所以 .NET pass 不單獨證明 Unity serialization。M11Phase0Verification 有 native codec／legacy verification；player harness 覆蓋具體 UI／檔案／重啟流程。ManualSlotService／GameSaveStore 的 fault callback 提供部分發布階段 seam；檔案系統仍是真正的隔離 fixture，不是假定已有完整 IFileSystem abstraction。

M12 diagnostics 使用虛擬 Mouse／Keyboard，保留原生視窗焦點要求；明確旗標才執行。它們包含在 player，而非 Unity Test Runner 的 EditMode/PlayMode 測試組件。M12PointerTrace 成功 reference 能觀察當次路徑，不能推斷舊 miss 根因。依擁有人決定停在既有六輪的調查結果，不再擴大 Notebook 測試。

第（1）步只做source／scene／Git與文件圖驗證；第（2）步R1後完成26項前後characterization、Core96/0、27guards、M9–M12兩解像度既定回歸，M11／M12含兩種motion設定。這些不是新的實機驗收，也沒有擴大未知Notebook問題調查；詳細結果／一次native-focus前提失敗補跑見R1報告。

## 9. Conventions 與已知技術債

命名以里程碑演進而非純 feature package；M2／M3／M9 名字不表示它們只用於舊場景。Serializable public fields 配合 JsonUtility，MonoBehaviour public fields 配合 Inspector GUID 接線；不能僅因 public fields 就改 property／名稱。錯誤處理並非單一風格：bool＋LastError、SlotOperationResult.Success/Error/Warning、validation exception、pending retry 各有契約。操作順序與快照深複製也是相容性的一部分。

1. **重複還原準備（R1已處理）。** 盤點時Home.LoadSave丟棄一次Resume結果，Presenter再Resume。現在重用同一已驗證candidate，保留驗證先於改UI與public wrapper；26項前後characterization及M9–M12回歸通過。其餘耦合沒有因這個小改動消失，也沒有改JSON／Resume規則。
2. **跨 UI 互動權責分散。** BranchShift.SetInteraction、M11Motion、M9HomeMenu、M12DeskFocus 都參與 modal／input／保存 gates；過去 source review 確實修過同 Folder refresh 及 idle save modal 覆寫。這是更改傳播風險，**不是 Notebook miss 的已證實根因**。本輪不先做大一統 UI manager；先界定讀／寫方與契約。
3. **測試啟動重複。** RunM12／ProbeM12Pointer 都有視窗啟動、焦點、參數、結果新鮮度／尺寸檢查；實際已發現 reused batch 可能覆蓋證據。可先只共享這兩個 runner 的啟動部分，保留各自測試策略；不要順手重寫 M9–M11 歷史 runner。
4. **儲存與 codec 的重複帶著差異。** M9 nested Codec 與 M11JsonCodec 有重複 JsonUtility 包裝；多個 store 有相似 temp/backup，但不同 durability／recovery 語意。為了少幾行改成 generic persistence framework 的風險高於收益；先保留 store 契約。
5. **實體 assembly 邊界弱、diagnostics 與 runtime 同包。** Core 的 Unity-independent 特性靠 source／測試慣例，未由 asmdef 強制。legacy probes 仍附在新場景。這是後續可評估的維護成本，不代表應立即搬檔／改 assembly 身份／刪歷史 probes。
6. **文件與 repo 身份曾分歧。** GitHub clone 的未推送 ca2040b 已把 active path 改成 GitHub clone；M12 實際仍在指定 worktree。遠端 b5c4885 另合併 HANDOVER 並刪 HANDOVER_FULL。整合時要融合來源、修正舊連結，不以整份覆蓋消除衝突。

這些是可追蹤的維護風險，不是要求重寫。單一 FYP 專案的 Gemini／Claude／Codex 分工不是三個 runtime service 邊界，沒有跨團隊服務拆分的實際需求證據。

## 10. 實際依據與閱讀索引

- [Model](../Assets/Scripts/Core/Model.cs#L6)、[M2Investigation](../Assets/Scripts/Core/M2Investigation.cs#L11)、[PolicyEngine](../Assets/Scripts/Core/PolicyEngine.cs#L12)、[SessionSnapshots](../Assets/Scripts/Core/GameSave.cs#L35)。
- [Presenter capture/restore](../Assets/Scripts/Unity/M2CasePresenter.cs#L233)、[Home load](../Assets/Scripts/Unity/M9HomeMenu.cs#L296)、[Home autosave](../Assets/Scripts/Unity/M9HomeMenu.cs#L108)、[ManualSlotService](../Assets/Scripts/Core/SaveSlots.cs#L100)。
- [Record root](../Assets/Scripts/Unity/TrainingRecordBook.cs#L47)、[LocalStorage](../Assets/Scripts/Core/LocalStorage.cs#L9)、[GameSaveStore](../Assets/Scripts/Core/GameSaveStore.cs#L10)、[Settings](../Assets/Scripts/Core/AppSettings.cs#L9)。
- [M12 builder](../Assets/Editor/M12ProjectSetup.cs#L11)、[shared build helper](../Assets/Editor/M2ProjectSetup.cs#L113)、[M12 focus](../Assets/Scripts/Unity/M12DeskFocus.cs#L8)、[focus flow](../Assets/Scripts/Unity/M12FocusFlow.cs#L5)。
- [Core harness](../Tests/CoreTests.csproj)、[source inventory](Architecture/M12-source-inventory.json)、[saved scene GUID inventory](Architecture/M12-scene-components.json)。
- [本次 Git snapshot](Architecture/M12-git-snapshot.json)：source baseline／fetch後refs／另一clone main／指定輸出檔案掃描；不是未來push前可免除的檢查。
- [資料／規則邊界](Requirements-and-rules.md)、[M8交易契約](M8-transactions.md)、[M12現有證據](M12-test-report.md)、[未知點擊風險](M12-pointer-investigation.md)、[下一步建議與 Git 實況](M12-refactor-and-git-plan.md)。

已核對並完成R1；R2明確留backlog。發布前仍須核對遠端M12新增提交、handover consolidation及祖先／publish-set檢查。上述Git動作的實際狀態記錄在交付方案，不能由本圖推斷已完成發布。
