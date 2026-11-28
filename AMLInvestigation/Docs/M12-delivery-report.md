# M12 架構、R1 與 selective publish 交付報告

2026-11-28。架構review19c50b8；R1 code checkpoint c0c55df；架構更新2750087。擁有人指定交付GitHub **M12**，保留main與另一clone的ca2040b，不force push。R2未執行，Notebook舊miss只留風險。

## 已完成內容與驗證

[系統架構](SYSTEM_ARCHITECTURE.md)及[PNG](Architecture/M12-system-architecture.png)／[SVG](Architecture/M12-system-architecture.svg)／[Mermaid](Architecture/M12-modules.mmd)明確描述實際Core／UI／Editor／測試與資料契約。R1只整理Home／Presenter的重複restore preparation，public wrapper、驗證先於live state、completed record precedence、Format1／規則／案例／舊場景不變。

[R1完整報告](R1-restore-refactor.md)：before／after characterization各26checks／1virtualclick；Core96/0、27guards＋Unity pin；saved M9–M12 builds各0errors/0warnings；每個實際1366×768／1920×1080：

| 套件 | workflow／reload等結果（checks / virtual clicks） |
| --- | --- |
| M9 | 292/55；reload200/9 |
| M10 | 488/81；backup reload211/9 |
| M11 reduced／animated | 706/55／703/54；每模式reload63/6、recovery65/6 |
| M12 reduced／animated | 293/50／298/54；每模式fresh reload9/0 |

28份accepted regression logs指定例外／失敗掃描0hits。一輪M12動畫在world input前因原生焦點前提失敗而停止，保留記錄並僅補跑同組一次後通過。這不是Notebook舊miss根因證據，也沒有改守衛。初始R1 fixture漏選finding/link後被原規則正確拒絕，修正的是測試前提；R1本身是passing characterization→refactor→same passing結果，不宣稱bug RED→GREEN。

## 最終 production diff 與診斷取捨

**整份M12相對遠端起點b5c4885**包含先前已驗證M11／M12實作，並非只有本次R1。全部tracked paths及相對該起點的逐檔status見[publish manifest](Architecture/M12-publish-set.json)：Core的M11 slots/settings支援、Unity Home／focus／visuals、Editor builders、M11／M12場景、原創UI／mesh／material／meta，以及必要Tests／Docs。不要把本次小改動數量誤當整個分支diff。

**本次R1相對19c50b8：**

| 檔案 | 目的與是否影響一般玩家流程 |
| --- | --- |
| Unity/M9HomeMenu.cs | 玩家邏輯：先PrepareFileRestore，於原applying try/finally中ApplyFileRestore，重用同一candidate。 |
| Unity/M2CasePresenter.cs | 玩家邏輯：新增internal prepare/apply邊界；保留原public RestoreFile wrapper與focus finally。沒有新serialized field／scene binding。 |
| Unity/M12Diagnostics.cs | opt-in regression source：新增`--r1-restore-checks`目標契約分支；正常啟動在沒有diagnostic主旗標時yield break，不建立虛擬裝置或執行fixture。沒有滑鼠／焦點／guard時序改動。 |
| Editor/R1ProjectVerification.cs＋meta | Editor-only saved-M9 build entry，避免為回歸重新產生歷史場景；不編入player。 |
| Tests/RunR1Restore.ps1 | 可重現契約檢查、獨立fixture、拒絕覆寫既有evidence；不編入player。 |
| R1文件／架構快照 | 結果、限制與來源記錄，不是新的遊戲功能。 |

R1驗證source刻意保留供協作／回歸，不當作一次性的臨時程式；M12本來就有以主旗標啟動的runtime diagnostics，這些不是獨立Unity test assembly。既有pointer trace／歷史probes也仍是明確opt-in；此輪不藉「清理」刪除歷史相容工具。若之後要做release stripping，應另定build／驗證契約，不在R1暗改。

**PM指出的四個設定逐項核對：**

- Assets/Settings/PC_RPAsset.asset
- Assets/Settings/UniversalRenderPipelineGlobalSettings.asset
- ProjectSettings/GraphicsSettings.asset
- ProjectSettings/ProjectSettings.asset

本輪開始工作樹乾淨；Unity import/build後這四檔只有line-ending effect，Git內容diff／numstat沒有語意變動，才按明確路徑恢復HEAD。最終相對origin/M12也無內容diff，未被當新設定提交；沒有覆寫使用者既有未提交修改。Core／Package pins／舊scene byte guards通過。

## Git 整合與發布邊界

在原worktree建立local **codex/m12-delivery**，保留原codex/m11-home-slots checkpoint。重新fetch的origin/M12與main仍是b5c4885；匯入另一clone main ca2040b並整合。唯一內容衝突是HANDOVER：保留M12/R1最新摘要，將b5／ca的完整歷史技術內容與portable links保留為同一HANDOVER的historical appendix，尊重上游刪除重複HANDOVER_FULL的決定。不是整份選ours/theirs。

整合前後Assets／Packages／ProjectSettings／Tests相對2750087沒有merge差異；不因文件合併重跑無關player。發布前須確認origin/M12與ca2040b／local-github/main都為delivery HEAD祖先、沒有unmerged entries、source72 hashes吻合，及tracked／reachable-history排除檢查通過。

**tracked publish set：**相應.cs／Unity資產／全部.meta、Packages、ProjectSettings、Tests source與runner、README／AGENTS／ignore及必要Docs。包含authored架構PNG/SVG和批准的設計參考；不含player build／raw screenshots。Manifest記錄準備交付的index paths／diff，避免.gitignore被誤當移除已tracked檔的保證。

**排除：**Library、Temp、Builds、Obj／Logs／UserSettings、Tests/bin／obj、Docs/TestEvidence、真實saves／Attempts／exports、私人／學術Word-PDF-PPT等檔案或秘密。掃描只證明指定path／suffix檢查，不能假稱全面秘密掃描。

2026-11-29 已正常推送至 GitHub M12，並以 git ls-remote 讀回 a37d8f12ca5efb3c9962175b4ebd864667e2c2e4。遠端 main 仍為 b5c4885。469 個 tracked paths、相對 b5 的 126 項差異、72 個程式雜湊、27 個保護雜湊、Unity 版本、兩條來源歷史與四項設定均已核對。這次讀回的完整 SHA 保存在 [publish verification](Architecture/M12-publish-verification.json)。其後的文件提交記錄這次觀察。

## 接手與人工驗收

協作者fetch／checkout M12，用固定Unity版本本機build；只複製exe不能分發完整遊戲。當前本機build在Builds/M12/Windows，raw evidence保持本機ignored。尚待真實輸入、動畫手感、native display／DPI／退出、第二台Windows驗收及研究評估。Notebook舊miss仍未知；不在本輪繼續擴張。

本次沒有新UI設計，架構圖及正常回歸player截圖分別作結構／畫面交付，均不冒充實機驗收或失敗當幀。
