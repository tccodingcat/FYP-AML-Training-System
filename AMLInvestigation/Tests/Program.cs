using AmlTrainer.Core;

int passed = 0, failed = 0;
void Check(string name, Action test) { try { test(); passed++; Console.WriteLine("PASS " + name); } catch(Exception e) { failed++; Console.WriteLine("FAIL " + name + ": " + e.Message); } }
void Equal<T>(T want, T got) { if(!Equals(want, got)) throw new Exception($"expected {want}, got {got}"); }
ScenarioDefinition Fixture() => new ScenarioDefinition {
    Id="fixture", Evidence=new() { new() { Id="profile" },new() { Id="ledger" },new() { Id="decor" }, new() { Id="reply",InitiallyAvailable=false } },
    Reasons=new() { new() {Id="mismatch"}, new() {Id="irrelevant"} },
    Rules=new() { new() {Id="R1", ReasonId="mismatch",Requires=new[]{"profile","ledger"},Evidence=new[]{"profile","ledger"},Explanation="Compare income with turnover."} },
    Policies=new() { new() {Accepted=new[]{Disposition.Escalate},Explanation="Internal review warranted."} }
};
InvestigationSession Session() => new() { AvailableEvidence=new(){"profile","ledger","decor"} };
DecisionSubmission Correct() => new() { Action=Disposition.Escalate, ReasonIds=new(){"mismatch"}, EvidenceIds=new(){"profile","ledger"},Pairs=new(){new("mismatch","profile"),new("mismatch","ledger")} };
Check("supported escalation earns 25/25/30/20", () => { var r=PolicyEngine.Evaluate(Fixture(),Session(),Correct()); Equal(25,r.EvidenceScore);Equal(25,r.ReasonScore);Equal(30,r.ActionScore);Equal(20,r.PairScore);Equal(100,r.Total); });
Check("wrong disposition loses 30",()=> { var d=Correct();d.Action=Disposition.Close;Equal(70,PolicyEngine.Evaluate(Fixture(),Session(),d).Total); });
Check("opening evidence earns no analysis credit",()=> { var s=Session();s.ViewedEvidence.AddRange(s.AvailableEvidence);Equal(30,PolicyEngine.Evaluate(Fixture(),s,new(){Action=Disposition.Escalate}).Total); });
Check("duplicate choices cannot increase score",()=> { var d=Correct();d.EvidenceIds.Add("profile");d.ReasonIds.Add("mismatch");d.Pairs.Add(new("mismatch","profile"));Equal(100,PolicyEngine.Evaluate(Fixture(),Session(),d).Total); });
Check("irrelevant evidence and reasons penalized",()=> { var d=Correct();d.EvidenceIds.Add("decor");d.ReasonIds.Add("irrelevant");d.Pairs.Add(new("irrelevant","decor"));Equal(80,PolicyEngine.Evaluate(Fixture(),Session(),d).Total); });
Check("unrevealed rule not required",()=> { var f=Fixture();f.Rules.Add(new(){Id="hidden",ReasonId="irrelevant",Requires=new[]{"reply"},Evidence=new[]{"reply"}});Equal(100,PolicyEngine.Evaluate(f,Session(),Correct()).Total); });
Check("unavailable evidence cannot support pairing",()=> { var d=Correct();d.EvidenceIds.Add("reply");d.Pairs.Add(new("mismatch","reply"));Equal(90,PolicyEngine.Evaluate(Fixture(),Session(),d).Total); });
Check("unselected evidence pair receives no credit",()=> { var d=Correct();d.EvidenceIds.Clear();Equal(55,PolicyEngine.Evaluate(Fixture(),Session(),d).Total); });
Check("determinism",()=> { var a=PolicyEngine.Evaluate(Fixture(),Session(),Correct());var b=PolicyEngine.Evaluate(Fixture(),Session(),Correct());Equal(a.Total,b.Total);Equal(string.Join("|",a.Feedback),string.Join("|",b.Feedback)); });
Check("request reveals once without completing attempt",()=> { var f=Fixture();f.Requests.Add(new(){Id="bank",Reveals=new[]{"reply"},Reply="Provided"});var c=new SessionController(f,"P001");var d=new DecisionSubmission{Action=Disposition.RequestInformation,RequestId="bank"};Equal(true,c.Request(d));Equal(true,c.Session.AvailableEvidence.Contains("reply"));Equal(false,c.Request(d));Equal(false,c.Session.Completed);Equal(1,c.Session.Requested.Count); });
Check("unavailable evidence cannot be viewed",()=> { var c=new SessionController(Fixture(),"P001");Equal(false,c.View("reply"));Equal(true,c.View("profile"));Equal(false,c.View("profile"));Equal(1,c.Session.ViewedEvidence.Count); });
Check("submit once and preserve original submission snapshot",()=> { var c=new SessionController(Fixture(),"P001");var d=Correct();var first=c.Submit(d);d.ReasonIds.Clear();Equal(1,c.Session.Submission.ReasonIds.Count);Equal(100,first.Total);Equal(first,c.Submit(new(){Action=Disposition.Close}));Equal(true,c.Session.Completed);Equal(false,c.View("ledger")); });
Check("replay has a new id and clean state without changing scenario",()=> { var f=Fixture();var a=new SessionController(f,"P001");a.View("profile");var b=new SessionController(f,"P001");Equal(0,b.Session.ViewedEvidence.Count);Equal(false,a.Session.AttemptId==b.Session.AttemptId);Equal(false,f.Evidence.Last().InitiallyAvailable); });
Check("feedback acknowledgement requires completed attempt",()=> { var c=new SessionController(Fixture(),"P001");c.ViewFeedback();Equal(false,c.Session.FeedbackViewed);c.Submit(Correct());c.ViewFeedback();Equal(true,c.Session.FeedbackViewed); });
Check("revealed material changes action policy",()=> { var f=Fixture();f.Policies[0].Accepted=new[]{Disposition.RequestInformation};f.Policies.Add(new(){Requires=new[]{"reply"},Accepted=new[]{Disposition.Close}});var s=Session();var d=Correct();d.Action=Disposition.Close;Equal(0,PolicyEngine.Evaluate(f,s,d).ActionScore);s.AvailableEvidence.Add("reply");Equal(30,PolicyEngine.Evaluate(f,s,d).ActionScore); });
Check("catalog has two levels and two explicitly synthetic practices",()=> { var all=ScenarioCatalog.CreateAll();Equal(4,all.Count);Equal(2,all.Count(s=>s.IsPractice));Equal(15,all.Single(s=>s.Id=="L1").Transactions.Count);Equal(6,all.Single(s=>s.Id=="L1").Evidence.Count);Equal(5,all.Single(s=>s.Id=="L2").Accounts.Count);Equal(30,all.Single(s=>s.Id=="L2").Transactions.Count);Equal(10,all.Single(s=>s.Id=="L2").Evidence.Count); });
Check("network routes resolve to known accounts and evidence IDs are unique",()=> { var all=ScenarioCatalog.CreateAll();Equal(4,all.Count);foreach(var s in all){Equal(s.Evidence.Count,s.Evidence.Select(e=>e.Id).Distinct().Count());foreach(var r in s.Rules)foreach(var e in r.Evidence) Equal(true,s.Evidence.Any(x=>x.Id==e));if(s.IsNetwork)foreach(var t in s.Transactions){Equal(true,s.Accounts.Any(a=>a.Id==t.From));Equal(true,s.Accounts.Any(a=>a.Id==t.To));}} });
Check("practice policies cover legitimate close and targeted inquiry",()=> { var all=ScenarioCatalog.CreateAll();var a=all.Single(s=>s.Id=="P-CLOSE");var b=all.Single(s=>s.Id=="P-REQUEST");Equal(30,PolicyEngine.Evaluate(a,new SessionController(a,"P1").Session,new(){Action=Disposition.Close}).ActionScore);var c=new SessionController(b,"P1");Equal(30,PolicyEngine.Evaluate(b,c.Session,new(){Action=Disposition.RequestInformation,RequestId="invoice"}).ActionScore);c.Request(new(){Action=Disposition.RequestInformation,RequestId="invoice"});Equal(30,PolicyEngine.Evaluate(b,c.Session,new(){Action=Disposition.Close}).ActionScore); });
Check("irrelevant request does not earn correct action points",()=> {var s=ScenarioCatalog.CreateAll().Single(s=>s.Id=="P-REQUEST");Equal(0,PolicyEngine.Evaluate(s,new SessionController(s,"P1").Session,new(){Action=Disposition.RequestInformation,RequestId="address"}).ActionScore);});
Check("main-level targeted requests receive formative action credit",()=> {var all=ScenarioCatalog.CreateAll();foreach(var item in new[]{("L1","support"),("L2","contracts")}){var s=all.Single(x=>x.Id==item.Item1);var c=new SessionController(s,"P1");Equal(30,PolicyEngine.Evaluate(s,c.Session,new(){Action=Disposition.RequestInformation,RequestId=item.Item2}).ActionScore);}var l1=all.Single(x=>x.Id=="L1");Equal(0,PolicyEngine.Evaluate(l1,new SessionController(l1,"P1").Session,new(){Action=Disposition.RequestInformation,RequestId="occupation"}).ActionScore);});
string Temp(){var path=Path.Combine(Path.GetTempPath(),"aml-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(path);return path;}
Check("completed record survives restart and retries without duplicates",()=> {var path=Temp();var c=new SessionController(Fixture(),"P001");c.Submit(Correct());c.ViewFeedback();var store=new LocalStorage(path,new JsonCodec());if(!store.Save(c.Session))throw new Exception("First save: "+store.LastError);if(!store.Save(c.Session))throw new Exception("Second save: "+store.LastError);var read=new LocalStorage(path,new JsonCodec());read.Load();Equal(1,read.Records.Count);Equal(100,read.Records[0].Result.Total);Equal(1,read.Records[0].Submission.ReasonIds.Count); });
Check("save failure retains memory and clear error without durable unlock",()=> {var path=Temp();var bad=Path.Combine(path,"not-a-directory");File.WriteAllText(bad,"block");var store=new LocalStorage(bad,new JsonCodec());var f=Fixture();f.Id="L1";var c=new SessionController(f,"P001");c.Submit(Correct());c.ViewFeedback();Equal(false,store.Save(c.Session));Equal(1,store.Records.Count);Equal(false,string.IsNullOrWhiteSpace(store.LastError));Equal(false,store.IsLevel2Unlocked("P001"));});
Check("corrupt record is skipped without deleting valid records",()=> {var path=Temp();var c=new SessionController(Fixture(),"P001");c.Submit(Correct());var seed=new LocalStorage(path,new JsonCodec());seed.Save(c.Session);File.WriteAllText(Path.Combine(path,"corrupt.json"),"{broken");var store=new LocalStorage(path,new JsonCodec());store.Load();Equal(1,store.Records.Count);Equal(false,string.IsNullOrWhiteSpace(store.LastError));});
Check("corrupt primary recovers a valid backup",()=> {var path=Temp();var c=new SessionController(Fixture(),"P001");c.Submit(Correct());var seed=new LocalStorage(path,new JsonCodec());seed.Save(c.Session);seed.Save(c.Session);File.WriteAllText(Path.Combine(path,c.Session.AttemptId+".json"),"{broken");var read=new LocalStorage(path,new JsonCodec());read.Load();Equal(1,read.Records.Count);Equal(100,read.Records[0].Result.Total);Equal(true,read.LastError.Contains("backup"));});
Check("unlock requires durable main level feedback for matching participant",()=> {var path=Temp();var f=Fixture();f.Id="L1";var c=new SessionController(f,"P002");c.Submit(Correct());var store=new LocalStorage(path,new JsonCodec());store.Save(c.Session);Equal(false,store.IsLevel2Unlocked("P002"));c.ViewFeedback();store.Save(c.Session);Equal(true,store.IsLevel2Unlocked("P002"));Equal(false,store.IsLevel2Unlocked("P003"));});
Check("CSV includes score components and escapes notes safely",()=> {var store=new LocalStorage(Temp(),new JsonCodec());var c=new SessionController(Fixture(),"P001");var d=Correct();d.Notes="=SUM(1,2)";c.Submit(d);store.Save(c.Session);var csv=store.ExportCsv();Equal(true,csv.Contains("EvidenceScore"));Equal(true,csv.Contains("' =SUM")==false && csv.Contains("'=SUM(1,2)")); });
M6FeedbackTests.Run(Check);
M8Tests.Run(Check);
M9Tests.Run(Check);
M11Tests.Run(Check);
M12FocusTests.Run(Check);
Check("amount range accepts blank endpoints, grouping and cents",()=>{
    Equal(true,LedgerAmountRange.TryParse("", "", out var min,out var max,out _));Equal(0d,min);Equal(false,max.HasValue);
    Equal(true,LedgerAmountRange.TryParse("39,000", "40000.00", out min,out max,out _));Equal(39000d,min);Equal(40000d,max.Value);
    Equal(true,LedgerAmountRange.TryParse("64.50", "64.50", out min,out max,out _));Equal(64.5d,min);Equal(64.5d,max.Value);
});
Check("amount range rejects reversed, negative, nonnumeric and nonfinite amounts",()=>{
    foreach(var range in new[]{("40000","39000"),("-1",""),("abc",""),("NaN",""),("","Infinity"),("0.001","")})
        Equal(false,LedgerAmountRange.TryParse(range.Item1,range.Item2,out _,out _,out _));
});
Check("ledger applies inclusive upper and lower bounds with other filters",()=>{
    var scenario=M6Cases.Main();
    Equal(14,M3Ledger.Filter(scenario,LedgerDirection.All,"",39000,40000).Count);
    Equal(7,M3Ledger.Filter(scenario,LedgerDirection.Incoming,"FPS",39000,40000).Count);
    Equal(1,M3Ledger.Filter(scenario,LedgerDirection.All,"Refund",64.5,64.5).Count);
    Equal(0,M3Ledger.Filter(scenario,LedgerDirection.All,"",1,2).Count);
});
Check("sequential unlock excludes failed save and survives successful retry and reload",()=>{
    var path=Temp();var blocked=Path.Combine(path,"Attempts");File.WriteAllText(blocked,"fixture");
    var store=new LocalStorage(blocked,new JsonCodec());var controller=new SessionController(M6Cases.Main(),"M7-USER");
    controller.Submit(new(){Action=Disposition.Escalate});
    Equal(false,store.Save(controller.Session));Equal(false,store.HasSavedCompletion("M7-USER","M6-L1"));
    File.Delete(blocked);Equal(true,store.Save(controller.Session));Equal(true,store.HasSavedCompletion("M7-USER","M6-L1"));
    Equal(false,store.HasSavedCompletion("OTHER","M6-L1"));Equal(false,store.HasSavedCompletion("M7-USER","P-CLOSE"));
    var loaded=new LocalStorage(blocked,new JsonCodec());loaded.Load();Equal(true,loaded.HasSavedCompletion("M7-USER","M6-L1"));
});
M2Tests.Run(Check);
Check("M3 ledger reconciles all receipts, onward payments and payroll",()=>{
    var s=M3Ledger.CreateScenario();
    var incoming=M3Ledger.Filter(s,LedgerDirection.Incoming,"",0);
    var outgoing=M3Ledger.Filter(s,LedgerDirection.Outgoing,"",0);
    Equal(35,incoming.Count+outgoing.Count);
    Equal(35,s.Transactions.Select(t=>t.Id).Distinct().Count());
    Equal(304260d,incoming.Sum(t=>t.Amount));
    Equal(279934.50d,Math.Round(outgoing.Sum(t=>t.Amount),2));
    Equal("B20",incoming.Last().Id);
    Equal(280000d,incoming.Where(t=>t.Id.StartsWith("T") && t.Id!="T15").Sum(t=>t.Amount));
    Equal(273000d,outgoing.Where(t=>t.Id.StartsWith("T")).Sum(t=>t.Amount));
    Equal(64.50d,M3Ledger.Filter(s,LedgerDirection.Incoming,"Refund",0).Single().Amount);
    Equal(7,M3Ledger.Filter(s,LedgerDirection.Incoming,"FPS",40000).Count);
    Equal(4,M3Ledger.Filter(s,LedgerDirection.Outgoing,"ATM",39000).Count);
    Equal(0,M3Ledger.Filter(s,LedgerDirection.Outgoing,"FPS",0).Count);
});
Check("M3 either request order yields two distinct replies and one unlocked record",()=>{
    foreach(var order in new[]{new[]{"support","occupation"},new[]{"occupation","support"}}){
        var m=new M2Investigation(M3Ledger.CreateScenario(),"M3-DEMO");
        Equal(5,m.Session.AvailableEvidence.Count);
        foreach(var id in order){
            Equal(true,m.TryRequest(id,out var response));
            Equal(true,response.Length>0);
            Equal(false,m.TryRequest(id,out _));
        }
        Equal(6,m.Session.AvailableEvidence.Count);
        Equal(2,m.Session.RequestRecords.Count);
        Equal(false,m.Session.Completed);
        Equal(30,m.Session.RequestRecords.Single(r=>r.Decision.RequestId=="support").Evaluation.ActionScore);
        Equal(0,m.Session.RequestRecords.Single(r=>r.Decision.RequestId=="occupation").Evaluation.ActionScore);
    }
});
Check("M3 direct referral can earn full credit without requesting hidden evidence",()=>{
    var m=new M2Investigation(M3Ledger.CreateScenario(),"M3-DEMO");
    foreach(var id in new[]{"L1-E1","L1-E2","L1-E3"})m.ToggleLink("profile",id);
    m.ToggleLink("rapid","L1-E2");
    m.ToggleLink("unsupported","L1-E4");
    m.ChooseAction(Disposition.Escalate);
    Equal(true,m.TrySubmit(out _));
    Equal(100,m.Session.Result.Total);
    Equal(false,m.TryRequest("occupation",out _));
});
Console.WriteLine($"RESULT {passed} passed; {failed} failed");
return failed == 0 ? 0 : 1;

class JsonCodec : IRecordCodec
{
    static readonly System.Text.Json.JsonSerializerOptions Options=new(){IncludeFields=true};
    public string Encode(InvestigationSession v)=>System.Text.Json.JsonSerializer.Serialize(v,Options);
    public InvestigationSession Decode(string v)=>System.Text.Json.JsonSerializer.Deserialize<InvestigationSession>(v,Options);
}
