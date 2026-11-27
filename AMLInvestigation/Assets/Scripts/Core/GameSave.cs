using System;
using System.Collections.Generic;
using System.Linq;

namespace AmlTrainer.Core
{
    [Serializable] public sealed class InvestigationProgress
    {
        public InvestigationSession Session;
        public DecisionSubmission Draft;
        public bool HasAction;
        public DeskViewState View=new DeskViewState();
    }
    [Serializable] public sealed class DeskViewState
    {
        public int ComputerPage,DocumentIndex,ActiveReason=-1,Surface,FeedbackIndex;
        public int Direction,AmountPreset,RequestIndex,Hint,ExtractPage,LinkPage;
        public string Channel="",MinimumText="",MaximumText="",SelectedRow="",AmountError="";
        public double Minimum,Maximum;
        public bool HasMaximum,ExtractOpen,TransactionMode;
        public float Scroll=1;
        public List<string> Staged=new List<string>();
    }
    [Serializable] public sealed class GameSave
    {
        public int Format=1;
        public string Id,Name,UpdatedUtc;
        public InvestigationProgress Progress;
        public static GameSave Create(M2Investigation investigation,string name)=>new GameSave {
            Name=string.IsNullOrWhiteSpace(name)?investigation.Scenario.Title:name.Trim(),
            UpdatedUtc=DateTime.UtcNow.ToString("o"),Progress=investigation.CaptureProgress() };
    }
    public static class SessionSnapshots
    {
        public static DecisionSubmission Copy(DecisionSubmission d)=>d==null?null:new DecisionSubmission {
            Action=d.Action,RequestId=d.RequestId,Notes=d.Notes,CitedReceipt=d.CitedReceipt,CitedOutflow=d.CitedOutflow,
            ReasonIds=d.ReasonIds.ToList(),EvidenceIds=d.EvidenceIds.ToList(),PinnedTransactionIds=d.PinnedTransactionIds.ToList(),
            Pairs=d.Pairs.Select(p=>new EvidencePair(p.ReasonId,p.EvidenceId)).ToList(),
            TransactionLinks=d.TransactionLinks.Select(l=>new TransactionReasonLink(l.ReasonId,l.TransactionId)).ToList() };
        static EvaluationResult Copy(EvaluationResult r)=>r==null?null:new EvaluationResult {
            EvidenceScore=r.EvidenceScore,ReasonScore=r.ReasonScore,ActionScore=r.ActionScore,PairScore=r.PairScore,Total=r.Total,
            TriggeredRules=r.TriggeredRules.ToList(),Feedback=r.Feedback.ToList() };
        public static InvestigationSession Copy(InvestigationSession s)=>new InvestigationSession {
            AttemptId=s.AttemptId,GameId=s.GameId,ParticipantCode=s.ParticipantCode,ScenarioId=s.ScenarioId,
            ScenarioVersion=s.ScenarioVersion,RuleVersion=s.RuleVersion,StartedUtc=s.StartedUtc,CompletedUtc=s.CompletedUtc,
            Completed=s.Completed,FeedbackViewed=s.FeedbackViewed,AvailableEvidence=s.AvailableEvidence.ToList(),ViewedEvidence=s.ViewedEvidence.ToList(),
            Requested=s.Requested.ToList(),MarkedAccounts=s.MarkedAccounts.ToList(),MarkedRoutes=s.MarkedRoutes.ToList(),
            Events=s.Events.Select(e=>new SessionEvent{Type=e.Type,Value=e.Value,Utc=e.Utc}).ToList(),
            RequestRecords=s.RequestRecords.Select(r=>new RequestRecord{Decision=Copy(r.Decision),Evaluation=Copy(r.Evaluation),Utc=r.Utc}).ToList(),
            Submission=Copy(s.Submission),Result=Copy(s.Result) };
        public static void Validate(ScenarioDefinition definition,InvestigationProgress p)
        {
            var s=p?.Session;var d=p?.Draft;
            if(s==null || d==null || s.ScenarioId!=definition.Id || s.ScenarioVersion!=definition.Version || s.RuleVersion!=definition.RuleVersion)
                throw new ArgumentException("This save belongs to a different case or rules version.");
            if(!Guid.TryParseExact(s.AttemptId,"N",out _) || !Guid.TryParseExact(s.GameId,"N",out _) ||
                !GameSaveStore.ValidParticipant(s.ParticipantCode) || !DateTime.TryParse(s.StartedUtc,out _) ||
                s.AvailableEvidence==null || s.ViewedEvidence==null || s.Requested==null || s.Events==null || s.RequestRecords==null ||
                s.MarkedAccounts==null || s.MarkedRoutes==null || d.ReasonIds==null || d.EvidenceIds==null || d.Pairs==null ||
                d.PinnedTransactionIds==null || d.TransactionLinks==null || !Enum.IsDefined(typeof(Disposition),d.Action))
                throw new ArgumentException("The save has incomplete investigation data.");
            bool Evidence(string id)=>definition.Evidence.Any(e=>e.Id==id);
            bool Reason(string id)=>definition.Reasons.Any(r=>r.Id==id);
            bool Row(string id)=>definition.Transactions.Any(t=>t.Id==id);
            var allowed=definition.Evidence.Where(e=>e.InitiallyAvailable).Select(e=>e.Id).Concat(
                definition.Requests.Where(r=>s.Requested.Contains(r.Id)).SelectMany(r=>r.Reveals)).ToHashSet();
            if(s.Requested.Any(id=>!definition.Requests.Any(r=>r.Id==id)) || s.AvailableEvidence.Any(id=>!Evidence(id)||!allowed.Contains(id)) ||
                s.ViewedEvidence.Any(id=>!s.AvailableEvidence.Contains(id)) || d.ReasonIds.Any(id=>!Reason(id)) ||
                d.PinnedTransactionIds.Any(id=>!Row(id)) || d.EvidenceIds.Any(id=>!s.AvailableEvidence.Contains(id)) ||
                d.Pairs.Any(x=>x==null||!d.ReasonIds.Contains(x.ReasonId)||!s.AvailableEvidence.Contains(x.EvidenceId)) ||
                d.TransactionLinks.Any(x=>x==null||!d.ReasonIds.Contains(x.ReasonId)||!d.PinnedTransactionIds.Contains(x.TransactionId)) ||
                s.Events.Any(e=>e==null) || s.RequestRecords.Any(r=>r==null||r.Decision==null||r.Evaluation==null) ||
                (s.Completed && (s.Submission==null||s.Result==null||!DateTime.TryParse(s.CompletedUtc,out _))))
                throw new ArgumentException("The save contains unavailable evidence or invalid findings.");
        }
    }
}
