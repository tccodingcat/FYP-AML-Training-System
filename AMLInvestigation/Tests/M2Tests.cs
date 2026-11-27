using AmlTrainer.Core;

static class M2Tests
{
    public static void Run(Action<string,Action> check)
    {
        void Require(bool value){if(!value)throw new Exception("M2 assertion failed");}
        M2Investigation New()=>new(M2Investigation.CreateScenario());
        check("M6 ledger citations are required for full credit and reset with the attempt",()=>{
            var m=new M2Investigation(M6Cases.Main());
            Support(m);m.ToggleLink("profile","L1-E3");
            int Score()=>PolicyEngine.Evaluate(m.Scenario,m.Session,m.Snapshot()).Total;
            Require(Score()==92);
            Require(m.ToggleRowCitation("T01") && m.ToggleRowCitation("T04") && Score()==92);
            Require(m.ToggleRowCitation("T02") && Score()==100);
            Require(m.ToggleRowCitation("T02") && Score()==92);
            Require(!m.ToggleRowCitation("ghost"));
            m.ToggleRowCitation("T02"); m.ToggleReason("rapid");
            Require(m.CitedReceipt=="" && m.CitedOutflow=="");
            m.ToggleLink("rapid","L1-E2");m.ToggleRowCitation("T13");m.ToggleRowCitation("T14");
            Require(m.TrySubmit(out _) && m.Session.Submission.CitedOutflow=="T14" && m.Session.Result.Total==100);
            var codec=new JsonCodec();
            var roundTrip=codec.Decode(codec.Encode(m.Session));
            Require(roundTrip.Submission.CitedReceipt=="T13" && roundTrip.Submission.CitedOutflow=="T14");
            Require(!m.ToggleRowCitation("T02"));
            m.Restart();Require(m.CitedReceipt=="" && m.CitedOutflow=="");
        });
        void Support(M2Investigation m)
        {
            m.ToggleLink("profile","L1-E1");m.ToggleLink("profile","L1-E2");
            m.ToggleLink("rapid","L1-E2");m.ToggleLink("unsupported","L1-E4");
            m.ChooseAction(Disposition.Escalate);
        }
        check("M2 initial documents and rules are consistent",()=>{
            var m=New();Require(m.Session.AvailableEvidence.Count==3 && m.Scenario.Evidence.Count==4);
            Require(m.Scenario.Rules.All(r=>r.Evidence.All(e=>m.Scenario.Evidence.Any(x=>x.Id==e))));
            Require(m.Scenario.Transactions.Count==15 && m.Scenario.Accounts.Count==1);
        });
        check("M2 requires deliberate action and linked findings",()=>{
            var m=New();Require(!m.TrySubmit(out _));m.ChooseAction(Disposition.Close);Require(!m.TrySubmit(out _));
            m.ToggleReason("profile");Require(!m.TrySubmit(out _) && !m.Session.Completed);
        });
        check("M2 fully supported escalation evaluates correctly",()=>{
            var m=New();Support(m);Require(m.TrySubmit(out _) && m.Session.Result.Total==100 && m.Session.FeedbackViewed);
        });
        check("M2 premature close changes action feedback",()=>{
            var m=New();Support(m);m.ChooseAction(Disposition.Close);Require(m.TrySubmit(out _));
            Require(m.Session.Result.ActionScore==0 && m.Session.Result.Feedback.Any(f=>f.StartsWith("Reconsider")));
        });
        check("M2 unsupported reason and pair cannot earn full credit",()=>{
            var m=New();Support(m);m.ToggleLink("amount","L1-E2");Require(m.TrySubmit(out _) && m.Session.Result.Total<100);
            Require(m.Session.Result.Feedback.Any(f=>f.Contains("not supported")));
        });
        check("M2 request is nonterminal, reveals once and resets action",()=>{
            var m=New();m.ChooseAction(Disposition.RequestInformation);Require(m.TrySubmit(out _));
            Require(!m.Session.Completed && m.Session.AvailableEvidence.Contains("L1-E6") && m.Action==null);
            m.ChooseAction(Disposition.RequestInformation);Require(!m.TrySubmit(out _) && m.Session.RequestRecords.Count==1);
        });
        check("M2 requested reply can support a new final decision",()=>{
            var m=New();m.ChooseAction(Disposition.RequestInformation);m.TrySubmit(out _);Support(m);
            m.ToggleLink("unsupported","L1-E6");Require(m.TrySubmit(out _) && m.Session.Result.Total==100);
        });
        check("M2 hidden reply cannot be linked before request",()=>{
            var m=New();Require(!m.ToggleLink("unsupported","L1-E6") && m.Reasons.Count==0);
        });
        check("M2 deselecting a finding removes its links",()=>{
            var m=New();m.ToggleLink("profile","L1-E1");m.ToggleReason("profile");
            Require(!m.HasLink("profile","L1-E1") && m.Snapshot().EvidenceIds.Count==0);
        });
        check("M2 completed attempts cannot be edited or resubmitted",()=>{
            var m=New();Support(m);m.TrySubmit(out _);var score=m.Session.Result.Total;
            m.ToggleReason("rapid");m.ChooseAction(Disposition.Close);Require(!m.ToggleLink("amount","L1-E2"));
            Require(!m.TrySubmit(out _) && m.Session.Submission.Action==Disposition.Escalate && m.Session.Result.Total==score);
        });
        check("M2 replay clears selections, reply, viewed state and notes",()=>{
            var m=New();var id=m.Session.AttemptId;m.Controller.View("L1-E1");m.Notes="Test";
            m.ChooseAction(Disposition.RequestInformation);m.TrySubmit(out _);Support(m);m.TrySubmit(out _);m.Restart();
            Require(id!=m.Session.AttemptId && m.Session.ViewedEvidence.Count==0 && m.Session.Requested.Count==0);
            Require(m.Reasons.Count==0 && m.Notes=="" && m.Action==null && !m.Session.Completed && m.Session.AvailableEvidence.Count==3);
        });
    }
}
