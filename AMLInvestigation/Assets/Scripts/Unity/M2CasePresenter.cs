using System.Collections.Generic;
using System.Linq;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;

namespace AmlTrainer.Unity
{
    [DefaultExecutionOrder(50)]
    public sealed class M2CasePresenter : MonoBehaviour
    {
        public M1DeskController Desk;
        public ScenarioAsset Scenario;
        public M3DeskTools ExtendedDesk;
        public TrainingRecordBook RecordBook;
        public M8TransactionEvidence TransactionEvidence;
        public M9HomeMenu HomeMenu;
        public ScenarioAsset[] PracticeFiles;
        public UnityEngine.UI.Button NextCaseButton;
        public TMP_Text BriefTitle, RecordReference, DeskFolderLabel;
        public int FileIndex { get; private set; }
        public int FileCount => 1+(PracticeFiles?.Length??0);
        public ScenarioAsset FileAt(int index) => index==0?Scenario:PracticeFiles[index-1];
        public event System.Action<int> ComputerPageShown;
        public GameObject BriefPage, DecisionPage, ReplyPage, FeedbackPage;
        public UnityEngine.UI.Button BriefTab, DecisionTab, FeedbackTab, SubmitButton, RestartButton;
        public UnityEngine.UI.Button BriefFolder, BriefNotebook, FolderNotebook, ReplyFolder;
        public UnityEngine.UI.Button FolderPrevious, FolderNext, FeedbackPrevious, FeedbackNext;
        public UnityEngine.UI.Button[] ReasonToggles, ReasonEditors, EvidenceToggles, ActionButtons;
        public UnityEngine.UI.Button DoneLinkingButton;
        public UnityEngine.UI.Button[] DocumentTabs;
        public UnityEngine.UI.Outline[] FindingOutlines;
        public RectTransform[] FindingRows, ConnectorLines;
        public GameObject LinkIdle;
        public TMP_Text[] LinkSummaries;
        public TMP_Text DocumentMeta, DocumentNumber;
        public TMP_Text SurfaceHint;
        public UnityEngine.UI.Image DialogSurface, HeaderSurface, LinkBanner;
        public TMP_Text BriefBody, DecisionSummary, ValidationLabel, ReplyBody, FeedbackBody, FeedbackHeading, FeedbackCounter;
        public TMP_Text FolderHeading, FolderBody, FolderSource, ActiveFinding, NotebookStatus;
        public TMP_InputField Notes;
        public M2Investigation Case { get; private set; }
        public int DocumentIndex { get; private set; }
        public int ActiveReason { get; private set; } = -1;
        public bool IsLinking => ActiveReason >= 0;
        private int feedbackIndex;
        private int computerPage;
        private List<string> feedback=new List<string>();

