using AmlTrainer.Core;

static class M8Tests
{
    public static void Run(Action<string,Action> check)
    {
        void Expect(bool value){if(!value)throw new Exception("M8 expectation failed");}
        M2Investigation Supported()
        {
            var m=new M2Investigation(M8Cases.Create("M6-L1"),"M8-TEST");
            foreach(var id in new[]{"L1-E1","L1-E2","L1-E3"})m.ToggleLink("profile",id);
            m.ToggleLink("rapid","L1-E2");m.ToggleLink("unsupported","L1-E4");
            m.ChooseAction(Disposition.Escalate);return m;
        }
        int Points(M2Investigation m)=>PolicyEngine.Evaluate(m.Scenario,m.Session,m.Snapshot()).PairScore;
        check("M8 pinning alone earns no transaction points and preserves all pinned rows",()=>{
            var m=Supported();Expect(m.PinTransactions(new[]{"T01","T02","T03","T01"}));
            Expect(m.PinnedTransactions.Count==3 && Points(m)==12 && m.Snapshot().TransactionLinks.Count==0);
            Expect(!m.PinTransactions(new[]{"invented"}));
        });
        check("M8 correct transaction-reason links earn the existing eight points",()=>{
            var m=Supported();m.PinTransactions(new[]{"T01","T02"});
            m.ToggleTransactionLink("profile","T01");Expect(Points(m)==16);
            m.ToggleTransactionLink("rapid","T01");Expect(Points(m)==16);
            m.ToggleTransactionLink("rapid","T02");Expect(Points(m)==20);
            Expect(m.TrySubmit(out _) && m.Session.Result.Total==100);
        });
        check("M8 wrong direction pair and wrong reason do not earn transaction credit",()=>{
            var m=Supported();m.PinTransactions(new[]{"T01","T04","B02"});
            m.ToggleTransactionLink("rapid","T01");m.ToggleTransactionLink("rapid","T04");
            Expect(Points(m)==12);
            m.ToggleTransactionLink("profile","T01");Expect(Points(m)==16);
            m.ToggleTransactionLink("unsupported","B02");Expect(Points(m)==14);
            Expect(!m.ToggleTransactionLink("rapid","B03"));
        });
        check("M8 selecting every transaction cannot maximize transaction marks",()=>{
            var m=Supported();m.PinTransactions(m.Scenario.Transactions.Select(t=>t.Id));
            foreach(var id in m.PinnedTransactions){m.ToggleTransactionLink("profile",id);m.ToggleTransactionLink("rapid",id);}
            Expect(Points(m)==12);
        });
        check("M8 ordinary salary alone does not establish profile inconsistency",()=>{
            var m=Supported();m.PinTransactions(new[]{"B01"});m.ToggleTransactionLink("profile","B01");Expect(Points(m)==12);
        });
        check("M8 unpin removes links, deselection clears reason links and replay clears pins",()=>{
            var m=Supported();m.PinTransactions(new[]{"T01","T02"});m.ToggleTransactionLink("rapid","T01");m.ToggleTransactionLink("rapid","T02");
            m.RemovePinned(new[]{"T02"});Expect(!m.HasTransactionLink("rapid","T02") && m.CitedOutflow=="");
            m.ToggleReason("rapid");Expect(!m.HasTransactionLink("rapid","T01"));
            m.Restart();Expect(m.PinnedTransactions.Count==0 && m.Snapshot().TransactionLinks.Count==0);
        });
        check("M8 submission snapshots pins and links without retaining mutable references",()=>{
            var m=Supported();m.PinTransactions(new[]{"T01","T02"});m.ToggleTransactionLink("rapid","T01");
            var d=m.Snapshot();m.Controller.Submit(d);d.PinnedTransactionIds.Clear();d.TransactionLinks[0].TransactionId="changed";
            Expect(m.Session.Submission.PinnedTransactionIds.Count==2 && m.Session.Submission.TransactionLinks[0].TransactionId=="T01");
            Expect(!m.PinTransactions(new[]{"T03"}));
        });
        check("M8 duplicate links cannot inflate marks and forged unpinned links are penalized",()=>{
            var m=Supported();m.PinTransactions(new[]{"T01","T02"});m.ToggleTransactionLink("profile","T01");
            var d=m.Snapshot();d.TransactionLinks.Add(new("profile","T01"));
            Expect(PolicyEngine.Evaluate(m.Scenario,m.Session,d).PairScore==16);
            d.TransactionLinks.Add(new("rapid","T03"));Expect(PolicyEngine.Evaluate(m.Scenario,m.Session,d).PairScore==14);
        });
    }
}
