using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AmlTrainer.Unity
{
    public sealed class TerminalUI : MonoBehaviour
    {
        public ScenarioAsset[] Scenarios;
        public TMP_FontAsset Font;

        readonly Color navy=new Color32(7,19,32,255), panel=new Color32(14,31,48,255), panel2=new Color32(22,43,62,255);
        readonly Color cyan=new Color32(44,211,202,255), amber=new Color32(251,191,36,255), ink=new Color32(226,235,242,255), muted=new Color32(148,163,184,255), danger=new Color32(239,104,104,255);
        Canvas canvas; RectTransform root, content; TMP_InputField participantInput, notesInput, minAmountInput;
        TextMeshProUGUI statusText; LocalStorage storage; string participant="P001", tab="Brief", accountFilter="All", channelFilter="All", minAmount="0", routeFilter="", notes="", selectedNode="";
        ScenarioDefinition scenario; SessionController controller; readonly HashSet<string> cited=new(), reasons=new(), pairs=new(); Disposition? action; bool acknowledgementPending;
        public IReadOnlyList<InvestigationSession> LoadedRecords=>storage==null?(IReadOnlyList<InvestigationSession>)Array.Empty<InvestigationSession>():storage.Records;

        void Start()
        {
            if(Font==null)Font=Resources.Load<TMP_FontAsset>("TrainingFont");
            CreateCanvas();storage=new LocalStorage(Path.Combine(Application.persistentDataPath,"Attempts"),new UnityRecordCodec());storage.Load();ShowMenu(storage.LastError==""?"":"ERROR • "+storage.LastError.Trim());
        }

        void CreateCanvas()
        {
            var go=new GameObject("TrainingCanvas",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler),typeof(UnityEngine.UI.GraphicRaycaster));canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=go.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;root=go.GetComponent<RectTransform>();Stretch(root);
            if(FindAnyObjectByType<EventSystem>()==null){var es=new GameObject("EventSystem",typeof(EventSystem));es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();}
        }

        void ShowMenu(string notice="")
        {
            ClearRoot();scenario=null;controller=null;cited.Clear();reasons.Clear();pairs.Clear();action=null;Background(root,navy);
            var rail=Box(root,"Navigation",new Vector2(0,0),new Vector2(.22f,1),panel);Title(rail,"AML / CASEWORK",30,cyan,new Vector2(.08f,.90f),new Vector2(.92f,.97f));
            Label(rail,"OFFLINE TRAINING TERMINAL\nBuild 1.0 • Synthetic data",18,muted,new Vector2(.08f,.80f),new Vector2(.92f,.89f));
            NavButton(rail,"Menu","CASE LIBRARY",.70f,()=>ShowMenu());NavButton(rail,"History","ATTEMPT HISTORY",.62f,ShowHistory);NavButton(rail,"Export","EXPORT RECORDS",.54f,ExportRecords);
            Label(rail,"Escalation means internal review.\nIt is not an STR filing or a finding of guilt.",16,muted,new Vector2(.08f,.08f),new Vector2(.92f,.20f));
            content=Box(root,"Workspace",new Vector2(.22f,0),Vector2.one,navy);Title(content,"CASE LIBRARY",42,ink,new Vector2(.06f,.88f),new Vector2(.94f,.96f));
            Label(content,"Choose a fictional training case. Complete Level 1 and read its feedback to unlock Level 2; score is not a gate.",19,muted,new Vector2(.06f,.81f),new Vector2(.94f,.88f));
            Label(content,"Anonymous participant code",16,muted,new Vector2(.06f,.735f),new Vector2(.28f,.78f));participantInput=Input(content,"ParticipantCode",participant,new Vector2(.29f,.72f),new Vector2(.55f,.78f),false);participantInput.characterLimit=32;
            participantInput.onEndEdit.AddListener(value=>{participant=value.Trim();ShowMenu();});
            if(!string.IsNullOrWhiteSpace(notice))Label(content,notice,17,notice.StartsWith("ERROR")?danger:cyan,new Vector2(.58f,.72f),new Vector2(.94f,.79f));
            var defs=Definitions();int row=0;foreach(var def in defs.Where(x=>!x.IsPractice)){bool locked=def.Id=="L2"&&!storage.IsLevel2Unlocked(participant);CaseCard(content,def,new Vector2(.06f,.49f-row*.22f),new Vector2(.94f,.68f-row*.22f),locked);row++;}
            Label(content,"PRACTICE VARIATIONS",18,amber,new Vector2(.06f,.20f),new Vector2(.94f,.24f));var practices=defs.Where(x=>x.IsPractice).ToList();for(int i=0;i<practices.Count;i++)CaseCard(content,practices[i],new Vector2(.06f+i*.45f,.04f),new Vector2(.49f+i*.45f,.18f),false);
        }

        List<ScenarioDefinition> Definitions()=>Scenarios!=null&&Scenarios.Length>0?Scenarios.Where(x=>x!=null).Select(x=>x.CreateRuntimeCopy()).ToList():ScenarioCatalog.CreateAll();

        void CaseCard(RectTransform parent,ScenarioDefinition def,Vector2 min,Vector2 max,bool locked)
        {
            var card=Box(parent,"Card-"+def.Id,min,max,panel);Label(card,def.IsPractice?"PRACTICE":def.Id=="L1"?"LEVEL 1":"LEVEL 2",15,def.IsPractice?amber:cyan,new Vector2(.04f,.70f),new Vector2(.25f,.92f));
            Title(card,def.Title,23,ink,new Vector2(.04f,.35f),new Vector2(.72f,.74f));Label(card,def.IsNetwork?"5 accounts • 30 transactions • network":"Structured evidence • deterministic feedback",14,muted,new Vector2(.04f,.10f),new Vector2(.72f,.36f));
            var b=Button(parent:card,name:"Case-"+def.Id,value:locked?"LOCKED":"BEGIN",color:locked?muted:cyan,min:new Vector2(.76f,.25f),max:new Vector2(.96f,.72f),click:()=>StartCase(def.Id));b.interactable=!locked;
        }

        void StartCase(string id)
        {
            participant=participantInput==null?participant:participantInput.text.Trim();try{scenario=Definitions().Single(x=>x.Id==id);controller=new SessionController(scenario,participant);}catch(Exception e){ShowMenu("ERROR • "+e.Message);return;}
            cited.Clear();reasons.Clear();pairs.Clear();action=null;acknowledgementPending=false;notesInput=null;notes="";selectedNode="";tab="Brief";accountFilter="All";channelFilter="All";routeFilter="";minAmount="0";ShowInvestigation();
        }

        void ShowInvestigation()
        {
            ClearRoot();Background(root,navy);var header=Box(root,"Header",new Vector2(0,.91f),Vector2.one,panel);Button(header,"BackToLibrary","← LIBRARY",muted,new Vector2(.02f,.20f),new Vector2(.12f,.80f),()=>ShowMenu());
            Label(header,scenario.Title,25,ink,new Vector2(.15f,.18f),new Vector2(.62f,.82f));statusText=Label(header,StatusLine(),15,muted,new Vector2(.63f,.18f),new Vector2(.98f,.82f),TextAlignmentOptions.Right);
            var nav=Box(root,"CaseNavigation",new Vector2(0,0),new Vector2(.18f,.91f),panel);string[] tabs=scenario.IsNetwork?new[]{"Brief","Profile","Transactions","Evidence","Network","Notebook"}:new[]{"Brief","Profile","Transactions","Evidence","Notebook"};
            for(int i=0;i<tabs.Length;i++){string target=tabs[i];NavButton(nav,"Tab-"+target,target.ToUpperInvariant(),.80f-i*.095f,()=>{tab=target;ShowInvestigation();},tab==target);}
            Button(nav,"RequestInformation","REQUEST INFO",amber,new Vector2(.08f,.14f),new Vector2(.92f,.22f),ShowRequests);Label(nav,"VIEWED "+controller.Session.ViewedEvidence.Count+" / "+controller.Session.AvailableEvidence.Count+"\nCITED "+cited.Count+" • PAIRED "+pairs.Count,15,muted,new Vector2(.08f,.04f),new Vector2(.92f,.12f));
            content=Box(root,"CaseWorkspace",new Vector2(.18f,0),new Vector2(1,.91f),navy);switch(tab){case "Profile":ShowProfiles();break;case "Transactions":ShowTransactions();break;case "Evidence":ShowEvidence();break;case "Network":ShowNetwork();break;case "Notebook":ShowNotebook();break;default:ShowBrief();break;}
        }

        void ShowBrief()
        {
            Title(content,"CASE BRIEF",34,ink,new Vector2(.05f,.87f),new Vector2(.95f,.96f));var scroll=Scroll(content,"BriefScroll",new Vector2(.05f,.09f),new Vector2(.95f,.84f));AddParagraph(scroll,scenario.Brief,20,ink);AddParagraph(scroll,"SOURCE BOUNDARY",16,cyan);AddParagraph(scroll,scenario.Provenance,17,muted);AddParagraph(scroll,"YOUR TASK",16,cyan);AddParagraph(scroll,"Review freely. Cite only relevant material, identify supported reasons, link each reason to evidence, then choose Close Alert, Request Information, or Escalate for internal review. Opening an item records viewing; it does not prove understanding.",18,ink);
        }

        void ShowProfiles()
        {
            Title(content,"CUSTOMER / ACCOUNT PROFILES",34,ink,new Vector2(.05f,.87f),new Vector2(.95f,.96f));var scroll=Scroll(content,"ProfileScroll",new Vector2(.05f,.07f),new Vector2(.95f,.84f));foreach(var a in scenario.Accounts){var card=AddCard(scroll,"Profile-"+a.Id,180);AddCardTitle(card,a.Id+"  "+a.Name,22);AddCardBody(card,"Occupation: "+a.Occupation+"\nDeclared monthly income / sales: "+a.MonthlyIncome+"\nStated purpose: "+a.Purpose,17);}
        }

        void ShowTransactions()
        {
            Title(content,"TRANSACTION REVIEW",34,ink,new Vector2(.05f,.90f),new Vector2(.95f,.97f));var filters=Box(content,"TransactionFilters",new Vector2(.05f,.81f),new Vector2(.95f,.89f),panel);
            var accounts=new List<string>{"All"};accounts.AddRange(scenario.Accounts.Select(a=>a.Id));CycleFilter(filters,"AccountFilter",accounts,accountFilter,new Vector2(.01f,.12f),new Vector2(.27f,.88f),v=>{routeFilter="";accountFilter=v;ShowInvestigation();});
            var channels=new List<string>{"All"};channels.AddRange(scenario.Transactions.Select(t=>t.Channel).Distinct());CycleFilter(filters,"ChannelFilter",channels,channelFilter,new Vector2(.29f,.12f),new Vector2(.55f,.88f),v=>{routeFilter="";channelFilter=v;ShowInvestigation();});
            minAmountInput=Input(filters,"MinAmount",minAmount,new Vector2(.57f,.12f),new Vector2(.76f,.88f),false);minAmountInput.contentType=TMP_InputField.ContentType.DecimalNumber;
            Button(filters,"ApplyFilter","APPLY",cyan,new Vector2(.78f,.12f),new Vector2(.90f,.88f),()=>{routeFilter="";minAmount=minAmountInput.text;ShowInvestigation();});Button(filters,"ClearFilter","CLEAR",muted,new Vector2(.91f,.12f),new Vector2(.99f,.88f),()=>{accountFilter="All";channelFilter="All";routeFilter="";minAmount="0";ShowInvestigation();});
            var scroll=Scroll(content,"TransactionScroll",new Vector2(.05f,.05f),new Vector2(.95f,.79f));double minimum=0;double.TryParse(minAmount,NumberStyles.Any,CultureInfo.InvariantCulture,out minimum);
            var rows=scenario.Transactions.Where(t=>(routeFilter==""||t.From+">"+t.To==routeFilter)&&(accountFilter=="All"||t.From==accountFilter||t.To==accountFilter)&&(channelFilter=="All"||t.Channel==channelFilter)&&t.Amount>=minimum).ToList();AddParagraph(scroll,$"{rows.Count} of {scenario.Transactions.Count} rows • Amounts are synthetic HKD scenario values"+(routeFilter==""?"":" • exact route "+routeFilter),15,muted);
            foreach(var t in rows){var card=AddCard(scroll,"Transaction-"+t.Id,92);AddCardTitle(card,$"{t.Id}  {t.From}  →  {t.To}",17);AddCardBody(card,$"{t.Time}   HKD {t.Amount:N0}   {t.Channel}   {t.Narrative}",15);}
        }

        void ShowEvidence()
        {
            Title(content,"EVIDENCE ROOM",34,ink,new Vector2(.05f,.87f),new Vector2(.95f,.96f));Label(content,"Open to read. Cite separately if it supports your final rationale.",17,muted,new Vector2(.05f,.82f),new Vector2(.95f,.87f));var scroll=Scroll(content,"EvidenceScroll",new Vector2(.05f,.05f),new Vector2(.95f,.80f));
            foreach(var e in scenario.Evidence.Where(e=>controller.Session.AvailableEvidence.Contains(e.Id)))
            {
                bool viewed=controller.Session.ViewedEvidence.Contains(e.Id),selected=cited.Contains(e.Id);var card=AddCard(scroll,"Evidence-"+e.Id,viewed?220:120);AddCardTitle(card,e.Id+"  "+e.Title+(viewed?"  • VIEWED":"  • UNREAD"),18);if(viewed)AddCardBody(card,e.Body+"\nSource: "+e.Source,15);
                AddCardButton(card,"Open-"+e.Id,viewed?"OPENED":"OPEN",muted,()=>{controller.View(e.Id);ShowInvestigation();},.70f,.84f);AddCardButton(card,"Cite-"+e.Id,selected?"CITED":"CITE",selected?amber:cyan,()=>{if(cited.Contains(e.Id)){cited.Remove(e.Id);pairs.RemoveWhere(p=>p.EndsWith("|"+e.Id));}else cited.Add(e.Id);ShowInvestigation();},.85f,.99f);
            }
        }

        void ShowNotebook()
        {
            Title(content,"INVESTIGATION NOTEBOOK",34,ink,new Vector2(.04f,.91f),new Vector2(.96f,.98f));var left=Scroll(content,"ReasonScroll",new Vector2(.04f,.28f),new Vector2(.53f,.88f));AddParagraph(left,"1  FINDINGS",16,cyan);
            foreach(var r in scenario.Reasons){bool selected=reasons.Contains(r.Id);var card=AddCard(left,"ReasonCard-"+r.Id,110);AddCardTitle(card,r.Label,16);AddCardButton(card,"Reason-"+r.Id,selected?"SELECTED":"SELECT",selected?amber:muted,()=>{if(reasons.Contains(r.Id)){reasons.Remove(r.Id);pairs.RemoveWhere(p=>p.StartsWith(r.Id+"|"));}else reasons.Add(r.Id);ShowInvestigation();},.70f,.99f);}
            var right=Scroll(content,"PairScroll",new Vector2(.56f,.28f),new Vector2(.96f,.88f));AddParagraph(right,"2  LINK CITED EVIDENCE",16,cyan);if(reasons.Count==0||cited.Count==0)AddParagraph(right,"Select at least one finding and cite evidence. Then link each finding to the material that supports it.",16,muted);
            foreach(var reasonId in reasons)foreach(var evidenceId in cited){string key=reasonId+"|"+evidenceId;bool selected=pairs.Contains(key);var card=AddCard(right,"PairCard-"+key,90);AddCardTitle(card,reasonId+"  ↔  "+evidenceId,15);AddCardButton(card,"Pair-"+reasonId+"-"+evidenceId,selected?"LINKED":"LINK",selected?amber:muted,()=>{if(!pairs.Add(key))pairs.Remove(key);ShowInvestigation();},.70f,.99f);}
            notesInput=Input(content,"OptionalNotes",notes,new Vector2(.04f,.15f),new Vector2(.66f,.26f),true);notesInput.onValueChanged.AddListener(value=>notes=value);SetPlaceholder(notesInput,"Optional notes for human analysis — not automatically scored");
            Button(content,"Action-Close","CLOSE ALERT",action==Disposition.Close?amber:muted,new Vector2(.69f,.19f),new Vector2(.82f,.26f),()=>{action=Disposition.Close;ShowInvestigation();});Button(content,"Action-Escalate","ESCALATE",action==Disposition.Escalate?amber:danger,new Vector2(.83f,.19f),new Vector2(.96f,.26f),()=>{action=Disposition.Escalate;ShowInvestigation();});Button(content,"SubmitDecision","SUBMIT DECISION",cyan,new Vector2(.69f,.08f),new Vector2(.96f,.16f),SubmitDecision);Label(content,"3  Choose a final action. Escalate = internal further review, not an STR.",15,muted,new Vector2(.04f,.07f),new Vector2(.66f,.14f));
        }

        void ShowRequests()
        {
            ClearRoot();Background(root,navy);var modal=Box(root,"RequestPanel",new Vector2(.18f,.14f),new Vector2(.82f,.86f),panel);Title(modal,"REQUEST INFORMATION",34,ink,new Vector2(.07f,.86f),new Vector2(.93f,.95f));Label(modal,"Select a specific request. It will be logged once, may reveal new material, and then returns you to the investigation. A request does not complete the attempt.",18,muted,new Vector2(.07f,.75f),new Vector2(.93f,.85f));var scroll=Scroll(modal,"RequestScroll",new Vector2(.07f,.17f),new Vector2(.93f,.72f));
            foreach(var r in scenario.Requests){bool used=controller.Session.Requested.Contains(r.Id);var card=AddCard(scroll,"RequestCard-"+r.Id,130);AddCardTitle(card,r.Label+(used?" • REQUESTED":""),17);AddCardBody(card,used?r.Reply:"Scripted teaching response; choose only if this is a material information gap.",14);var request=r;var b=AddCardButton(card,"Request-"+r.Id,used?"DONE":"REQUEST",used?muted:amber,()=>MakeRequest(request),.75f,.99f);b.interactable=!used;}
            Button(modal,"ReturnToCase","RETURN",muted,new Vector2(.07f,.05f),new Vector2(.27f,.13f),ShowInvestigation);
        }

        void MakeRequest(RequestData request){var decision=BuildSubmission(Disposition.RequestInformation);decision.RequestId=request.Id;bool ok=controller.Request(decision);tab="Evidence";ShowInvestigation();SetStatus(ok?"REQUEST COMPLETE • "+request.Reply:"REQUEST NOT MADE • it may already be complete");}

        void ShowNetwork()
        {
            Title(content,"LINK ANALYSIS",34,ink,new Vector2(.04f,.90f),new Vector2(.96f,.97f));Label(content,"Select a node for profile detail. Select a route to see its supporting ledger activity. Marks are recorded but do not independently earn points.",16,muted,new Vector2(.04f,.85f),new Vector2(.96f,.90f));
            var graph=Box(content,"NetworkGraph",new Vector2(.04f,.08f),new Vector2(.70f,.82f),panel);Canvas.ForceUpdateCanvases();foreach(var g in scenario.Transactions.GroupBy(t=>t.From+">"+t.To)){var ids=g.Key.Split('>');DrawEdge(graph,scenario.Accounts.Single(x=>x.Id==ids[0]),scenario.Accounts.Single(x=>x.Id==ids[1]));}
            foreach(var a in scenario.Accounts){var account=a;var node=Button(graph,"Node-"+a.Id,a.Id+"\n"+a.Name,controller.Session.MarkedAccounts.Contains(a.Id)?amber:cyan,new Vector2(a.X-.09f,a.Y-.06f),new Vector2(a.X+.09f,a.Y+.06f),()=>ShowNode(account));node.GetComponentInChildren<TextMeshProUGUI>().fontSize=14;}
            var info=Box(content,"NetworkLegend",new Vector2(.72f,.08f),new Vector2(.96f,.82f),panel);Title(info,"ROUTE NOTES",22,ink,new Vector2(.07f,.88f),new Vector2(.93f,.96f));string nodeText="Every line comes from the displayed ledger. External cash and virtual-asset movements exist only as evidence memos, not hidden graph edges.";if(selectedNode!=""){var a=scenario.Accounts.Single(x=>x.Id==selectedNode);nodeText="SELECTED "+a.Id+" • "+a.Name+"\n"+a.Occupation+" • declared "+a.MonthlyIncome+"\nPurpose: "+a.Purpose;}Label(info,nodeText,15,muted,new Vector2(.07f,.68f),new Vector2(.93f,.87f));
            int idx=0;foreach(var g in scenario.Transactions.GroupBy(t=>t.From+">"+t.To)){string key=g.Key;Button(info,"Route-"+key,key+"  •  "+g.Count()+" tx",controller.Session.MarkedRoutes.Contains(key)?amber:muted,new Vector2(.07f,.57f-idx*.09f),new Vector2(.93f,.64f-idx*.09f),()=>ShowRoute(key));idx++;}
        }

        void DrawEdge(RectTransform graph,AccountData a,AccountData b)
        {
            Vector2 p1=new(a.X,a.Y),p2=new(b.X,b.Y),delta=p2-p1,mid=(p1+p2)/2;float width=Mathf.Max(1,graph.rect.width),height=Mathf.Max(1,graph.rect.height),angle=Mathf.Atan2(delta.y*height,delta.x*width)*Mathf.Rad2Deg;var line=Box(graph,"Line-"+a.Id+"-"+b.Id,mid,mid,new Color(cyan.r,cyan.g,cyan.b,.45f));line.anchorMin=line.anchorMax=mid;line.sizeDelta=new Vector2(new Vector2(delta.x*width,delta.y*height).magnitude,3);line.localEulerAngles=new Vector3(0,0,angle);
        }
        void ShowNode(AccountData a){controller.Mark(a.Id,false);selectedNode=a.Id;tab="Network";ShowInvestigation();SetStatus("MARKED ACCOUNT • "+a.Id);}
        void ShowRoute(string key){controller.Mark(key,true);routeFilter=key;accountFilter="All";channelFilter="All";tab="Transactions";ShowInvestigation();SetStatus("ROUTE • "+key+" • exact supporting ledger rows");}

        void SubmitDecision()
        {
            if(action==null){SetStatus("CHOOSE CLOSE ALERT OR ESCALATE BEFORE SUBMITTING");return;}if(reasons.Count==0||cited.Count==0||pairs.Count==0){SetStatus("ADD A FINDING, CITED EVIDENCE AND AT LEAST ONE LINK BEFORE SUBMITTING");return;}
            var result=controller.Submit(BuildSubmission(action.Value));storage.Save(controller.Session);ShowResult(result);
        }
        DecisionSubmission BuildSubmission(Disposition disposition)=>new(){Action=disposition,Notes=notes,ReasonIds=reasons.OrderBy(x=>x).ToList(),EvidenceIds=cited.OrderBy(x=>x).ToList(),Pairs=pairs.Select(p=>p.Split('|')).Select(x=>new EvidencePair(x[0],x[1])).ToList()};

        void ShowResult(EvaluationResult result)
        {
            ClearRoot();Background(root,navy);var header=Box(root,"ResultHeader",new Vector2(0,.84f),Vector2.one,panel);Title(header,"INVESTIGATION RESULT",34,ink,new Vector2(.05f,.48f),new Vector2(.70f,.90f));Label(header,"FINAL ACTION • "+controller.Session.Submission.Action+"    ATTEMPT • "+controller.Session.AttemptId[..8],15,muted,new Vector2(.05f,.15f),new Vector2(.70f,.48f));var score=Title(header,result.Total+" / 100",48,result.Total>=75?cyan:amber,new Vector2(.72f,.26f),new Vector2(.95f,.88f),TextAlignmentOptions.Right);score.gameObject.name="ScoreSummary";
            var cards=Box(root,"ScoreBreakdown",new Vector2(.04f,.68f),new Vector2(.96f,.81f),navy);ScoreCard(cards,"EVIDENCE",result.EvidenceScore,25,0);ScoreCard(cards,"FINDINGS",result.ReasonScore,25,1);ScoreCard(cards,"ACTION",result.ActionScore,30,2);ScoreCard(cards,"LINKS",result.PairScore,20,3);
            var scroll=Scroll(root,"FeedbackScroll",new Vector2(.04f,.15f),new Vector2(.96f,.65f));AddParagraph(scroll,"EXPLANATORY FEEDBACK",17,cyan);foreach(var f in result.Feedback)AddParagraph(scroll,"• "+f,17,ink);AddParagraph(scroll,"Triggered rules: "+string.Join(", ",result.TriggeredRules),15,muted);
            Button(root,"Replay","REPLAY",muted,new Vector2(.04f,.04f),new Vector2(.19f,.11f),()=>StartCase(scenario.Id));Button(root,"RetrySave","RETRY SAVE",storage.LastError==""?muted:danger,new Vector2(.21f,.04f),new Vector2(.36f,.11f),()=>RetrySave(result));Button(root,"AcknowledgeFeedback","ACKNOWLEDGE & RETURN",cyan,new Vector2(.70f,.04f),new Vector2(.96f,.11f),()=>AcknowledgeFeedback(result));if(storage.LastError!="")Label(root,storage.LastError,14,danger,new Vector2(.38f,.04f),new Vector2(.68f,.11f));
        }
        void AcknowledgeFeedback(EvaluationResult result){controller.ViewFeedback();acknowledgementPending=true;if(storage.Save(controller.Session)){acknowledgementPending=false;ShowMenu("FEEDBACK ACKNOWLEDGED • "+scenario.Id+" complete");}else ShowResult(result);}
        void RetrySave(EvaluationResult result){if(storage.Save(controller.Session)&&acknowledgementPending){acknowledgementPending=false;ShowMenu("FEEDBACK ACKNOWLEDGED • "+scenario.Id+" complete");}else ShowResult(result);}
        void ScoreCard(RectTransform parent,string label,int score,int max,int index){float x=index*.25f;var c=Box(parent,"Score-"+label,new Vector2(x,.05f),new Vector2(x+.235f,.95f),panel);Label(c,label,14,muted,new Vector2(.08f,.56f),new Vector2(.92f,.88f));Title(c,score+" / "+max,24,ink,new Vector2(.08f,.12f),new Vector2(.92f,.58f));}

        void ShowHistory()
        {
            participant=participantInput==null?participant:participantInput.text.Trim();ClearRoot();Background(root,navy);Title(root,"ATTEMPT HISTORY",38,ink,new Vector2(.05f,.89f),new Vector2(.70f,.97f));Button(root,"HistoryBack","← LIBRARY",muted,new Vector2(.80f,.90f),new Vector2(.95f,.96f),()=>ShowMenu());var scroll=Scroll(root,"HistoryScroll",new Vector2(.05f,.08f),new Vector2(.95f,.86f));var mine=storage.Records.Where(r=>r.ParticipantCode==participant).OrderByDescending(r=>r.CompletedUtc).ToList();if(mine.Count==0)AddParagraph(scroll,"No completed attempts for "+participant+".",18,muted);
            foreach(var group in mine.GroupBy(r=>r.ScenarioId)){AddParagraph(scroll,group.Key+"  FIRST "+group.OrderBy(r=>r.CompletedUtc).First().Result.Total+"  •  BEST "+group.Max(r=>r.Result.Total),18,cyan);foreach(var r in group){var card=AddCard(scroll,"History-"+r.AttemptId,95);AddCardTitle(card,r.CompletedUtc+"  "+r.Submission.Action+"  "+r.Result.Total+" / 100",16);AddCardBody(card,"Attempt "+r.AttemptId[..8]+" • scenario "+r.ScenarioVersion+" • rules "+r.RuleVersion,14);}}
        }

        void ExportRecords(){try{string folder=Path.Combine(Application.persistentDataPath,"Exports",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(folder);File.WriteAllText(Path.Combine(folder,"attempts.csv"),storage.ExportCsv());foreach(var r in storage.Records)File.WriteAllText(Path.Combine(folder,r.AttemptId+".json"),new UnityRecordCodec().Encode(r));ShowMenu("EXPORTED • "+folder);}catch(Exception e){ShowMenu("ERROR • export failed: "+e.Message);}}

        string StatusLine()=>scenario.Id+" • attempt "+controller.Session.AttemptId[..8]+" • "+controller.Session.Requested.Count+" request(s)";
        void SetStatus(string value){if(statusText!=null)statusText.text=value;}
        void ClearRoot(){foreach(Transform child in root){child.gameObject.SetActive(false);Destroy(child.gameObject);}}
        static void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;}
        void Background(RectTransform parent,Color color){var image=parent.GetComponent<UnityEngine.UI.Image>();if(image==null)image=parent.gameObject.AddComponent<UnityEngine.UI.Image>();image.color=color;image.raycastTarget=false;}
        RectTransform Box(RectTransform parent,string name,Vector2 min,Vector2 max,Color color){var go=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image));var r=go.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;var image=go.GetComponent<UnityEngine.UI.Image>();image.color=color;image.raycastTarget=false;return r;}
        TextMeshProUGUI Label(RectTransform parent,string value,float size,Color color,Vector2 min,Vector2 max,TextAlignmentOptions align=TextAlignmentOptions.Left){var go=new GameObject("Text",typeof(RectTransform),typeof(TextMeshProUGUI));var r=go.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;var t=go.GetComponent<TextMeshProUGUI>();t.text=value;t.font=Font;t.fontSize=size;t.color=color;t.alignment=align;t.textWrappingMode=TextWrappingModes.Normal;t.raycastTarget=false;return t;}
        TextMeshProUGUI Title(RectTransform p,string v,float s,Color c,Vector2 min,Vector2 max,TextAlignmentOptions a=TextAlignmentOptions.Left){var t=Label(p,v,s,c,min,max,a);t.fontStyle=FontStyles.Bold;return t;}
        UnityEngine.UI.Button Button(RectTransform parent,string name,string value,Color color,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction click){var r=Box(parent,name,min,max,color);r.GetComponent<UnityEngine.UI.Image>().raycastTarget=true;var b=r.gameObject.AddComponent<UnityEngine.UI.Button>();b.targetGraphic=r.GetComponent<UnityEngine.UI.Image>();var colors=b.colors;colors.highlightedColor=Color.Lerp(color,Color.white,.18f);colors.pressedColor=Color.Lerp(color,Color.black,.2f);b.colors=colors;b.onClick.AddListener(click);Title(r,value,15,color.grayscale<.35f?ink:navy,new Vector2(.04f,.05f),new Vector2(.96f,.95f),TextAlignmentOptions.Center);return b;}
        void NavButton(RectTransform p,string name,string value,float y,UnityEngine.Events.UnityAction click,bool active=false)=>Button(p,name,value,active?cyan:panel2,new Vector2(.08f,y),new Vector2(.92f,y+.07f),click);
        RectTransform Scroll(RectTransform parent,string name,Vector2 min,Vector2 max)
        {
            var scroll=Box(parent,name,min,max,panel);var sr=scroll.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();sr.horizontal=false;sr.movementType=UnityEngine.UI.ScrollRect.MovementType.Clamped;var viewport=Box(scroll,"Viewport",Vector2.zero,Vector2.one,panel);var image=viewport.GetComponent<UnityEngine.UI.Image>();image.raycastTarget=true;viewport.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            var c=Box(viewport,"Content",new Vector2(0,1),Vector2.one,Color.clear);c.pivot=new Vector2(.5f,1);c.anchorMin=new Vector2(0,1);c.anchorMax=new Vector2(1,1);c.anchoredPosition=Vector2.zero;c.sizeDelta=Vector2.zero;var layout=c.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();layout.padding=new RectOffset(18,18,18,18);layout.spacing=12;layout.childControlWidth=true;layout.childForceExpandWidth=true;layout.childControlHeight=false;layout.childForceExpandHeight=false;var fitter=c.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>();fitter.verticalFit=UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;sr.viewport=viewport;sr.content=c;return c;
        }
        void AddParagraph(RectTransform contentRoot,string value,float size,Color color){var go=new GameObject("Paragraph",typeof(RectTransform),typeof(TextMeshProUGUI),typeof(UnityEngine.UI.LayoutElement));go.transform.SetParent(contentRoot,false);var t=go.GetComponent<TextMeshProUGUI>();t.text=value;t.font=Font;t.fontSize=size;t.color=color;t.textWrappingMode=TextWrappingModes.Normal;t.raycastTarget=false;go.GetComponent<UnityEngine.UI.LayoutElement>().minHeight=Mathf.Max(42,Mathf.Ceil(value.Length/85f)*32+24);}
        RectTransform AddCard(RectTransform contentRoot,string name,float height){var r=Box(contentRoot,name,Vector2.zero,Vector2.one,panel2);var le=r.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();le.minHeight=height;le.preferredHeight=height;return r;}
        void AddCardTitle(RectTransform card,string value,float size)=>Title(card,value,size,ink,new Vector2(.035f,.62f),new Vector2(.68f,.94f));
        void AddCardBody(RectTransform card,string value,float size)=>Label(card,value,size,muted,new Vector2(.035f,.08f),new Vector2(.68f,.65f));
        UnityEngine.UI.Button AddCardButton(RectTransform card,string name,string value,Color color,UnityEngine.Events.UnityAction click,float min,float max)=>Button(card,name,value,color,new Vector2(min,.25f),new Vector2(max,.75f),click);
        TMP_InputField Input(RectTransform parent,string name,string value,Vector2 min,Vector2 max,bool multiline)
        {
            var r=Box(parent,name,min,max,panel2);r.GetComponent<UnityEngine.UI.Image>().raycastTarget=true;var input=r.gameObject.AddComponent<TMP_InputField>();var viewport=Box(r,"Text Area",new Vector2(.025f,.08f),new Vector2(.975f,.92f),Color.clear);viewport.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();var text=Label(viewport,"",17,ink,Vector2.zero,Vector2.one);text.gameObject.name="Text";text.raycastTarget=true;input.textViewport=viewport;input.textComponent=text;input.text=value;input.lineType=multiline?TMP_InputField.LineType.MultiLineNewline:TMP_InputField.LineType.SingleLine;input.richText=false;return input;
        }
        void SetPlaceholder(TMP_InputField input,string value){var t=Label(input.textViewport,value,15,muted,Vector2.zero,Vector2.one);t.fontStyle=FontStyles.Italic;input.placeholder=t;}
        void CycleFilter(RectTransform parent,string name,List<string> values,string current,Vector2 min,Vector2 max,Action<string> changed){Button(parent,name,current+"  ▾",muted,min,max,()=>{int next=(values.IndexOf(current)+1)%values.Count;changed(values[next]);});}

        sealed class UnityRecordCodec:IRecordCodec{public string Encode(InvestigationSession value)=>JsonUtility.ToJson(value,true);public InvestigationSession Decode(string json)=>JsonUtility.FromJson<InvestigationSession>(json);}
    }
}
