using System;
using System.Collections.Generic;
using System.Linq;

namespace AmlTrainer.Core
{
    // A small case loop using the existing session and deterministic policy engine.
    // UI and scene objects never act as the authority for submitted evidence.
    public sealed class M2Investigation
    {
        public SessionController Controller { get; private set; }
        public ScenarioDefinition Scenario => Controller.Scenario;
        public InvestigationSession Session => Controller.Session;
        public Disposition? Action { get; private set; }
        public string Notes = "";
        public string CitedReceipt { get; private set; } = "";
        public string CitedOutflow { get; private set; } = "";
        public string RowCitationSummary => "IN " + (CitedReceipt == "" ? "—" : CitedReceipt) +
            "   /   OUT " + (CitedOutflow == "" ? "—" : CitedOutflow);
        public readonly HashSet<string> Reasons = new HashSet<string>();
        public readonly HashSet<string> PinnedTransactions = new HashSet<string>();
        private readonly Dictionary<string,HashSet<string>> transactionLinks=new Dictionary<string,HashSet<string>>();
        private readonly Dictionary<string, HashSet<string>> links = new Dictionary<string, HashSet<string>>();
        private readonly ScenarioDefinition definition;
        private readonly string participant;

        public M2Investigation(ScenarioDefinition scenario, string participantCode="M2-DEMO")
        {
            definition=scenario;
            participant=participantCode;
            Restart();
        }
        public void Restart()
        {
            Controller=new SessionController(definition,participant);
            Reasons.Clear(); links.Clear(); Action=null; Notes="";
            CitedReceipt=CitedOutflow="";
            PinnedTransactions.Clear();transactionLinks.Clear();
        }
        public InvestigationProgress CaptureProgress()=>new InvestigationProgress {
            Session=SessionSnapshots.Copy(Session),Draft=Snapshot(),HasAction=Action.HasValue };
        public static M2Investigation Resume(ScenarioDefinition definition,InvestigationProgress progress,InvestigationSession finalRecord=null)
        {
            SessionSnapshots.Validate(definition,progress);
            var s=progress.Session;var d=progress.Draft;bool hasAction=progress.HasAction;
            if(finalRecord!=null)
            {
                if(!finalRecord.Completed || finalRecord.AttemptId!=s.AttemptId || finalRecord.ParticipantCode!=s.ParticipantCode || finalRecord.GameId!=s.GameId)
                    throw new ArgumentException("The completed record does not match this save.");
                s=finalRecord;d=finalRecord.Submission;hasAction=true;
            }
            var m=new M2Investigation(definition,s.ParticipantCode);
            m.Controller=SessionController.Resume(definition,s);
            m.Action=hasAction?(Disposition?)d.Action:null;m.Notes=d.Notes??"";
            m.CitedReceipt=d.CitedReceipt??"";m.CitedOutflow=d.CitedOutflow??"";
            m.Reasons.UnionWith(d.ReasonIds);m.PinnedTransactions.UnionWith(d.PinnedTransactionIds);
            foreach(var pair in d.Pairs)
            {
                if(!m.links.TryGetValue(pair.ReasonId,out var set))m.links[pair.ReasonId]=set=new HashSet<string>();
                set.Add(pair.EvidenceId);
            }
            foreach(var pair in d.TransactionLinks)
            {
                if(!m.transactionLinks.TryGetValue(pair.ReasonId,out var set))m.transactionLinks[pair.ReasonId]=set=new HashSet<string>();
                set.Add(pair.TransactionId);
            }
            return m;
        }
        public void ChooseAction(Disposition action) { if(!Session.Completed)Action=action; }
        public void ClearAction() { if(!Session.Completed)Action=null; }
        public void ToggleReason(string reason)
        {
            if(Session.Completed || !Scenario.Reasons.Any(r=>r.Id==reason))return;
            if(!Reasons.Add(reason))
            {
                Reasons.Remove(reason);links.Remove(reason);
                transactionLinks.Remove(reason);
                if(reason=="rapid")CitedReceipt=CitedOutflow="";
            }
        }
        public bool ToggleRowCitation(string rowId)
        {
            if(Session.Completed || !M6Cases.UsesCitations(Scenario))return false;
            var row=Scenario.Transactions.FirstOrDefault(t=>t.Id==rowId);
            if(row==null)return false;
            var account=Scenario.Accounts[0].Id;
            if(row.To==account)CitedReceipt=CitedReceipt==row.Id?"":row.Id;
            else if(row.From==account)CitedOutflow=CitedOutflow==row.Id?"":row.Id;
            else return false;
            Reasons.Add("rapid");
            Controller.Log("cite_rapid_rows",RowCitationSummary);
            return true;
        }
        public bool HasLink(string reason,string evidence) => links.TryGetValue(reason,out var set) && set.Contains(evidence);
        public bool PinTransactions(IEnumerable<string> ids)
        {
            if(Session.Completed)return false;
            var valid=ids.Distinct().Where(id=>Scenario.Transactions.Any(t=>t.Id==id)).ToArray();
            foreach(var id in valid)PinnedTransactions.Add(id);
            if(valid.Length>0)Controller.Log("pin_transactions",string.Join(",",valid));
            return valid.Length>0;
        }
        public void RemovePinned(IEnumerable<string> ids)
        {
            if(Session.Completed)return;
            foreach(var id in ids.ToArray())
            {
                PinnedTransactions.Remove(id);
                foreach(var set in transactionLinks.Values)set.Remove(id);
            }
            UpdateTransactionCitation();Controller.Log("unpin_transactions",string.Join(",",ids));
        }
        public bool HasTransactionLink(string reason,string id)=>transactionLinks.TryGetValue(reason,out var set)&&set.Contains(id);
        public bool ToggleTransactionLink(string reason,string id)
        {
            if(Session.Completed || !PinnedTransactions.Contains(id) || !Scenario.Reasons.Any(r=>r.Id==reason))return false;
            if(!transactionLinks.TryGetValue(reason,out var set))transactionLinks[reason]=set=new HashSet<string>();
            if(!set.Add(id))set.Remove(id);
            Reasons.Add(reason);UpdateTransactionCitation();return true;
        }
        private void UpdateTransactionCitation()
        {
            if(Scenario.TransactionLinkRules.Count==0)return;
            var rows=Scenario.Transactions.Where(t=>HasTransactionLink("rapid",t.Id)).OrderBy(t=>t.Time,StringComparer.Ordinal).ThenBy(t=>t.Id).ToList();
            CitedReceipt=rows.FirstOrDefault(t=>t.To==Scenario.Accounts[0].Id)?.Id??"";
            CitedOutflow=rows.FirstOrDefault(t=>t.From==Scenario.Accounts[0].Id)?.Id??"";
        }
        public bool ToggleLink(string reason,string evidence)
        {
            if(Session.Completed || !Scenario.Reasons.Any(r=>r.Id==reason) || !Session.AvailableEvidence.Contains(evidence))return false;
            Reasons.Add(reason);
            if(!links.TryGetValue(reason,out var set)){set=new HashSet<string>();links.Add(reason,set);}
            if(!set.Add(evidence))set.Remove(evidence);
            return true;
        }
        public DecisionSubmission Snapshot()
        {
            var pairs=Reasons.OrderBy(r=>r).SelectMany(r=>links.TryGetValue(r,out var set)
                ? set.OrderBy(e=>e).Select(e=>new EvidencePair(r,e)) : Enumerable.Empty<EvidencePair>()).ToList();
            return new DecisionSubmission{Action=Action??Disposition.Close,RequestId=Action==Disposition.RequestInformation?"support":"",
                CitedReceipt=CitedReceipt,CitedOutflow=CitedOutflow,
                PinnedTransactionIds=PinnedTransactions.OrderBy(id=>id,StringComparer.Ordinal).ToList(),
                TransactionLinks=Reasons.OrderBy(r=>r).SelectMany(r=>transactionLinks.TryGetValue(r,out var ids)?ids.OrderBy(id=>id).Select(id=>new TransactionReasonLink(r,id)):Enumerable.Empty<TransactionReasonLink>()).ToList(),
                Notes=Notes,ReasonIds=Reasons.OrderBy(r=>r).ToList(),Pairs=pairs,EvidenceIds=pairs.Select(p=>p.EvidenceId).Distinct().ToList()};
        }
        public bool TryRequest(string requestId,out string message)
        {
            var request=Scenario.Requests.FirstOrDefault(r=>r.Id==requestId);
            var decision=Snapshot();
            decision.Action=Disposition.RequestInformation;
            decision.RequestId=requestId;
            if(request==null || !Controller.Request(decision))
            {
                message="This request is unavailable or has already been answered.";
                return false;
            }
            Action=null;
            message=request.Reply;
            return true;
        }

