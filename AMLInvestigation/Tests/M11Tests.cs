using System.Security.Cryptography;
using System.Text.Json;
using AmlTrainer.Core;
using AmlTrainer.Unity;

static class M11Tests
{
    sealed class Codec:IGameSaveCodec,ISaveSlotIndexCodec,IAppSettingsCodec
    {
        static readonly JsonSerializerOptions Options=new(){IncludeFields=true};
        public string Encode(GameSave value)=>JsonSerializer.Serialize(value,Options);
        public GameSave Decode(string value)=>JsonSerializer.Deserialize<GameSave>(value,Options);
        public string Encode(SaveSlotIndex value)=>JsonSerializer.Serialize(value,Options);
        SaveSlotIndex ISaveSlotIndexCodec.Decode(string value)=>JsonSerializer.Deserialize<SaveSlotIndex>(value,Options);
        public string Encode(AppSettings value)=>JsonSerializer.Serialize(value,Options);
        AppSettings IAppSettingsCodec.Decode(string value)=>JsonSerializer.Deserialize<AppSettings>(value,Options);
    }
    static void Require(bool value,string message="M11 expectation failed"){if(!value)throw new Exception(message);}
    static GameSave Draft(string code="M11-TEST",string title="Legacy title")
    {
        var m=new M2Investigation(M8Cases.Create("M6-L1"),code);m.Session.GameId=Guid.NewGuid().ToString("N");m.Notes="retained notes";
        return GameSave.Create(m,title);
    }
    static Dictionary<string,string> Hashes(string root)=>Directory.Exists(root)?Directory.GetFiles(root,"*",SearchOption.AllDirectories)
        .ToDictionary(f=>f,f=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(f)))):new();
    static void Same(Dictionary<string,string> before,string root)=>Require(before.OrderBy(p=>p.Key).SequenceEqual(Hashes(root).OrderBy(p=>p.Key)),"unexpected file write");
    static void Fixture(Action<string,GameSaveStore,SaveSlotIndexStore,ManualSlotService,Codec> action)
    {
        var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../Temp/M11-tests","core-"+Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(root);var codec=new Codec();var saves=new GameSaveStore(Path.Combine(root,"Saves"),codec);
        var index=new SaveSlotIndexStore(root,codec);action(root,saves,index,new ManualSlotService(saves,index,codec),codec);
    }
    public static void Run(Action<string,Action> check)
    {
        check("M11 controlled clock completes a delayed transition once at the boundary",()=>{
            var clock=new M11Timeline();var key=new object();float sample=-1;int completed=0;
            clock.Play(key,.24f,t=>sample=t,()=>completed++,.03f);clock.Tick(.02f);Require(sample==0&&completed==0);
            clock.Tick(.03f);Require(sample>0&&sample<1&&completed==0);clock.Tick(.23f);Require(sample==1&&completed==1&&clock.Count==0);
            clock.Tick(10);Require(completed==1);
        });
        check("M11 replacing or finishing transitions cannot leave overlapping tracks",()=>{
            var clock=new M11Timeline();var key=new object();int old=0,latest=0;float sample=0;
            clock.Play(key,.2f,_=>{},()=>old++);clock.Tick(.1f);clock.Play(key,.24f,t=>sample=t,()=>latest++);clock.FinishAll();
            Require(old==0&&latest==1&&sample==1&&clock.Count==0);clock.Play(key,0,t=>sample=t,()=>latest++);Require(sample==1&&latest==2&&clock.Count==0);
        });
        check("M11 completion callbacks may safely schedule the next stage on the same key",()=>{
            var clock=new M11Timeline();var key=new object();int completed=0;
            clock.Play(key,.2f,_=>{},()=>clock.Play(key,1.8f,_=>{},()=>completed++));clock.Tick(.2f);Require(clock.Count==1&&completed==0);
            clock.Tick(1.8f);Require(clock.Count==0&&completed==1);
        });
        check("M11 empty slots are eight positions and browsing writes nothing",()=>Fixture((root,saves,index,slots,codec)=>{
            var before=Hashes(root);var view=slots.Read("M11-TEST");Require(view.Entries.Count==8&&view.Count==0&&!view.Full&&view.Older.Count==0);
            Require(view.Entries[0].Label=="Autosave"&&view.Entries[7].Label=="Save 7");Same(before,root);
        }));
        check("M11 ten legacy saves remain readable with seven slots and three older saves",()=>Fixture((root,saves,index,slots,codec)=>{
            for(int i=0;i<10;i++)Require(saves.SaveManual(Draft(title:new string('X',64))),saves.LastError);
            var before=Hashes(root);var view=slots.Read("M11-TEST");Require(view.Full&&view.Count==7&&view.Older.Count==3);
            Require(view.Entries.Skip(1).Select(e=>e.Save.Id).Concat(view.Older.Select(s=>s.Id)).Distinct().Count()==10);
            Require(view.Entries.Skip(1).All(e=>e.Save.Name.Length==64));Same(before,root);
        }));
        check("M11 assignment ordering is deterministic and valid index slots stay fixed",()=>{
            var a=Draft();a.Id="11111111111111111111111111111111";a.UpdatedUtc="2026-11-01T00:00:00Z";
            var b=Draft();b.Id="22222222222222222222222222222222";b.UpdatedUtc=a.UpdatedUtc;
            var c=Draft();c.Id="33333333333333333333333333333333";c.UpdatedUtc="2026-11-02T00:00:00Z";
            var map=new SaveSlotIndex{Assignments=new(){new(){Slot=6,SaveId=a.Id},new(){Slot=6,SaveId=b.Id},new(){Slot=20,SaveId=c.Id},new(){Slot=3,SaveId="missing"}}};
            var view=SaveSlots.Build(new[]{b,c,a},map);Require(view.Entries[6].Save.Id==a.Id&&view.Entries[1].Save.Id==c.Id&&view.Entries[2].Save.Id==b.Id);
            var tied=SaveSlots.Build(new[]{b,a},null);Require(tied.Entries[1].Save.Id==a.Id);
        });
        check("M11 manual Save uses the smallest empty slot and preserves existing save bytes",()=>Fixture((root,saves,index,slots,codec)=>{
            var first=slots.Save(Draft());Require(first.Success&&first.Slot==1&&first.View.Entries[1].Save.Name=="Save 1");
            var before=Hashes(Path.Combine(root,"Saves"));var second=slots.Save(Draft());Require(second.Success&&second.Slot==2);
            Require(before.All(p=>Hashes(Path.Combine(root,"Saves"))[p.Key]==p.Value));Require(second.View.Count==2);
        }));
        check("M11 a full save request and cancellation write no files",()=>Fixture((root,saves,index,slots,codec)=>{
            for(int i=0;i<7;i++)Require(slots.Save(Draft()).Success);Require(saves.SaveAutosave(Draft()));
            var before=Hashes(root);var result=slots.Save(Draft());Require(!result.Success&&result.RequiresOverwrite&&result.View.Full&&result.View.Count==8);Same(before,root);
        }));
        check("M11 confirmed overwrite retains the selected ID and only changes that checkpoint",()=>Fixture((root,saves,index,slots,codec)=>{
            for(int i=0;i<7;i++)slots.Save(Draft());saves.SaveAutosave(Draft());var view=slots.Read("M11-TEST");
            string id=view.Entries[3].Save.Id;var before=Hashes(Path.Combine(root,"Saves"));var draft=Draft();draft.Progress.Draft.Notes="replacement";
            var result=slots.Save(draft,3);Require(result.Success&&result.View.Entries[3].Save.Id==id&&result.View.Entries[3].Save.Name=="Save 3");
            Require(result.View.Count==8&&result.View.Entries[3].Save.Progress.Draft.Notes=="replacement");
            var after=Hashes(Path.Combine(root,"Saves"));Require(after.Count==before.Count&&before.Where(p=>!Path.GetFileName(p.Key).StartsWith(id)).All(p=>after[p.Key]==p.Value));
        }));
        check("M11 overwrite rejects Autosave and out-of-range targets without writes",()=>Fixture((root,saves,index,slots,codec)=>{
            slots.Save(Draft());saves.SaveAutosave(Draft());var before=Hashes(root);
            Require(!slots.Save(Draft(),0).Success&&!slots.Save(Draft(),8).Success&&!saves.SaveManualAtId(Draft(),GameSaveStore.AutosaveId,true));Same(before,root);
        }));
        check("M11 a changed confirmation target cannot overwrite or delete an unseen checkpoint",()=>Fixture((root,saves,index,slots,codec)=>{
            for(int i=0;i<8;i++)saves.SaveManual(Draft());var shown=slots.Read("M11-TEST").Entries[3].Save;
            saves.Delete("M11-TEST",shown.Id);var before=Hashes(root);
            Require(!slots.Save(Draft(),3,expectedTarget:shown).Success);Same(before,root);
            var current=slots.Read("M11-TEST").Entries[3].Save;var revision=codec.Decode(codec.Encode(current));
            Require(saves.Rename("M11-TEST",current.Id,"Changed elsewhere"));before=Hashes(root);
            Require(!slots.Save(Draft(),3,expectedTarget:revision).Success);Require(!slots.Delete("M11-TEST",current.Id,expectedTarget:revision).Success);Same(before,root);
            Require(saves.SaveAutosave(Draft()));var shownAuto=slots.Read("M11-TEST").Entries[0].Save;
            Require(saves.SaveAutosave(Draft()));before=Hashes(root);
            Require(!slots.Delete("M11-TEST",GameSaveStore.AutosaveId,expectedTarget:shownAuto).Success);Same(before,root);
        }));
        check("M11 injected pre-publication failures preserve a recoverable checkpoint",()=>Fixture((root,saves,index,slots,codec)=>{
            slots.Save(Draft());string id=slots.Read("M11-TEST").Entries[1].Save.Id;
            foreach(string stage in new[]{"temp","backup"})
            {
                var replacement=Draft();replacement.Progress.Draft.Notes="must not publish";
                var result=slots.Save(replacement,1,s=>{if(s==stage)throw new IOException("injected "+stage);});
                Require(!result.Success&&result.Error.Contains("injected"));Require(slots.Read("M11-TEST").Entries[1].Save.Progress.Draft.Notes=="retained notes");
                string file=Directory.GetFiles(Path.Combine(root,"Saves"),id+".json",SearchOption.AllDirectories).Single();
                Require(File.Exists(file+".bak"));
            }
        }));
        check("M11 post-publication failure rescans disk and reports durable data separately",()=>Fixture((root,saves,index,slots,codec)=>{
            slots.Save(Draft());var draft=Draft();draft.Progress.Draft.Notes="published";
            var result=slots.Save(draft,1,s=>{if(s=="primary")throw new IOException("cleanup unavailable");});
            Require(result.Success&&result.Warning!=""&&result.View.Entries[1].Save.Progress.Draft.Notes=="published");
        }));
        check("M11 index write failure does not misreport a durable save as lost",()=>Fixture((root,saves,index,slots,codec)=>{
            File.WriteAllText(Path.Combine(root,"SaveSlots"),"blocked index directory");
            var result=slots.Save(Draft());Require(result.Success&&result.Warning!=""&&saves.List("M11-TEST").Count==1);
            Require(slots.Read("M11-TEST").Count==1);
        }));
        check("M11 index recovery stays read-only until an explicit operation",()=>Fixture((root,saves,index,slots,codec)=>{
            slots.Save(Draft());var file=index.PathFor("M11-TEST");File.WriteAllText(file,"{broken");var before=Hashes(root);
            Require(slots.Read("M11-TEST").Count==1&&slots.LastWarning!="");Same(before,root);
            Require(slots.Save(Draft()).Success);Require(index.Read("M11-TEST").Assignments.Count==2);
        }));
        check("M11 deleting a slot preserves other numbers and backfills from Older saves",()=>Fixture((root,saves,index,slots,codec)=>{
            for(int i=0;i<7;i++)slots.Save(Draft());for(int i=0;i<3;i++)saves.SaveManual(Draft(title:"Older "+i));
            var before=slots.Read("M11-TEST");string deleted=before.Entries[4].Save.Id;string expected=before.Older[0].Id;
            var result=slots.Delete("M11-TEST",deleted);Require(result.Success&&result.View.Full&&result.View.Older.Count==2&&result.View.Entries[4].Save.Id==expected);
            Require(before.Entries.Where(e=>e.Number>0&&e.Number!=4).All(e=>result.View.Entries[e.Number].Save.Id==e.Save.Id));
            Require(!saves.List("M11-TEST").Any(s=>s.Id==deleted));
        }));
        check("M11 M10-added and deleted saves reconcile without rewriting during browsing",()=>Fixture((root,saves,index,slots,codec)=>{
            for(int i=0;i<3;i++)slots.Save(Draft());var original=slots.Read("M11-TEST");saves.Delete("M11-TEST",original.Entries[2].Save.Id);
            var legacy=Draft(title:"Created in M10");saves.SaveManual(legacy);var before=Hashes(root);var view=slots.Read("M11-TEST");
            Require(view.Entries[2].Save.Id==legacy.Id&&view.Entries[1].Save.Id==original.Entries[1].Save.Id);Same(before,root);
        }));
        check("M11 index/settings are ignored by M10 enumeration and participants stay isolated",()=>Fixture((root,saves,index,slots,codec)=>{
            slots.Save(Draft());slots.Save(Draft("m11-test"));new AppSettingsStore(root,codec).Save(new(){ReduceMotion=true});
            Require(saves.List("M11-TEST").Count==1&&saves.LastError==""&&saves.List("m11-test").Count==1);
            Require(slots.Read("OTHER").Count==0&&index.PathFor("M11-TEST")!=index.PathFor("m11-test"));
        }));
        check("M11 settings missing/corrupt reads use defaults without writes",()=>Fixture((root,saves,index,slots,codec)=>{
            var store=new AppSettingsStore(root,codec);var before=Hashes(root);Require(!store.Read().ReduceMotion&&!store.Read().Fullscreen);Same(before,root);
            File.WriteAllText(Path.Combine(root,"settings.json"),"{broken");before=Hashes(root);Require(!store.Read().ReduceMotion);Same(before,root);
        }));
        check("M11 S1 settings persist across instances and screen flags have precedence",()=>Fixture((root,saves,index,slots,codec)=>{
            var store=new AppSettingsStore(root,codec);Require(store.Save(new(){ReduceMotion=true,Fullscreen=true}),store.LastError);
            var saved=new AppSettingsStore(root,codec).Read();Require(saved.ReduceMotion&&saved.Fullscreen);
            foreach(string flag in new[]{"-screen-width","-screen-height","-screen-fullscreen","-screen-width=1366"})Require(!AppSettings.ShouldApplyDisplay(new[]{"game.exe",flag}));
            Require(AppSettings.ShouldApplyDisplay(new[]{"game.exe","--m9-diagnostics"}));
        }));
    }
}
