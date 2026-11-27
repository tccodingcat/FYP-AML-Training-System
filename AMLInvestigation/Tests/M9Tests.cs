using System.Text.Json;
using AmlTrainer.Core;

static class M9Tests
{
    sealed class Codec : IGameSaveCodec
    {
        static readonly JsonSerializerOptions Options=new(){IncludeFields=true};
        public string Encode(GameSave value)=>JsonSerializer.Serialize(value,Options);
        public GameSave Decode(string json)=>JsonSerializer.Deserialize<GameSave>(json,Options);
    }
    static void Assert(bool condition,string text){if(!condition)throw new Exception(text);}
    static M2Investigation Draft()
    {
        var m=new M2Investigation(M8Cases.Create("M6-L1"),"SAVE-TEST");
        m.Session.GameId=Guid.NewGuid().ToString("N");m.Notes="before";
        m.TryRequest("support",out _);m.PinTransactions(new[]{"T01","T02"});
        m.ToggleTransactionLink("rapid","T01");m.ToggleTransactionLink("rapid","T02");
        m.ToggleLink("profile","L1-E1");return m;
    }
    public static void Run(Action<string,Action> check)
    {
        check("M9 resume preserves draft, request history and absent action",()=>{
            var m=Draft();var save=m.CaptureProgress();m.Notes="after";m.RemovePinned(new[]{"T01"});
            var r=M2Investigation.Resume(M8Cases.Create("M6-L1"),save);
            Assert(r.Session.AttemptId==m.Session.AttemptId && r.Session.GameId==m.Session.GameId,"identity changed");
            Assert(r.Notes=="before" && r.Action==null,"draft/action lost");
            Assert(r.PinnedTransactions.Count==2 && r.HasTransactionLink("rapid","T01") && r.HasLink("profile","L1-E1"),"links lost");
            Assert(r.Session.RequestRecords.Count==1 && r.Session.Requested.Contains("support"),"request replay/loss");
            r.Notes="resumed";r.Session.RequestRecords[0].Decision.Notes="changed";
            Assert(save.Session.RequestRecords[0].Decision.Notes!="changed" && save.Draft.Notes=="before","aliased snapshot");
        });
        check("M9 autosave overwrites one file while manual saves remain independent",()=>WithStore((store,root)=>{
            var m=Draft();var a=GameSave.Create(m,"first");Assert(store.SaveAutosave(a),store.LastError);
            Assert(store.SaveManual(GameSave.Create(m,"manual one")),store.LastError);
            m.Notes="latest";Assert(store.SaveAutosave(GameSave.Create(m,"latest")),store.LastError);
            Assert(store.SaveManual(GameSave.Create(m,"manual two")),store.LastError);
            var list=store.List("SAVE-TEST");Assert(list.Count==3,"autosave created extra entries");
            Assert(list.Single(x=>x.Id==GameSaveStore.AutosaveId).Progress.Draft.Notes=="latest","not latest");
            Assert(list.Single(x=>x.Name=="manual one").Progress.Draft.Notes=="before","manual overwritten");
            Assert(store.List("OTHER").Count==0,"cross participant leak");
            Assert(Directory.GetFiles(root,"autosave.json",SearchOption.AllDirectories).Length==1,"multiple auto files");
        }));
        check("M9 corrupted primary recovers last valid backup",()=>WithStore((store,root)=>{
            var a=GameSave.Create(Draft(),"one");store.SaveAutosave(a);a.Progress.Draft.Notes="two";store.SaveAutosave(a);
            File.WriteAllText(store.AutosavePath("SAVE-TEST"),"broken");
            var loaded=store.List("SAVE-TEST").Single();Assert(loaded.Progress.Draft.Notes=="before","backup not recovered");
            Assert(store.LastError.Contains("backup"),"no recovery notice");
            loaded.Progress.Draft.Notes="three";Assert(store.SaveAutosave(loaded),store.LastError);
            File.WriteAllText(store.AutosavePath("SAVE-TEST"),"broken again");
            Assert(store.List("SAVE-TEST").Count==1,"next save poisoned backup");
        }));
        check("M9 invalid paths, versions and write failures are explicit",()=>WithStore((store,root)=>{
            Assert(store.List("../escape").Count==0 && store.LastError!="","unsafe participant accepted");
            var m=Draft();var p=m.CaptureProgress();p.Session.ScenarioVersion="future";
            bool rejected=false;try{M2Investigation.Resume(m.Scenario,p);}catch(ArgumentException){rejected=true;}
            Assert(rejected,"version mismatch silently loaded");
            Directory.CreateDirectory(root);var blocked=Path.Combine(root,"blocked");File.WriteAllText(blocked,"fixture");
            var bad=new GameSaveStore(blocked,new Codec());Assert(!bad.SaveAutosave(GameSave.Create(m,"bad")) && bad.LastError!="","write failure hidden");
        }));
        check("M9 manual snapshots cannot overwrite final records on resume",()=>{
            var m=Draft();var p=m.CaptureProgress();m.ChooseAction(Disposition.Escalate);Assert(m.TrySubmit(out _),"submit");
            var r=M2Investigation.Resume(m.Scenario,p,m.Session);
            Assert(r.Session.Completed && r.Session.Result.Total==m.Session.Result.Total && !r.TrySubmit(out _),"completed snapshot became editable");
        });
        check("M9 completion clears only its own autosave and retains manual slots",()=>WithStore((store,root)=>{
            var m=Draft();store.SaveAutosave(GameSave.Create(m,"auto"));store.SaveManual(GameSave.Create(m,"manual"));
            Assert(store.ClearAutosave("SAVE-TEST",Guid.NewGuid().ToString("N")) && store.List("SAVE-TEST").Count==2,"deleted another attempt");
            Assert(store.ClearAutosave("SAVE-TEST",m.Session.AttemptId) && store.List("SAVE-TEST").Count==1,"autosave not cleared");
            Assert(!File.Exists(store.AutosavePath("SAVE-TEST")+".bak"),"backup could resurrect completed auto");
        }));
        check("M9 forged references are rejected before changing a live investigation",()=>{
            var m=Draft();var save=m.CaptureProgress();save.Draft.TransactionLinks.Add(new("rapid","unknown-row"));
            bool rejected=false;try{M2Investigation.Resume(m.Scenario,save);}catch(ArgumentException){rejected=true;}
            Assert(rejected && m.PinnedTransactions.Count==2 && m.Notes=="before","invalid save affected live state");
        });
        check("M9 participant codes differing only in case have independent autosaves",()=>WithStore((store,root)=>{
            var upper=Draft();var lower=Draft();lower.Session.ParticipantCode="save-test";
            Assert(store.SaveAutosave(GameSave.Create(upper,"upper")),store.LastError);
            Assert(store.SaveAutosave(GameSave.Create(lower,"lower")),store.LastError);
            Assert(store.List("SAVE-TEST").Single().Name=="upper" && store.List("save-test").Single().Name=="lower","case-insensitive folders mixed players");
        }));
        check("M10 rename updates the same save without changing progress or ordering",()=>WithStore((store,root)=>{
            var manual=GameSave.Create(Draft(),"old name");store.SaveManual(manual);store.SaveAutosave(GameSave.Create(Draft(),"auto"));
            Assert(store.Rename("SAVE-TEST",manual.Id,"  Renamed checkpoint  "),store.LastError);
            var fresh=new GameSaveStore(root,new Codec()).List("SAVE-TEST");var renamed=fresh.Single(s=>s.Id==manual.Id);
            Assert(fresh.Count==2 && renamed.Name=="Renamed checkpoint" && renamed.UpdatedUtc==manual.UpdatedUtc,"new slot or changed time");
            Assert(renamed.Progress.Draft.Notes==manual.Progress.Draft.Notes && renamed.Progress.Session.AttemptId==manual.Progress.Session.AttemptId,"progress changed");
            Assert(store.Rename("SAVE-TEST",GameSaveStore.AutosaveId,"My autosave") && store.List("SAVE-TEST")[0].Name=="My autosave","auto rename failed");
        }));
        check("M10 invalid or failed rename preserves the original save",()=>WithStore((store,root)=>{
            var manual=GameSave.Create(Draft(),"original");store.SaveManual(manual);
            foreach(var bad in new[]{"", "   ",new string('x',65),"one\ntwo"})
                Assert(!store.Rename("SAVE-TEST",manual.Id,bad),"invalid name accepted");
            Assert(!store.Rename("../bad",manual.Id,"safe") && !store.Rename("SAVE-TEST","../bad","safe"),"unsafe path accepted");
            string file=Directory.GetFiles(root,manual.Id+".json",SearchOption.AllDirectories).Single();
            Directory.CreateDirectory(file+".tmp");Assert(!store.Rename("SAVE-TEST",manual.Id,"new name"),"blocked write succeeded");
            Assert(store.List("SAVE-TEST").Single().Name=="original","failed rename changed original");
        }));
        check("M10 deleting a save removes its backup without touching other slots",()=>WithStore((store,root)=>{
            var manual=GameSave.Create(Draft(),"delete me");store.SaveManual(manual);store.SaveManual(GameSave.Create(Draft(),"keep me"));store.SaveAutosave(GameSave.Create(Draft(),"auto"));
            Assert(!store.Delete("OTHER",manual.Id),"deleted another participant's save");
            Assert(store.Delete("SAVE-TEST",manual.Id),store.LastError);
            Assert(new GameSaveStore(root,new Codec()).List("SAVE-TEST").Count==2,"save resurrected or other entries removed");
            Assert(!Directory.GetFiles(root,manual.Id+".*",SearchOption.AllDirectories).Any(),"recovery files remain");
            Assert(store.Delete("SAVE-TEST",GameSaveStore.AutosaveId) && store.List("SAVE-TEST").Single().Name=="keep me","auto delete affected manual");
            Assert(!store.Delete("SAVE-TEST","../escape"),"unsafe delete accepted");
        }));
    }
    static void WithStore(Action<GameSaveStore,string> run)
    {
        string root=Path.Combine(Path.GetTempPath(),"aml-m9-"+Guid.NewGuid().ToString("N"));
        try{run(new GameSaveStore(root,new Codec()),root);}finally{if(Directory.Exists(root))Directory.Delete(root,true);}
    }
}