        public bool TrySubmit(out string message)
        {
            if(Session.Completed){message="This attempt is complete. Read the feedback or start again.";return false;}
            if(!Action.HasValue){message="Choose an action first.";return false;}
            if(Action==Disposition.RequestInformation)
            {
                return TryRequest("support",out message);
            }
            if(Reasons.Count==0){message="Open the notebook and select at least one finding.";return false;}
            if(Reasons.Any(r=>(!links.TryGetValue(r,out var set)||set.Count==0) && (!transactionLinks.TryGetValue(r,out var rows)||rows.Count==0)))
            {message="In the notebook, link supporting documents or pinned transactions to every selected finding.";return false;}
            Controller.Submit(Snapshot()); Controller.ViewFeedback();
            message="Decision submitted. Review the feedback.";return true;
        }

        public static ScenarioDefinition CreateScenario()
        {
            var s=ScenarioCatalog.CreateAll().Single(x=>x.Id=="L1");
            s.Id="M2-L1"; s.Version=s.RuleVersion="M2.1";
            s.Title="The pass-through account";
            s.Brief="You are reviewing an alert on personal account A101. Compare the customer's declared profile with the movement of funds and their explanation. Link your findings to documents, then decide whether to close the alert or refer it for internal review.";
            s.Evidence=s.Evidence.Where(e=>new[]{"L1-E1","L1-E2","L1-E4","L1-E6"}.Contains(e.Id)).ToList();
            s.Evidence[0].Title="Customer profile";
            s.Evidence[1].Title="Transaction summary";
            s.Evidence[1].Body="08 Sep 2026 / Account A101 / Amounts in HKD\n\nSeven different remitters each paid in 40,000: total 280,000.\n\nEach receipt was followed 20 minutes later by a 39,000 cash withdrawal or transfer. Total outward movement: 273,000.\n\nA separate 12,000 salary credit arrived the next day.\n\nThis is a summary of the 15 synthetic ledger entries. Timing and amounts are scenario settings.";
            s.Evidence[3].Title="Supporting-document reply";
            s.Reasons=s.Reasons.Where(r=>new[]{"profile","rapid","unsupported","amount"}.Contains(r.Id)).ToList();
            s.Reasons[0].Label="Activity does not match the declared profile";
            s.Reasons[1].Label="Funds move out rapidly after receipt";
            s.Reasons[2].Label="The explanation lacks supporting records";
            s.Reasons[3].Label="A large payment alone proves a crime";
            foreach(var rule in s.Rules)
            {
                rule.Evidence=rule.Evidence.Where(e=>e!="L1-E3").ToArray();
                rule.Requires=rule.Requires.Where(e=>e!="L1-E3").ToArray();
            }
            s.Requests=s.Requests.Where(r=>r.Id=="support").ToList();
            s.Requests[0].Reply="The customer could not provide invoices or relationship records. E4 has been added to the folder. This does not prove a crime; assess it alongside the existing evidence. Return to the investigation before making a final decision.";
            return s;
        }
    }
}
