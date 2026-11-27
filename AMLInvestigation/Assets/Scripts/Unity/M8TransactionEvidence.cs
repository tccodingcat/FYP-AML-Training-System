using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using Button=UnityEngine.UI.Button;
using Image=UnityEngine.UI.Image;

namespace AmlTrainer.Unity
{
    [DefaultExecutionOrder(70)]
    public sealed class M8TransactionEvidence : MonoBehaviour
    {
        public M2CasePresenter Presenter;
        public Button SelectFiltered,ClearSelection,ClearPins,ViewPinned,FolderTab;
        public Button[] RowSelect,TransactionRows;
        public Image[] RowMarks;
        public Button DocumentsMode,TransactionsMode,LinkAll,PreviousLinks,NextLinks;
        public TMP_Text LinkPage;
        public bool ExtractOpen {get;set;}
        public int StagedCount=>staged.Count;
        private readonly HashSet<string> staged=new HashSet<string>();
        private int extractPage,linkPage;
        private bool transactionMode;
        private M2Investigation Case=>Presenter.Case;
        private M3DeskTools Tools=>Presenter.ExtendedDesk;
        private List<TransactionData> Pinned=>Case.Scenario.Transactions.Where(t=>Case.PinnedTransactions.Contains(t.Id))
            .OrderBy(t=>t.Time,StringComparer.Ordinal).ThenBy(t=>t.Id,StringComparer.Ordinal).ToList();

