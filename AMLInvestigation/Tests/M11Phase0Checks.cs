using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using AmlTrainer.Core;

var project=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../.."));
var root=Path.Combine(project,"Temp","M11-tests","phase0-compat-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
var json=new JsonSerializerOptions{IncludeFields=true};
void Require(bool value,string message){if(!value)throw new Exception(message);}
string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
var saves=new GameSaveStore(Path.Combine(root,"Saves"),new SaveCodec());
var draft=new M2Investigation(M8Cases.Create("M6-L1"),"PHASE0");draft.Session.GameId=Guid.NewGuid().ToString("N");draft.Notes="legacy custom title fixture";
var save=GameSave.Create(draft,new string('T',64));Require(saves.SaveManual(save),saves.LastError);
Directory.CreateDirectory(Path.Combine(root,"Attempts"));
var controller=new SessionController(M6Cases.Main(),"PHASE0");controller.Submit(new DecisionSubmission{Action=Disposition.Escalate});
controller.Session.Result.Total=73;controller.Session.Result.EvidenceScore=11;controller.Session.ScenarioVersion="M6.0";controller.Session.RuleVersion="M6.0";
var legacy=JsonNode.Parse(JsonSerializer.Serialize(controller.Session,json)).AsObject();legacy.Remove("GameId");
var decision=legacy["Submission"].AsObject();decision.Remove("PinnedTransactionIds");decision.Remove("TransactionLinks");
string recordPath=Path.Combine(root,"Attempts",controller.Session.AttemptId+".json");File.WriteAllText(recordPath,legacy.ToJsonString());
var before=Directory.GetFiles(root,"*",SearchOption.AllDirectories).ToDictionary(p=>p,Hash);
Require(saves.List("PHASE0").Single().Name.Length==64,"custom-title legacy save unavailable");
var records=new LocalStorage(Path.Combine(root,"Attempts"),new RecordCodec());records.Load();
Require(records.Records.Count==1 && string.IsNullOrEmpty(records.Records[0].GameId),"earlier GameId-free record rejected");
Require(records.Records[0].Result.Total==73 && records.Records[0].RuleVersion=="M6.0","legacy marks or version recomputed");
Require(before.All(pair=>Hash(pair.Key)==pair.Value),"healthy read changed bytes");
Console.WriteLine("PASS Phase 0 healthy saves/earlier records remain byte-identical; historical marks/version retained");
Directory.CreateDirectory(Path.Combine(root,"SaveSlots"));File.WriteAllText(Path.Combine(root,"SaveSlots","p-504841534530.json"),"{\"Format\":1,\"Assignments\":[]}");
File.WriteAllText(Path.Combine(root,"settings.json"),"{\"Format\":1,\"ReduceMotion\":true}");
Require(saves.List("PHASE0").Count==1 && saves.LastError=="","M10-style List sees sidecar/settings files");
Console.WriteLine("PASS Phase 0 sibling index and settings remain invisible to M10-style save enumeration");
string primary=Directory.GetFiles(Path.Combine(root,"Saves"),save.Id+".json",SearchOption.AllDirectories).Single();
File.WriteAllText(primary,"{broken");Require(saves.List("PHASE0").Count==1 && saves.LastError.Contains("backup"),"save backup recovery failed");
Require(Hash(primary)==Hash(primary+".bak"),"save primary not restored from backup");
File.Copy(recordPath,recordPath+".bak");File.WriteAllText(recordPath,"{broken");
var recovered=new LocalStorage(Path.Combine(root,"Attempts"),new RecordCodec());recovered.Load();
Require(recovered.Records.Single().Result.Total==73 && recovered.LastError.Contains("Recovered"),"existing record backup recovery failed");
Console.WriteLine("PASS Phase 0 existing save and assessment recovery verified independently of healthy-read assertions");
Console.WriteLine("Fixture: "+root);

sealed class SaveCodec:IGameSaveCodec
{
    static readonly JsonSerializerOptions Options=new(){IncludeFields=true};
    public string Encode(GameSave value)=>JsonSerializer.Serialize(value,Options);
    public GameSave Decode(string value)=>JsonSerializer.Deserialize<GameSave>(value,Options);
}
sealed class RecordCodec:IRecordCodec
{
    static readonly JsonSerializerOptions Options=new(){IncludeFields=true};
    public string Encode(InvestigationSession value)=>JsonSerializer.Serialize(value,Options);
    public InvestigationSession Decode(string value)=>JsonSerializer.Deserialize<InvestigationSession>(value,Options);
}
