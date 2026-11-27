using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using Button=UnityEngine.UI.Button;

namespace AmlTrainer.Unity
{
    public sealed class M3DeskTools : MonoBehaviour
    {
        public const int LedgerPageId=4, RequestsPageId=5;
        public M2CasePresenter Presenter;
        public GameObject LedgerPage, RequestsPage;
        public Button LedgerTab, RequestsTab, FolderLedger;
        public TMP_Dropdown DirectionFilter, ChannelFilter, AmountFilter;
        public TMP_InputField MinimumAmount, MaximumAmount;
        public Button ClearFilters, OpenLedgerDocument;
        public UnityEngine.UI.ScrollRect LedgerScroll;
        public Button[] Rows, RequestChoices;
        public LedgerColumns[] Columns;
        public TMP_Text RangeLabel, TransactionDetail, FilterTotals, RequestDetail, RequestCount;
        public Button SendRequest, OpenReplyDocument;
        public Button PinRow, HintButton;
        public TMP_Text PinSummary;

        private static readonly double[] Minimums={0,39000,40000};
        private string[] channels;
        private int requestIndex;
        private float scrollPosition=1f;
        private List<TransactionData> matches;
        private string selectedId;
        private int hintStep;
        private double minimumAmount;
        private double? maximumAmount;
        private string amountError="";
        private M2Investigation Case => Presenter.Case;
        public int MatchCount => matches?.Count??0;
        public string SelectedId => selectedId;
        public string[] MatchingIds => matches?.Select(t=>t.Id).ToArray()??Array.Empty<string>();
        public void RefreshView()=>RefreshLedger();
        public void CaptureView(DeskViewState v)
        {
            v.Direction=DirectionFilter.value;v.Channel=channels!=null&&ChannelFilter.value<channels.Length?channels[ChannelFilter.value]:"";
            v.AmountPreset=AmountFilter.value;v.MinimumText=MinimumAmount?.text??"";v.MaximumText=MaximumAmount?.text??"";
            v.Minimum=minimumAmount;v.HasMaximum=maximumAmount.HasValue;v.Maximum=maximumAmount??0;v.AmountError=amountError;
            v.SelectedRow=selectedId;v.Scroll=scrollPosition;v.RequestIndex=requestIndex;v.Hint=hintStep;
        }
        public void RestoreView(DeskViewState v)
        {
            DirectionFilter.SetValueWithoutNotify(Mathf.Clamp(v.Direction,0,2));
            ChannelFilter.SetValueWithoutNotify(Math.Max(0,Array.IndexOf(channels,v.Channel)));
            AmountFilter.SetValueWithoutNotify(Mathf.Clamp(v.AmountPreset,0,Minimums.Length-1));
            MinimumAmount?.SetTextWithoutNotify(v.MinimumText??"");MaximumAmount?.SetTextWithoutNotify(v.MaximumText??"");
            minimumAmount=v.Minimum;maximumAmount=v.HasMaximum?(double?)v.Maximum:null;amountError=v.AmountError??"";
            selectedId=v.SelectedRow;scrollPosition=Mathf.Clamp01(v.Scroll);requestIndex=Mathf.Clamp(v.RequestIndex,0,Math.Max(0,Case.Scenario.Requests.Count-1));hintStep=Mathf.Clamp(v.Hint,0,2);
        }

