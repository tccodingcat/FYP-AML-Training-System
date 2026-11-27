using System;
using System.Linq;
using System.Collections.Generic;
namespace AmlTrainer.Core
{
    public sealed class SessionController
    {
        public ScenarioDefinition Scenario { get; private set; }
        public InvestigationSession Session { get; private set; }
        public SessionController(ScenarioDefinition scenario, string participant)
        {
            if (string.IsNullOrWhiteSpace(participant) || participant.Length > 32 || participant.Any(c => !char.IsLetterOrDigit(c) && c != '-' && c != '_'))
                throw new ArgumentException("Use an anonymous code of 1-32 letters, digits, hyphens or underscores.");
            Scenario = scenario;
            Session = new InvestigationSession { AttemptId=Guid.NewGuid().ToString("N"), ParticipantCode=participant,
                ScenarioId=scenario.Id, ScenarioVersion=scenario.Version,RuleVersion=scenario.RuleVersion,StartedUtc=Utc(),
                AvailableEvidence=scenario.Evidence.Where(e=>e.InitiallyAvailable).Select(e=>e.Id).ToList() };
            Log("start",scenario.Id);
        }
        public bool View(string id)
        {
            if(Session.Completed || !Session.AvailableEvidence.Contains(id) || Session.ViewedEvidence.Contains(id)) return false;
            Session.ViewedEvidence.Add(id);Log("view_evidence",id);return true;
        }
        public static SessionController Resume(ScenarioDefinition scenario, InvestigationSession session)
        {
            var controller=new SessionController(scenario,session.ParticipantCode);
            controller.Session=SessionSnapshots.Copy(session);
            return controller;
        }
        public bool Request(DecisionSubmission decision)
        {
            if(Session.Completed || decision.Action!=Disposition.RequestInformation || Session.Requested.Contains(decision.RequestId)) return false;
            var request=Scenario.Requests.FirstOrDefault(r=>r.Id==decision.RequestId);
            if(request==null) return false;
            var snapshot=Copy(decision);
            Session.RequestRecords.Add(new RequestRecord { Decision=snapshot,Evaluation=PolicyEngine.Evaluate(Scenario,Session,snapshot),Utc=Utc() });
            Session.Requested.Add(request.Id);
            foreach(var id in request.Reveals) if(Scenario.Evidence.Any(e=>e.Id==id) && !Session.AvailableEvidence.Contains(id)) Session.AvailableEvidence.Add(id);
            Log("request_information",request.Id);return true;
        }
        public EvaluationResult Submit(DecisionSubmission decision)
        {
            if(Session.Completed) return Session.Result;
            if(decision.Action==Disposition.RequestInformation) throw new InvalidOperationException("Requests return to investigation and cannot complete an attempt.");
            Session.Submission=Copy(decision);
            Session.Result=PolicyEngine.Evaluate(Scenario,Session,Session.Submission);
            Session.Completed=true;Session.CompletedUtc=Utc();Log("submit",decision.Action.ToString());return Session.Result;
        }
        public void ViewFeedback()
        {
            if(!Session.Completed || Session.FeedbackViewed) return;
            Session.FeedbackViewed=true;Log("feedback_viewed",Session.Result.Total.ToString());
        }
        public void Mark(string id, bool route)
        {
            if(Session.Completed) return;
            bool valid = route ? Scenario.Transactions.Any(t=>t.From+">"+t.To==id) : Scenario.Accounts.Any(a=>a.Id==id);
            if(!valid) return;
            var list=route?Session.MarkedRoutes:Session.MarkedAccounts;
            if(list.Contains(id))list.Remove(id);else list.Add(id);
            Log(route?"mark_route":"mark_account",id);
        }
        public void Log(string type,string value) => Session.Events.Add(new SessionEvent { Type=type,Value=value,Utc=Utc() });
        static string Utc()=>DateTime.UtcNow.ToString("o");
        static DecisionSubmission Copy(DecisionSubmission d)=>new DecisionSubmission {
            Action=d.Action,RequestId=d.RequestId,Notes=d.Notes??"",ReasonIds=d.ReasonIds.Distinct().ToList(),EvidenceIds=d.EvidenceIds.Distinct().ToList(),
            CitedReceipt=d.CitedReceipt??"",CitedOutflow=d.CitedOutflow??"",
            PinnedTransactionIds=(d.PinnedTransactionIds??new List<string>()).Distinct().ToList(),
            TransactionLinks=(d.TransactionLinks??new List<TransactionReasonLink>()).Where(l=>l!=null).Select(l=>new TransactionReasonLink(l.ReasonId,l.TransactionId)).ToList(),
            Pairs=d.Pairs.Select(p=>new EvidencePair(p.ReasonId,p.EvidenceId)).ToList() };
    }
}
