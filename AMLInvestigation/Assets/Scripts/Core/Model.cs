using System;
using System.Collections.Generic;

namespace AmlTrainer.Core
{
    public enum Disposition { Close, RequestInformation, Escalate }
    [Serializable] public class AccountData { public string Id, Name, Occupation, MonthlyIncome, Purpose; public float X, Y; }
    [Serializable] public class TransactionData { public string Id, From, To, Time, Channel, Narrative; public double Amount; }
    [Serializable] public class EvidenceData { public string Id, Title, Body, Source; public bool InitiallyAvailable = true; }
    [Serializable] public class RequestData { public string Id, Label, Reply; public string[] Reveals = Array.Empty<string>(); }
    [Serializable] public class ReasonData { public string Id, Label; }
    [Serializable] public class RuleData
    {
        public string Id, ReasonId, Explanation, Source;
        public string[] Requires = Array.Empty<string>(), Excludes = Array.Empty<string>(), Evidence = Array.Empty<string>();
    }
    [Serializable] public class ActionPolicy
    {
        public string[] Requires = Array.Empty<string>(), Excludes = Array.Empty<string>();
        public Disposition[] Accepted = Array.Empty<Disposition>();
        public string[] AcceptedRequestIds = Array.Empty<string>();
        public string Explanation;
    }
    [Serializable] public class ScenarioDefinition
    {
        public string Id, Version = "1.0", RuleVersion = "1.0", Title, Brief, Provenance;
        public bool IsNetwork, IsPractice;
        public List<AccountData> Accounts = new List<AccountData>();
        public List<TransactionData> Transactions = new List<TransactionData>();
        public List<EvidenceData> Evidence = new List<EvidenceData>();
        public List<RequestData> Requests = new List<RequestData>();
        public List<ReasonData> Reasons = new List<ReasonData>();
        public List<RuleData> Rules = new List<RuleData>();
        public List<ActionPolicy> Policies = new List<ActionPolicy>();
        public List<LedgerExample> RapidExamples = new List<LedgerExample>();
        public List<TransactionLinkRule> TransactionLinkRules = new List<TransactionLinkRule>();
    }
    [Serializable] public class TransactionLinkRule { public string ReasonId; public string[] AllowedIds = Array.Empty<string>(); public bool RequiresRapidPair, RequiresAll, RequiresAlert; }
    [Serializable] public class TransactionReasonLink { public string ReasonId, TransactionId; public TransactionReasonLink() {} public TransactionReasonLink(string reason,string transaction){ReasonId=reason;TransactionId=transaction;} }
    [Serializable] public class EvidencePair { public string ReasonId, EvidenceId; public EvidencePair() { } public EvidencePair(string r, string e) { ReasonId = r; EvidenceId = e; } }
    [Serializable] public class LedgerExample { public string Receipt, Outflow; }
    [Serializable] public class DecisionSubmission
    {
        public Disposition Action;
        public string RequestId = "", Notes = "";
        public string CitedReceipt = "", CitedOutflow = "";
        public List<string> ReasonIds = new List<string>(), EvidenceIds = new List<string>();
        public List<EvidencePair> Pairs = new List<EvidencePair>();
        public List<string> PinnedTransactionIds = new List<string>();
        public List<TransactionReasonLink> TransactionLinks = new List<TransactionReasonLink>();
    }
    [Serializable] public class SessionEvent { public string Type, Value, Utc; }
    [Serializable] public class RequestRecord { public DecisionSubmission Decision; public EvaluationResult Evaluation; public string Utc; }
    [Serializable] public class EvaluationResult
    {
        public int EvidenceScore, ReasonScore, ActionScore, PairScore, Total;
        public List<string> TriggeredRules = new List<string>(), Feedback = new List<string>();
    }
    [Serializable] public class InvestigationSession
    {
        public string GameId = "";
        public string AttemptId, ParticipantCode, ScenarioId, ScenarioVersion, RuleVersion, StartedUtc, CompletedUtc;
        public bool Completed, FeedbackViewed;
        public List<string> AvailableEvidence = new List<string>(), ViewedEvidence = new List<string>(), Requested = new List<string>(), MarkedAccounts = new List<string>(), MarkedRoutes = new List<string>();
        public List<SessionEvent> Events = new List<SessionEvent>();
        public List<RequestRecord> RequestRecords = new List<RequestRecord>();
        public DecisionSubmission Submission;
        public EvaluationResult Result;
    }
}