        private void Start()
        {
            LedgerTab.onClick.AddListener(()=>Presenter.ShowComputerPage(LedgerPageId));
            RequestsTab.onClick.AddListener(()=>Presenter.ShowComputerPage(RequestsPageId));
            FolderLedger.onClick.AddListener(()=>{
                Presenter.OpenObject(DeskObjectKind.Computer);
                Presenter.ShowComputerPage(LedgerPageId);
            });
            ConfigureFilter(DirectionFilter,new[]{"All flows","Incoming","Outgoing"});
            ConfigureFilter(ChannelFilter,new[]{"All channels"});
            RefreshChannels();
            ConfigureFilter(AmountFilter,Minimums.Select(m=>m==0?"Any amount":Money(m)+" or more"));
            if(MinimumAmount!=null)
            {
                MinimumAmount.onEndEdit.AddListener(_=>ApplyAmountRange());
                MaximumAmount.onEndEdit.AddListener(_=>ApplyAmountRange());
            }
            Presenter.Desk.DismissPopup=DismissFilter;
            LedgerScroll.onValueChanged.AddListener(value=>{
                if(LedgerPage.activeInHierarchy)scrollPosition=Mathf.Clamp01(value.y);
            });
            ClearFilters.onClick.AddListener(()=>{ResetLedger();RefreshLedger();});
            OpenLedgerDocument.onClick.AddListener(()=>{
                scrollPosition=LedgerScroll.verticalNormalizedPosition;
                OpenDocument(LedgerDocumentId());
            });
            if(PinRow!=null)PinRow.onClick.AddListener(()=>{
                if(Presenter.TransactionEvidence!=null){Presenter.TransactionEvidence.PinSelectedOrCurrent();return;}
                if(!Case.ToggleRowCitation(selectedId))return;
                hintStep=0;
                RefreshLedger();
                Presenter.UpdateDeskStatus();
            });
            if(HintButton!=null)HintButton.onClick.AddListener(()=>{
                hintStep=(hintStep+1)%3;
                if(hintStep>0 && !Case.Session.Completed)Case.Controller.Log("ledger_hint",hintStep.ToString());
                RefreshLedger();
            });
            for(int i=0;i<Rows.Length;i++){int slot=i;Rows[i].onClick.AddListener(()=>SelectRow(slot));}
            for(int i=0;i<RequestChoices.Length;i++){int index=i;RequestChoices[i].onClick.AddListener(()=>SelectRequest(index));}
            SendRequest.onClick.AddListener(Send);
            OpenReplyDocument.onClick.AddListener(()=>{
                var id=Case.Scenario.Requests[requestIndex].Reveals.FirstOrDefault();
                if(id!=null)OpenDocument(id);
            });
        }

        public void ShowPage(int id)
        {
            if(id!=LedgerPageId && LedgerPage.activeInHierarchy)
                scrollPosition=LedgerScroll.verticalNormalizedPosition;
            LedgerPage.SetActive(id==LedgerPageId);
            RequestsPage.SetActive(id==RequestsPageId);
            if(id==LedgerPageId)RefreshLedger();
            if(id==RequestsPageId)RefreshRequests();
        }

        public void ResetAttempt()
        {
            RefreshChannels();
            ResetLedger();
            requestIndex=0;
        }

        private void RefreshChannels()
        {
            channels=new[]{""}.Concat(Case.Scenario.Transactions.Select(t=>t.Channel).Distinct().OrderBy(c=>c,StringComparer.Ordinal)).ToArray();
            ChannelFilter.ClearOptions();
            ChannelFilter.AddOptions(channels.Select(c=>c==""?"All channels":c).ToList());
            SizeMenu(ChannelFilter);
        }

        private string LedgerDocumentId()
        {
            if(Case.Scenario.Id=="P-CLOSE")return "PC-E2";
            if(Case.Scenario.Id=="P-REQUEST")return "PR-E1";
            return "L1-E2";
        }

        private void ResetLedger()
        {
            DirectionFilter.SetValueWithoutNotify(0);
            ChannelFilter.SetValueWithoutNotify(0);
            AmountFilter.SetValueWithoutNotify(0);
            minimumAmount=0;maximumAmount=null;amountError="";
            if(MinimumAmount!=null){MinimumAmount.SetTextWithoutNotify("");MaximumAmount.SetTextWithoutNotify("");}
            scrollPosition=1f;
            selectedId=null;
            hintStep=0;
        }

        private void ConfigureFilter(TMP_Dropdown dropdown,IEnumerable<string> options)
        {
            dropdown.ClearOptions();
            dropdown.AddOptions(options.ToList());
            SizeMenu(dropdown);
            dropdown.onValueChanged.AddListener(_=>{
                scrollPosition=1f;
                selectedId=null;
                hintStep=0;
                RefreshLedger();
            });
        }