        private void Awake()
        {
            if(RecordBook!=null)RecordBook.Initialize();
            Case=new M2Investigation(Scenario.CreateRuntimeCopy(),RecordBook!=null?RecordBook.NextCode:ExtendedDesk!=null?"M3-DEMO":"M2-DEMO");
            Desk.ObjectOpened+=OnObjectOpened;
        }
        private void Start()
        {
            BriefTab.onClick.AddListener(()=>ShowComputerPage(0));
            DecisionTab.onClick.AddListener(()=>ShowComputerPage(1));
            FeedbackTab.onClick.AddListener(()=>ShowComputerPage(3));
            SubmitButton.onClick.AddListener(Submit);
            RestartButton.onClick.AddListener(Restart);
            if(NextCaseButton!=null)NextCaseButton.onClick.AddListener(NextFile);
            BriefFolder.onClick.AddListener(()=>OpenObject(DeskObjectKind.Folder));
            BriefNotebook.onClick.AddListener(()=>OpenObject(DeskObjectKind.Notebook));
            FolderNotebook.onClick.AddListener(()=>OpenObject(DeskObjectKind.Notebook));
            ReplyFolder.onClick.AddListener(()=>OpenDocumentAt(Case.Session.AvailableEvidence.Count-1));
            FolderPrevious.onClick.AddListener(()=>{if(TransactionEvidence!=null && TransactionEvidence.ExtractOpen)TransactionEvidence.StepExtract(-1);else ShowDocument(DocumentIndex-1);});
            FolderNext.onClick.AddListener(()=>{if(TransactionEvidence!=null && TransactionEvidence.ExtractOpen)TransactionEvidence.StepExtract(1);else ShowDocument(DocumentIndex+1);});
            FeedbackPrevious.onClick.AddListener(()=>ShowFeedback(feedbackIndex-1));
            FeedbackNext.onClick.AddListener(()=>ShowFeedback(feedbackIndex+1));
            DoneLinkingButton.onClick.AddListener(FinishLinking);
            for(int i=0;i<DocumentTabs.Length;i++)
            {
                int n=i;
                DocumentTabs[i].onClick.AddListener(()=>{
                    var document=Case.Scenario.Evidence[n];
                    int index=Case.Scenario.Evidence.Where(e=>Case.Session.AvailableEvidence.Contains(e.Id)).ToList().IndexOf(document);
                    if(index>=0)ShowDocument(index);
                });
            }
            for(int i=0;i<ReasonToggles.Length;i++)
            {
                int n=i;
                ReasonToggles[i].onClick.AddListener(()=>ToggleFinding(n));
                ReasonEditors[i].onClick.AddListener(()=>EditFinding(n));
            }
            for(int i=0;i<EvidenceToggles.Length;i++){int n=i;EvidenceToggles[i].onClick.AddListener(()=>ToggleEvidence(n));}
            for(int i=0;i<ActionButtons.Length;i++){int n=i;ActionButtons[i].onClick.AddListener(()=>ChooseAction((Disposition)n));}
            Notes.onValueChanged.AddListener(value=>{if(!Case.Session.Completed){Case.Notes=value;HomeMenu?.MarkDirty();}});
            Refresh();
            OpenObject(DeskObjectKind.Computer);
            Debug.Log("[M2] READY");
        }
        private void OnDestroy(){if(Desk!=null)Desk.ObjectOpened-=OnObjectOpened;}
        private void OnObjectOpened(DeskObjectKind kind)
        {
            ApplySurface(kind);
            if(kind==DeskObjectKind.Computer)ShowComputerPage(computerPage);
            else if(kind==DeskObjectKind.Folder){if(TransactionEvidence!=null && TransactionEvidence.ExtractOpen)TransactionEvidence.RenderExtract();else ShowDocument(DocumentIndex);}
            else {ActiveReason=-1;RefreshNotebook();}
            RefreshStatus();
        }
        public void OpenObject(DeskObjectKind kind)
        {
            if(Desk.Focus!=null&&Desk.Focus.Ready){Desk.Focus.Open(kind,true);return;}
            Desk.Close();
            Desk.Open(Desk.Targets.Single(t=>t.Kind==kind));
        }
        public void OpenDocumentAt(int availableIndex)
        {
            if(TransactionEvidence!=null)TransactionEvidence.ExtractOpen=false;
            DocumentIndex=availableIndex;
            OpenObject(DeskObjectKind.Folder);
        }
        public void UpdateDeskStatus() { RefreshStatus(); RefreshProgression(); }
        public void ShowComputerPage(int page)
        {
            if(page==3 && !Case.Session.Completed)page=0;
            if(page==1 && Case.Session.Completed)page=3;
            computerPage=page;
            BriefPage.SetActive(page==0);DecisionPage.SetActive(page==1);ReplyPage.SetActive(page==2);FeedbackPage.SetActive(page==3);
            if(ExtendedDesk!=null)ExtendedDesk.ShowPage(page);
            if(RecordBook!=null)RecordBook.ShowPage(page);
            Desk.PanelTitle.text="CASE "+(FileIndex+1).ToString("00")+" / "+Case.Scenario.Accounts[0].Id;
            Refresh();
            if(page==3)ShowFeedback(feedbackIndex);
            ComputerPageShown?.Invoke(page);
        }
        public void ShowDocument(int index)
        {
            if(TransactionEvidence!=null)TransactionEvidence.ExtractOpen=false;
            var available=Case.Scenario.Evidence.Where(e=>Case.Session.AvailableEvidence.Contains(e.Id)).ToList();
            DocumentIndex=Mathf.Clamp(index,0,available.Count-1);
            var evidence=available[DocumentIndex];
            Case.Controller.View(evidence.Id);
            FolderHeading.text=evidence.Title;
            DocumentMeta.text="CASE "+Case.Scenario.Accounts[0].Id+"    /    "+Code(evidence.Id)+"    /    NORTHLINE TRAINING BRANCH";
            DocumentNumber.text="DOCUMENT "+(DocumentIndex+1).ToString("00")+" / "+available.Count.ToString("00");
            FolderBody.text=evidence.Body;
            FolderSource.text="Synthetic training record. Invented customer and transactions; not an original case exhibit.";
            FolderPrevious.interactable=DocumentIndex>0;FolderNext.interactable=DocumentIndex<available.Count-1;
            if(TransactionEvidence!=null){Label(FolderPrevious,"PREVIOUS DOC");Label(FolderNext,"NEXT DOC");}
            for(int i=0;i<DocumentTabs.Length;i++)
            {
                bool exists=i<Case.Scenario.Evidence.Count;
                DocumentTabs[i].gameObject.SetActive(exists);
                if(!exists)continue;
                bool unlocked=Case.Session.AvailableEvidence.Contains(Case.Scenario.Evidence[i].Id);
                DocumentTabs[i].interactable=unlocked;
                Label(DocumentTabs[i],"E"+(i+1)+(unlocked?"":" / LOCKED"));
                Style(DocumentTabs[i],Case.Scenario.Evidence[i].Id==evidence.Id?new Color(.96f,.91f,.77f):new Color(.64f,.48f,.29f),new Color(.19f,.14f,.10f));
            }
            RefreshStatus();
            if(TransactionEvidence!=null)TransactionEvidence.RefreshFolderTab();
        }
        public void ToggleFinding(int index)
        {
            Case.ToggleReason(Case.Scenario.Reasons[index].Id);ValidationLabel.text="";RefreshNotebook();RefreshStatus();
        }
        public void EditFinding(int index)
        {
            ActiveReason=ActiveReason==index?-1:index;
            RefreshNotebook();
        }
        public void FinishLinking(){ActiveReason=-1;RefreshNotebook();}
        public void ToggleEvidence(int index)
        {
            if(!IsLinking)return;
            Case.ToggleLink(Case.Scenario.Reasons[ActiveReason].Id,Case.Scenario.Evidence[index].Id);
            ValidationLabel.text="";RefreshNotebook();RefreshStatus();
        }
        public void ChooseAction(Disposition action)
        {
            if(ExtendedDesk!=null && action==Disposition.RequestInformation)
            {
                Case.ClearAction();
                ValidationLabel.text="";
                ShowComputerPage(M3DeskTools.RequestsPageId);
                return;
            }
            Case.ChooseAction(action);
            ValidationLabel.text="";
            RefreshDecision();
        }
        public void Submit()
        {
            bool success=Case.TrySubmit(out var message);ValidationLabel.text=message;
            if(!success)return;
            if(Case.Session.Completed)
            {
                feedbackIndex=0;
                feedback=Case.Session.Result.Feedback.Select(Humanize).ToList();
                if(RecordBook!=null)
                {
                    RecordBook.Complete(Case.Session);
                }
                else feedback[feedback.Count-1]="Your optional note is retained in this attempt for review. Restarting or quitting clears this demo attempt.";
                ShowComputerPage(3);
                HomeMenu?.SaveNow();
                Debug.Log("[M2] COMPLETE "+Case.Session.Submission.Action);
            }
            else{ReplyBody.text=message;ShowComputerPage(2);Debug.Log("[M2] REQUEST_REPLIED");}
            RefreshStatus();
        }
        public void Restart()
        {
            if(HomeMenu!=null){HomeMenu.RequestNewGame();return;}
            if(RecordBook!=null)StartFile(IsFileUnlocked(FileIndex,RecordBook.NextCode)?FileIndex:0,RecordBook.NextCode);
            else {Case.Restart();ResetDesk();}
            Debug.Log("[M2] RESTART");
        }
        public bool IsFileUnlocked(int index,string participant)
        {
            if(HomeMenu!=null)return HomeMenu.IsLevelUnlocked(index,participant);
            if(index==0)return true;
            return index>0 && index<FileCount && RecordBook!=null &&
                RecordBook.HasSavedCompletion(participant,FileAt(index-1).Definition.Id);
        }
        public void StartFile(int index,string participant)
        {
            if(HomeMenu!=null){HomeMenu.OpenLevel(index);return;}
            if(!IsFileUnlocked(index,participant))return;
            FileIndex=index;
            Case=new M2Investigation(FileAt(index).CreateRuntimeCopy(),participant);
            ResetDesk();
        }
        public void StartFreshFile(int index,string participant,string gameId)
        {
            FileIndex=index;Case=new M2Investigation(FileAt(index).CreateRuntimeCopy(),participant);
            Case.Session.GameId=gameId;ResetDesk();
        }
        public InvestigationProgress CaptureProgress()
        {
            var progress=Case.CaptureProgress();var v=progress.View;
            v.ComputerPage=computerPage;v.DocumentIndex=DocumentIndex;v.ActiveReason=ActiveReason;v.FeedbackIndex=feedbackIndex;
            v.Surface=!Desk.IsPanelOpen?-1:Desk.FolderPanel.activeSelf?1:Desk.NotebookPanel.activeSelf?2:0;
            ExtendedDesk?.CaptureView(v);TransactionEvidence?.CaptureView(v);return progress;
        }
        internal M2Investigation PrepareFileRestore(int index,InvestigationProgress progress,InvestigationSession finalRecord)
            =>M2Investigation.Resume(FileAt(index).CreateRuntimeCopy(),progress,finalRecord);
        public void RestoreFile(int index,InvestigationProgress progress,InvestigationSession finalRecord)
            =>ApplyFileRestore(index,progress,PrepareFileRestore(index,progress,finalRecord));
        internal void ApplyFileRestore(int index,InvestigationProgress progress,M2Investigation restored)
        {
            Desk.Focus?.BeginRestore();
            try
            {
            FileIndex=index;Case=restored;ResetDesk();
            var v=progress.View??new DeskViewState();
            Notes.SetTextWithoutNotify(Case.Notes);
            feedback=Case.Session.Completed?Case.Session.Result.Feedback.Select(Humanize).ToList():new List<string>();
            DocumentIndex=Mathf.Clamp(v.DocumentIndex,0,Case.Session.AvailableEvidence.Count-1);
            feedbackIndex=v.FeedbackIndex;ExtendedDesk?.RestoreView(v);TransactionEvidence?.RestoreView(v);
            ReplyBody.text=string.Join("\n\n",Case.Scenario.Requests.Where(r=>Case.Session.Requested.Contains(r.Id)).Select(r=>r.Reply));
            ShowComputerPage(Case.Session.Completed?3:Mathf.Clamp(v.ComputerPage,0,6));
            if(v.Surface==1)OpenObject(DeskObjectKind.Folder);
            else if(v.Surface==2){OpenObject(DeskObjectKind.Notebook);ActiveReason=Mathf.Clamp(v.ActiveReason,-1,Case.Scenario.Reasons.Count-1);RefreshNotebook();}
            else if(v.Surface<0)Desk.Close();
            RefreshEvidenceViews();
            }
            finally{Desk.Focus?.EndRestore();}
        }
        private void NextFile()
        {
            if(Case.Session.Completed)StartFile((FileIndex+1)%FileCount,Case.Session.ParticipantCode);
        }
        private void ResetDesk()
        {
            if(TransactionEvidence!=null)TransactionEvidence.ResetAttempt();
            DocumentIndex=feedbackIndex=computerPage=0;ActiveReason=-1;feedback.Clear();
            if(ExtendedDesk!=null)ExtendedDesk.ResetAttempt();
            Notes.SetTextWithoutNotify("");ValidationLabel.text="";ReplyBody.text="";
            Refresh();OpenObject(DeskObjectKind.Computer);
        }
        public void ShowFeedback(int index)
        {
            if(!Case.Session.Completed || feedback.Count==0)return;
            feedbackIndex=Mathf.Clamp(index,0,feedback.Count-1);
            FeedbackHeading.text=Case.Session.Result.ActionScore==30?"Internal review is supported":"Reconsider closing this alert";
            if(RecordBook!=null)
            {
                FeedbackHeading.text=Case.Session.Result.Total+" / 100     "+FeedbackHeading.text;
                RecordBook.ShowScore(Case.Session);
            }
            FeedbackBody.text=feedback[feedbackIndex];
            FeedbackCounter.text="FEEDBACK "+(feedbackIndex+1)+" / "+feedback.Count+"   |   YOUR DECISION: "+ActionLabel(Case.Session.Submission.Action).ToUpperInvariant();
            FeedbackPrevious.interactable=feedbackIndex>0;FeedbackNext.interactable=feedbackIndex<feedback.Count-1;
        }
        private void Refresh()
        {
            var account=Case.Scenario.Accounts[0];
            if(BriefTitle!=null)BriefTitle.text=Case.Scenario.Title;
            if(RecordReference!=null)RecordReference.text=account.Id+"  /  INVESTIGATION RECORD";
            if(DeskFolderLabel!=null)DeskFolderLabel.text="CASE FILE\n\n"+account.Id;
            RefreshProgression();
            BriefBody.text=Case.Scenario.Brief+"\n\nCUSTOMER: "+account.Name+"\nDECLARED INCOME: "+account.MonthlyIncome+" per month\nACCOUNT PURPOSE: "+account.Purpose+"\n\nUse the folder for documents and the notebook to link findings to evidence. Escalate means internal review; it does not declare guilt.";
            DecisionTab.interactable=!Case.Session.Completed;FeedbackTab.interactable=Case.Session.Completed;
            RefreshDecision();RefreshNotebook();RefreshStatus();
        }
        private void RefreshDecision()
        {
            HomeMenu?.MarkDirty();
            var snapshot=Case.Snapshot();
            var lines=Case.Scenario.Reasons.Where(r=>Case.Reasons.Contains(r.Id)).Select(r=>
                r.Label+"\nDocuments: "+(snapshot.Pairs.Any(p=>p.ReasonId==r.Id)?string.Join(", ",snapshot.Pairs.Where(p=>p.ReasonId==r.Id).Select(p=>Code(p.EvidenceId))):"none")+RowSummary(r.Id));
            DecisionSummary.text=Case.Reasons.Count==0?"No findings selected yet.\n\nOpen the notebook, select findings and link supporting documents.":string.Join("\n\n",lines);
            for(int i=0;i<ActionButtons.Length;i++)
            {
                var action=(Disposition)i;
                Label(ActionButtons[i],(TransactionEvidence!=null?(Case.Action==action?"SELECTED: ":"CHOOSE: "):(Case.Action==action?"[X] ":"[ ] "))+ActionLabel(action));
                bool canRequest=Case.Scenario.Requests.Any(r=>!Case.Session.Requested.Contains(r.Id));
                ActionButtons[i].interactable=!Case.Session.Completed && (action!=Disposition.RequestInformation || canRequest);
            }
            SubmitButton.interactable=!Case.Session.Completed;
            Label(SubmitButton,Case.Action==Disposition.RequestInformation?"SEND REQUEST":"SUBMIT DECISION");
        }
        private void RefreshNotebook()
        {
            var ink=new Color(.16f,.20f,.24f);
            var gold=new Color(.94f,.72f,.30f);
            for(int i=0;i<ReasonToggles.Length;i++)
            {
                bool exists=i<Case.Scenario.Reasons.Count;
                FindingRows[i].gameObject.SetActive(exists);
                if(!exists)continue;
                var reason=Case.Scenario.Reasons[i];
                bool active=i==ActiveReason;
                Label(ReasonToggles[i],(TransactionEvidence!=null?(Case.Reasons.Contains(reason.Id)?"SELECTED ":"SELECT "):(Case.Reasons.Contains(reason.Id)?"[X] ":"[ ] "))+(i+1).ToString("00")+"  "+reason.Label);
                Label(ReasonEditors[i],active?"DONE":Case.Session.Completed?"VIEW":"LINK");
                ReasonToggles[i].interactable=!Case.Session.Completed;
                Style(ReasonToggles[i],active?new Color(1f,.95f,.79f):new Color(.96f,.95f,.90f),ink);
                Style(ReasonEditors[i],active?gold:new Color(.85f,.88f,.85f),ink);
                FindingOutlines[i].enabled=active;
                var codes=Case.Scenario.Evidence.Where(e=>Case.HasLink(reason.Id,e.Id)).Select(e=>Code(e.Id)).ToList();
                LinkSummaries[i].text=(codes.Count==0?"Documents: none linked":"Documents: "+string.Join(" + ",codes))+RowSummary(reason.Id);
            }
            ActiveFinding.text=IsLinking?(Case.Session.Completed?"LINKS FOR FINDING ":"LINKING FINDING ")+(ActiveReason+1).ToString("00")+"\n"+Case.Scenario.Reasons[ActiveReason].Label:"CHOOSE A FINDING";
            LinkBanner.gameObject.SetActive(IsLinking);
            LinkIdle.SetActive(!IsLinking);
            DoneLinkingButton.gameObject.SetActive(IsLinking);
            for(int i=0;i<EvidenceToggles.Length;i++)
            {
                if(i>=Case.Scenario.Evidence.Count){EvidenceToggles[i].gameObject.SetActive(false);continue;}
                var evidence=Case.Scenario.Evidence[i];bool available=Case.Session.AvailableEvidence.Contains(evidence.Id);
                bool linked=IsLinking && Case.HasLink(Case.Scenario.Reasons[ActiveReason].Id,evidence.Id);
                Label(EvidenceToggles[i],(TransactionEvidence!=null?(linked?"LINKED ":"LINK "):(linked?"[X] ":"[ ] "))+Code(evidence.Id)+" / "+evidence.Title+(available?"":" (request first)"));
                EvidenceToggles[i].gameObject.SetActive(IsLinking);
                EvidenceToggles[i].interactable=IsLinking && available && !Case.Session.Completed;
                Style(EvidenceToggles[i],linked?new Color(1f,.93f,.70f):new Color(.96f,.95f,.90f),ink);
            }
            foreach(var line in ConnectorLines)line.gameObject.SetActive(IsLinking);
            if(IsLinking)
            {
                float y=(FindingRows[ActiveReason].anchorMin.y+FindingRows[ActiveReason].anchorMax.y)*.5f;
                Segment(ConnectorLines[0],.475f,y-.002f,.508f,y+.002f);
                Segment(ConnectorLines[1],.506f,Mathf.Min(y,.715f),.509f,Mathf.Max(y,.715f)+.002f);
                Segment(ConnectorLines[2],.506f,.713f,.545f,.717f);
            }
            Notes.interactable=!Case.Session.Completed;
            NotebookStatus.text=Case.Session.Completed?"Submitted record / read-only":IsLinking?"Links update immediately. Press DONE to finish.":"Choose findings, then press LINK to attach evidence.";
            if(TransactionEvidence!=null)TransactionEvidence.RefreshNotebook();
        }
        public void RefreshEvidenceViews(){RefreshNotebook();RefreshDecision();RefreshStatus();}
        private string RowSummary(string reason)
        {
            if(TransactionEvidence!=null)
            {
                var ids=Case.PinnedTransactions.Where(id=>Case.HasTransactionLink(reason,id)).OrderBy(id=>id).ToArray();
                return ids.Length==0?"":"  |  TX: "+string.Join(", ",ids.Take(2))+(ids.Length>2?" +"+(ids.Length-2):"");
            }
            return reason=="rapid" && M6Cases.UsesCitations(Case.Scenario)?"  |  "+Case.RowCitationSummary:"";
        }
        private void ApplySurface(DeskObjectKind kind)
        {
            DialogSurface.color=kind==DeskObjectKind.Folder?new Color(.68f,.51f,.31f):kind==DeskObjectKind.Notebook?new Color(.17f,.28f,.29f):new Color(.97f,.96f,.92f);
            HeaderSurface.color=kind==DeskObjectKind.Folder?new Color(.31f,.23f,.16f):new Color(.08f,.16f,.22f);
            SurfaceHint.color=kind==DeskObjectKind.Computer?new Color(.34f,.43f,.47f):new Color(.92f,.90f,.82f);
        }
        private static void Segment(RectTransform rect,float x0,float y0,float x1,float y1)
        {rect.anchorMin=new Vector2(x0,y0);rect.anchorMax=new Vector2(x1,y1);rect.offsetMin=rect.offsetMax=Vector2.zero;}
        private static void Style(UnityEngine.UI.Button button,Color background,Color foreground)
        {button.targetGraphic.color=background;button.GetComponentInChildren<TMP_Text>(true).color=foreground;}
        private void RefreshStatus()
        {
            HomeMenu?.MarkDirty();
            Desk.ProgressLabel.text="CASE "+(FileIndex+1).ToString("00")+" / "+(Case.Session.Completed?"FEEDBACK READY":"INVESTIGATING")+"\nDocuments viewed: "+Case.Session.ViewedEvidence.Count+" / "+Case.Session.AvailableEvidence.Count+"   |   Findings: "+Case.Reasons.Count;
        }
        private void RefreshProgression()
        {
            if(NextCaseButton==null)return;
            int next=(FileIndex+1)%FileCount;
            bool unlocked=IsFileUnlocked(next,Case.Session.ParticipantCode);
            NextCaseButton.interactable=Case.Session.Completed && unlocked;
            Label(NextCaseButton,!unlocked?"RETRY SAVE IN RECORDS":next>0?
                "NEXT FILE  /  "+FileAt(next).Definition.Accounts[0].Id:"RETURN TO "+FileAt(0).Definition.Accounts[0].Id);
        }
        public string Code(string id)=>"E"+(Case.Scenario.Evidence.FindIndex(e=>e.Id==id)+1);
        private string Humanize(string value)
        {
            foreach(var e in Case.Scenario.Evidence)value=value.Replace(e.Id,Code(e.Id));
            foreach(var r in Case.Scenario.Reasons)value=value.Replace("Reason "+r.Id+" ","Finding '"+r.Label+"' ");
            value=value.Replace(" (-5 evidence points)","").Replace(" (-10 reason points)","").Replace(" (-5 pairing points each)","");
            return value;
        }
        private static void Label(UnityEngine.UI.Button button,string text)=>button.GetComponentInChildren<TMP_Text>(true).text=text;
        public static string ActionLabel(Disposition action)=>action==Disposition.Close?"Close Alert":action==Disposition.RequestInformation?"Request Information":"Escalate";
    }
}
