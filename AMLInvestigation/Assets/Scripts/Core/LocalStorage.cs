using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
namespace AmlTrainer.Core
{
    public interface IRecordCodec { string Encode(InvestigationSession value); InvestigationSession Decode(string json); }
    public sealed class LocalStorage
    {
        public string LastError {get;private set;} = "";
        public List<InvestigationSession> Records {get;} = new List<InvestigationSession>();
        readonly string root; readonly IRecordCodec codec; readonly HashSet<string> persisted=new HashSet<string>();
        public LocalStorage(string root,IRecordCodec codec) { this.root=root;this.codec=codec; }
        public bool Save(InvestigationSession record)
        {
            if(persisted.Contains(record.AttemptId))return true;
            if(!record.Completed || record.Result==null || !Guid.TryParseExact(record.AttemptId,"N",out _)) {LastError="Only valid completed attempts can be saved.";return false;}
            var existing=Records.FindIndex(r=>r.AttemptId==record.AttemptId);
            if(existing>=0) Records[existing]=record;else Records.Add(record);
            try {
                Directory.CreateDirectory(root);
                string file=Path.Combine(root,record.AttemptId+".json"),temp=file+".tmp";
                File.WriteAllText(temp,codec.Encode(record),new UTF8Encoding(false));
                if(File.Exists(file))
                {
                    File.Copy(file,file+".bak",true);
                    File.Copy(temp,file,true);
                    File.Delete(temp);
                }
                else
                {
                    File.Copy(temp,file+".bak",true);
                    File.Move(temp,file);
                }
                persisted.Add(record.AttemptId);LastError="";return true;
            } catch(Exception e) when(e is IOException || e is UnauthorizedAccessException || e is ArgumentException) {LastError="Save failed; this attempt remains in memory. Retry before quitting. " + e.Message;return false;}
        }
        public void Load()
        {
            LastError="";
            if(!Directory.Exists(root))return;
            try {
                var files=Directory.GetFiles(root,"*.json").Concat(
                    Directory.GetFiles(root,"*.json.bak").Select(f=>Path.ChangeExtension(f,null)));
                foreach(var file in files.Distinct().OrderBy(f=>f))
                {
                    try {
                        var record=DecodeValid(file);
                        AddLoaded(record);
                    } catch(Exception primaryError) {
                        string backup=file+".bak";
                        if(File.Exists(backup))
                        {
                            try {var recovered=DecodeValid(backup);AddLoaded(recovered);File.Copy(backup,file,true);LastError+="Recovered "+Path.GetFileName(file)+" from backup after: "+primaryError.Message+"\n";continue;}
                            catch(Exception backupError){LastError+="Skipped unreadable record "+Path.GetFileName(file)+"; primary: "+primaryError.Message+"; backup: "+backupError.Message+"\n";continue;}
                        }
                        LastError+="Skipped unreadable record "+Path.GetFileName(file)+": "+primaryError.Message+"\n";
                    }
                }
            } catch(Exception e) { LastError="Could not read saved records: "+e.Message; }
        }
        InvestigationSession DecodeValid(string file)
        {
            var record=codec.Decode(File.ReadAllText(file));
            var decision=record?.Submission;
            if(record==null || !record.Completed || record.Result==null || decision==null ||
                !Guid.TryParseExact(record.AttemptId,"N",out _) || !DateTime.TryParse(record.CompletedUtc,out _) ||
                record.CompletedUtc.Length<10 || record.Events==null || record.RequestRecords==null ||
                record.ViewedEvidence==null || record.Requested==null || record.MarkedAccounts==null || record.MarkedRoutes==null ||
                decision.ReasonIds==null || decision.EvidenceIds==null || decision.Pairs==null || decision.Pairs.Any(p=>p==null))
                throw new FormatException("Invalid attempt record.");
            return record;
        }
        void AddLoaded(InvestigationSession record){if(!Records.Any(r=>r.AttemptId==record.AttemptId))Records.Add(record);persisted.Add(record.AttemptId);}
        public bool IsLevel2Unlocked(string participant)=>Records.Any(r=>persisted.Contains(r.AttemptId) && r.ParticipantCode==participant && r.ScenarioId=="L1" && r.Completed && r.FeedbackViewed);
        public bool HasSavedAttempt(string attemptId)=>persisted.Contains(attemptId);
        public bool HasSavedCompletion(string participant, string scenario,string gameId=null) => Records.Any(r =>
            persisted.Contains(r.AttemptId) && r.Completed && r.ParticipantCode == participant && r.ScenarioId == scenario && (gameId==null||r.GameId==gameId));
        public string ExportCsv()
        {
            var b=new StringBuilder("AttemptId,Participant,Scenario,ScenarioVersion,RuleVersion,StartedUtc,CompletedUtc,Decision,EvidenceScore,ReasonScore,ActionScore,PairScore,Total,Reasons,Evidence,Pairs,Requests,MarkedAccounts,MarkedRoutes,Notes,CitedReceipt,CitedOutflow,PinnedTransactions,TransactionReasonLinks,GameId\r\n");
            foreach(var r in Records.OrderBy(r=>r.StartedUtc))
            {
                var d=r.Submission;var s=r.Result;
                var values=new[]{r.AttemptId,r.ParticipantCode,r.ScenarioId,r.ScenarioVersion,r.RuleVersion,r.StartedUtc,r.CompletedUtc,d.Action.ToString(),s.EvidenceScore.ToString(),s.ReasonScore.ToString(),s.ActionScore.ToString(),s.PairScore.ToString(),s.Total.ToString(),string.Join(";",d.ReasonIds),string.Join(";",d.EvidenceIds),string.Join(";",d.Pairs.Select(p=>p.ReasonId+":"+p.EvidenceId)),string.Join(";",r.Requested),string.Join(";",r.MarkedAccounts),string.Join(";",r.MarkedRoutes),d.Notes,d.CitedReceipt,d.CitedOutflow,string.Join(";",d.PinnedTransactionIds??new List<string>()),string.Join(";",(d.TransactionLinks??new List<TransactionReasonLink>()).Select(l=>l.ReasonId+":"+l.TransactionId))};
                b.AppendLine(string.Join(",",values.Concat(new[]{r.GameId}).Select(Cell)));
            }
            return b.ToString();
        }
        static string Cell(string value) { value=value??"";if(value.TrimStart().Length>0 && "=+-@".Contains(value.TrimStart()[0]))value="'"+value;return "\""+value.Replace("\"","\"\"")+"\""; }
    }
}