        private void SizeMenu(TMP_Dropdown menu)
        {
            if(MinimumAmount==null)return; // Preserve earlier milestone scenes.
            menu.template.sizeDelta=new Vector2(menu.template.sizeDelta.x,Mathf.Min(8,menu.options.Count)*44+8);
        }

        private void ApplyAmountRange()
        {
            if(LedgerAmountRange.TryParse(MinimumAmount.text,MaximumAmount.text,out var min,out var max,out amountError))
            {
                minimumAmount=min;maximumAmount=max;
                scrollPosition=1f;selectedId=null;hintStep=0;
            }
            RefreshLedger();
        }

        private bool DismissFilter()
        {
            var open=DirectionFilter.IsExpanded?DirectionFilter:ChannelFilter.IsExpanded?ChannelFilter:AmountFilter.IsExpanded?AmountFilter:null;
            if(open==null)return false;
            open.Hide();
            return true;
        }

        private void SelectRow(int slot)
        {
            var transaction=matches[slot];
            selectedId=transaction.Id;
            hintStep=0;
            if(!Case.Session.Completed)Case.Controller.Log("inspect_transaction",selectedId);
            scrollPosition=LedgerScroll.verticalNormalizedPosition;
            RefreshLedger();
        }

        private void RefreshLedger()
        {
            float restorePosition=scrollPosition;
            matches=M3Ledger.Filter(Case.Scenario,(LedgerDirection)DirectionFilter.value,channels[ChannelFilter.value],
                MinimumAmount!=null?minimumAmount:Minimums[AmountFilter.value],MinimumAmount!=null?maximumAmount:null);
            var selected=matches.FirstOrDefault(t=>t.Id==selectedId)??matches.FirstOrDefault();
            selectedId=selected?.Id;
            var account=Case.Scenario.Accounts[0].Id;
            FilterTotals.text="MATCHING ENTRIES   "+matches.Count+" / "+Case.Scenario.Transactions.Count+
                "      IN   "+Money(matches.Where(t=>t.To==account).Sum(t=>t.Amount))+
                "      OUT   "+Money(matches.Where(t=>t.From==account).Sum(t=>t.Amount));
            for(int i=0;i<Rows.Length;i++)
            {
                Rows[i].gameObject.SetActive(i<matches.Count);
                if(i>=matches.Count)continue;
                var t=matches[i];
                var incoming=t.To==account;
                if(Columns!=null && Columns.Length==Rows.Length)Columns[i].Display(t,incoming);
                else Label(Rows[i],t.Id+"    "+t.Time.Substring(5)+"    "+(incoming?"IN":"OUT")+"    "+Money(t.Amount)+"    "+t.Channel);
                Rows[i].targetGraphic.color=t.Id==selectedId?new Color(.06f,.35f,.37f):new Color(.20f,.26f,.30f);
            }
            RangeLabel.text=matches.Count==0?"No matching entries. Adjust or clear the filters.":"Scroll to browse entries. Select a row for details.";
            if(MinimumAmount!=null)
            {
                if(amountError.Length>0)RangeLabel.text=amountError+" Showing the last valid range.";
                else RangeLabel.text+="\nHKD range: "+minimumAmount.ToString("N2",CultureInfo.InvariantCulture)+" to "+
                    (maximumAmount.HasValue?maximumAmount.Value.ToString("N2",CultureInfo.InvariantCulture):"any")+". Enter or leave a field to apply.";
                RangeLabel.color=amountError.Length>0?new Color(.65f,.16f,.10f):new Color(.16f,.20f,.24f);
            }
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(LedgerScroll.content);
            Canvas.ForceUpdateCanvases();
            LedgerScroll.StopMovement();
            LedgerScroll.verticalNormalizedPosition=restorePosition;
            scrollPosition=restorePosition;
            TransactionDetail.text=selected==null?"Select a matching entry to inspect its details.":
                selected.Id+"    /    "+selected.Channel+"\n"+selected.Time+"\n\nFrom: "+selected.From+
                "\nTo: "+selected.To+"\nAmount: "+Money(selected.Amount)+"\n\n"+selected.Narrative;
            OpenLedgerDocument.interactable=selected!=null;
            if(PinRow!=null)RefreshCitationControls(selected);
        }