        private void Start()
        {
            SelectFiltered.onClick.AddListener(()=>{foreach(var id in Tools.MatchingIds)staged.Add(id);Tools.RefreshView();});
            ClearSelection.onClick.AddListener(()=>{staged.Clear();Tools.RefreshView();});
            ClearPins.onClick.AddListener(()=>{Case.RemovePinned(Case.PinnedTransactions.ToArray());Tools.RefreshView();Presenter.RefreshEvidenceViews();});
            ViewPinned.onClick.AddListener(OpenExtract);FolderTab.onClick.AddListener(OpenExtract);
            for(int i=0;i<RowSelect.Length;i++){int slot=i;RowSelect[i].onClick.AddListener(()=>ToggleStaged(slot));}
            DocumentsMode.onClick.AddListener(()=>{transactionMode=false;Presenter.RefreshEvidenceViews();});
            TransactionsMode.onClick.AddListener(()=>{transactionMode=true;linkPage=0;Presenter.RefreshEvidenceViews();});
            PreviousLinks.onClick.AddListener(()=>{linkPage--;Presenter.RefreshEvidenceViews();});
            NextLinks.onClick.AddListener(()=>{linkPage++;Presenter.RefreshEvidenceViews();});
            for(int i=0;i<TransactionRows.Length;i++){int slot=i;TransactionRows[i].onClick.AddListener(()=>ToggleTransaction(slot));}
            LinkAll.onClick.AddListener(()=>{
                if(!Presenter.IsLinking)return;
                var reason=Case.Scenario.Reasons[Presenter.ActiveReason].Id;
                bool remove=Case.PinnedTransactions.All(id=>Case.HasTransactionLink(reason,id));
                foreach(var id in Case.PinnedTransactions)
                    if(Case.HasTransactionLink(reason,id)==remove)Case.ToggleTransactionLink(reason,id);
                Presenter.RefreshEvidenceViews();
            });
            RefreshFolderTab();Presenter.RefreshEvidenceViews();
        }
        public void ResetAttempt(){staged.Clear();extractPage=linkPage=0;ExtractOpen=transactionMode=false;}
        public void CaptureView(DeskViewState v)
        {
            v.Staged=staged.OrderBy(id=>id).ToList();v.ExtractOpen=ExtractOpen;v.ExtractPage=extractPage;v.LinkPage=linkPage;v.TransactionMode=transactionMode;
        }
        public void RestoreView(DeskViewState v)
        {
            staged.Clear();staged.UnionWith((v.Staged??new List<string>()).Where(id=>Case.Scenario.Transactions.Any(t=>t.Id==id)));
            ExtractOpen=v.ExtractOpen;extractPage=Math.Max(0,v.ExtractPage);linkPage=Math.Max(0,v.LinkPage);transactionMode=v.TransactionMode;
        }
        private void ToggleStaged(int slot)
        {
            var ids=Tools.MatchingIds;if(slot>=ids.Length||Case.Session.Completed)return;
            if(!staged.Add(ids[slot]))staged.Remove(ids[slot]);
            Tools.RefreshView();
        }
        public void PinSelectedOrCurrent()
        {
            if(Case.Session.Completed)return;
            if(staged.Count>0){Case.PinTransactions(staged);staged.Clear();}
            else if(Tools.SelectedId!=null)
            {
                if(Case.PinnedTransactions.Contains(Tools.SelectedId))Case.RemovePinned(new[]{Tools.SelectedId});
                else Case.PinTransactions(new[]{Tools.SelectedId});
            }
            Tools.RefreshView();Presenter.RefreshEvidenceViews();RefreshFolderTab();
        }
        public void RefreshLedger(TransactionData current,int hint)
        {
            var ids=Tools.MatchingIds;
            for(int i=0;i<RowSelect.Length;i++)
            {
                bool exists=i<ids.Length;
                RowSelect[i].gameObject.SetActive(exists);
                RowSelect[i].interactable=!Case.Session.Completed;
                RowMarks[i].enabled=exists && staged.Contains(ids[i]);
            }
            SelectFiltered.interactable=!Case.Session.Completed && ids.Length>0;
            ClearSelection.interactable=!Case.Session.Completed && staged.Count>0;
            ClearPins.interactable=!Case.Session.Completed && Case.PinnedTransactions.Count>0;
            ViewPinned.interactable=Case.PinnedTransactions.Count>0;
            Label(SelectFiltered,"SELECT FILTERED ("+ids.Length+")");
            Label(ViewPinned,"VIEW PINNED ("+Case.PinnedTransactions.Count+")");
            Tools.PinSummary.gameObject.SetActive(true);Tools.PinRow.gameObject.SetActive(true);
            Tools.PinSummary.text=staged.Count+" selected   /   "+Case.PinnedTransactions.Count+" pinned in folder";
            bool pinned=current!=null && Case.PinnedTransactions.Contains(current.Id);
            Label(Tools.PinRow,staged.Count>0?"PIN SELECTED ("+staged.Count+")":current==null?"PIN SELECTED":pinned?"UNPIN "+current.Id:"PIN "+current.Id);
            Tools.PinRow.interactable=!Case.Session.Completed && (staged.Count>0||current!=null) && hint==0;
            bool rapid=M6Cases.UsesCitations(Case.Scenario);
            Tools.HintButton.gameObject.SetActive(rapid);
            Label(Tools.HintButton,hint==0?"HINT":hint==1?"SHOW EXAMPLE":"BACK TO ENTRY");
            if(hint==1)Tools.TransactionDetail.text="Compare the salary with alert-day receipts and outflows. Select relevant entries, pin an extract, then link those entries to the appropriate finding in the notebook.";
            if(hint==2)Tools.TransactionDetail.text="Worked example\nT01: HKD 40,000 arrives at 09:00. T02: HKD 39,000 leaves at 09:20. These entries together can support rapid movement; pinning them alone does not earn points.";
            RefreshFolderTab();
        }
        public void RefreshFolderTab()
        {
            Label(FolderTab,"TX ("+Case.PinnedTransactions.Count+")");
            FolderTab.interactable=Case.PinnedTransactions.Count>0;
        }
        public void OpenExtract()
        {
            ExtractOpen=true;extractPage=0;
            Case.Controller.Log("view_transaction_extract",string.Join(",",Case.PinnedTransactions.OrderBy(id=>id)));
            Presenter.OpenObject(DeskObjectKind.Folder);
        }
        public void StepExtract(int step){extractPage+=step;RenderExtract();}
        public void RenderExtract()
        {
            var rows=Pinned;int pages=Math.Max(1,(rows.Count+2)/3);
            extractPage=Mathf.Clamp(extractPage,0,pages-1);
            Presenter.FolderHeading.text="Pinned transaction extract";
            Presenter.DocumentMeta.text=Case.Scenario.Accounts[0].Id+" / SELECTED ACCOUNT ENTRIES / "+rows.Count+" PINNED";
            Presenter.FolderBody.text=rows.Count==0?"No transactions pinned. Use Transactions to select and pin entries.":
                string.Join("\n\n",rows.Skip(extractPage*3).Take(3).Select(t=>
                    t.Id+" / "+t.Time+" / "+(t.To==Case.Scenario.Accounts[0].Id?"IN":"OUT")+" / HKD "+t.Amount.ToString("N2",CultureInfo.InvariantCulture)+
                    "\nFrom: "+t.From+"    To: "+t.To+"\n"+t.Channel+" / "+t.Narrative));
            Presenter.FolderSource.text="Derived transaction extract. Original account records remain unchanged.";
            Presenter.DocumentNumber.text="TX / "+(extractPage+1)+" OF "+pages;
            Presenter.FolderPrevious.interactable=extractPage>0;Presenter.FolderNext.interactable=extractPage+1<pages;
            Label(Presenter.FolderPrevious,"PREVIOUS PAGE");Label(Presenter.FolderNext,"NEXT PAGE");
            RefreshFolderTab();
        }
        private void ToggleTransaction(int slot)
        {
            if(!Presenter.IsLinking)return;
            var rows=Pinned;int index=linkPage*TransactionRows.Length+slot;if(index>=rows.Count)return;
            Case.ToggleTransactionLink(Case.Scenario.Reasons[Presenter.ActiveReason].Id,rows[index].Id);
            Presenter.RefreshEvidenceViews();
        }
        public void RefreshNotebook()
        {
            bool show=transactionMode && Presenter.IsLinking;
            if(transactionMode)foreach(var button in Presenter.EvidenceToggles)button.gameObject.SetActive(false);
            var rows=Pinned;int pages=Math.Max(1,(rows.Count+TransactionRows.Length-1)/TransactionRows.Length);
            linkPage=Mathf.Clamp(linkPage,0,pages-1);
            string reason=Presenter.IsLinking?Case.Scenario.Reasons[Presenter.ActiveReason].Id:"";
            for(int i=0;i<TransactionRows.Length;i++)
            {
                int index=linkPage*TransactionRows.Length+i;
                TransactionRows[i].gameObject.SetActive(show && index<rows.Count);
                if(index>=rows.Count)continue;
                var t=rows[index];bool linked=Case.HasTransactionLink(reason,t.Id);
                Label(TransactionRows[i],(linked?"LINKED ":"LINK ")+t.Id+" / "+(t.To==Case.Scenario.Accounts[0].Id?"IN":"OUT")+" / HKD "+t.Amount.ToString("N2",CultureInfo.InvariantCulture));
                TransactionRows[i].targetGraphic.color=linked?new Color(.17f,.42f,.36f):new Color(.15f,.29f,.32f);
                TransactionRows[i].interactable=!Case.Session.Completed;
            }
            foreach(var button in new[]{LinkAll,PreviousLinks,NextLinks})button.gameObject.SetActive(show);
            LinkPage.gameObject.SetActive(show);
            LinkPage.text=rows.Count==0?"Pin transactions in the ledger first.":"PAGE "+(linkPage+1)+" / "+pages+"   |   "+rows.Count+" PINNED";
            bool all=rows.Count>0 && rows.All(t=>Case.HasTransactionLink(reason,t.Id));
            Label(LinkAll,(all?"UNLINK":"LINK")+" ALL PINNED ("+rows.Count+")");
            LinkAll.interactable=rows.Count>0 && !Case.Session.Completed;
            PreviousLinks.interactable=linkPage>0;NextLinks.interactable=linkPage+1<pages;
            Label(TransactionsMode,"TRANSACTIONS ("+rows.Count+")");
            DocumentsMode.targetGraphic.color=transactionMode?new Color(.30f,.38f,.38f):new Color(.03f,.37f,.38f);
            TransactionsMode.targetGraphic.color=transactionMode?new Color(.03f,.37f,.38f):new Color(.30f,.38f,.38f);
        }
        private static void Label(Button button,string text)=>button.GetComponentInChildren<TMP_Text>(true).text=text;
    }
}