        private void RefreshCitationControls(TransactionData selected)
        {
            if(Presenter.TransactionEvidence!=null){Presenter.TransactionEvidence.RefreshLedger(selected,hintStep);return;}
            bool cite=M6Cases.UsesCitations(Case.Scenario);
            PinRow.gameObject.SetActive(cite);
            PinSummary.gameObject.SetActive(cite);
            HintButton.gameObject.SetActive(cite);
            Label(OpenLedgerDocument,"OPEN CASE DOCUMENT");
            if(!cite)return;
            PinSummary.text="RAPID MOVEMENT    "+Case.RowCitationSummary;
            bool pinned=selected!=null && (Case.CitedReceipt==selected.Id || Case.CitedOutflow==selected.Id);
            Label(PinRow,pinned?"UNPIN "+selected.Id:selected==null?"PIN ENTRY":"PIN "+selected.Id+" TO FINDING");
            PinRow.interactable=selected!=null && !Case.Session.Completed && hintStep==0;
            Label(HintButton,hintStep==0?"HINT":hintStep==1?"SHOW EXAMPLE":"BACK TO ENTRY");
            if(hintStep==1)
                TransactionDetail.text="Compare the account's salary with third-party receipts on alert day. What happens soon after each credit? Pin two entries that support your finding.";
            else if(hintStep==2)
                TransactionDetail.text="Worked example\nT01: HKD 40,000 arrives at 09:00. T02: HKD 39,000 leaves at 09:20. Compare another receipt and outflow. Is salary followed by the same pattern?";
        }
        public Button RowFor(string id) => Rows[matches.FindIndex(t=>t.Id==id)];

        private void OpenDocument(string id)
        {
            int index=Case.Session.AvailableEvidence.IndexOf(id);
            if(index<0)return;
            Presenter.OpenDocumentAt(index);
        }

        private void SelectRequest(int index)
        {
            requestIndex=index;
            RefreshRequests();
        }

        private void Send()
        {
            var request=Case.Scenario.Requests[requestIndex];
            Case.TryRequest(request.Id,out _);
            RefreshRequests();
            Presenter.UpdateDeskStatus();
        }

        private void RefreshRequests()
        {
            for(int i=0;i<RequestChoices.Length;i++)
            {
                bool visible=i<Case.Scenario.Requests.Count;
                RequestChoices[i].gameObject.SetActive(visible);
                if(!visible)continue;
                var choice=Case.Scenario.Requests[i];
                Label(RequestChoices[i],choice.Label+"\n"+(Case.Session.Requested.Contains(choice.Id)?"ANSWERED":"AVAILABLE"));
                RequestChoices[i].targetGraphic.color=i==requestIndex?new Color(.06f,.35f,.37f):new Color(.20f,.26f,.30f);
            }
            if(Case.Scenario.Requests.Count==0)
            {
                RequestCount.text="No requests available";
                RequestDetail.text="All documents supplied for this practice case are in the folder.";
                SendRequest.interactable=false;
                Label(SendRequest,"NO REQUESTS");
                OpenReplyDocument.gameObject.SetActive(false);
                return;
            }
            var selected=Case.Scenario.Requests[requestIndex];
            bool answered=Case.Session.Requested.Contains(selected.Id);
            RequestCount.text=Case.Session.Requested.Count+" of "+Case.Scenario.Requests.Count+" requests answered";
            RequestDetail.text=selected.Label+"\n\n"+(answered?selected.Reply:
                Case.Session.Completed?"This attempt is complete.":"Send this request to receive a reply. You can continue reviewing the case afterwards.");
            SendRequest.interactable=!answered && !Case.Session.Completed;
            Label(SendRequest,answered?"ALREADY ANSWERED":"SEND REQUEST");
            OpenReplyDocument.gameObject.SetActive(answered && selected.Reveals.Any(Case.Session.AvailableEvidence.Contains));
        }

        private static string Money(double amount) => "HKD "+amount.ToString("N2",CultureInfo.InvariantCulture);
        private static void Label(Button button,string value) => button.GetComponentInChildren<TMP_Text>(true).text=value;
    }
}
