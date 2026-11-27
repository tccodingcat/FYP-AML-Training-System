using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace AmlTrainer.Unity
{
    public sealed class RecordReloadProbe : MonoBehaviour
    {
        public TrainingRecordBook Book;
        private IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();
            int index=Array.IndexOf(args,"--verify-reload");
            if(index<0 || !args.Contains("--record-test-root"))yield break;
            yield return null;
            string verdict;
            try
            {
                var records=Book.Records.OrderBy(r=>r.StartedUtc).ToList();
                bool m6=Book.Presenter.Scenario.Definition.Id=="M6-L1";
                if(records.Count!=(m6?4:2) || records[0].Result.Total!=100 || records[1].Result.ActionScore!=0 ||
                    records[0].RequestRecords.Count!=2 || records[0].Submission.Pairs.Count!=6 ||
                    records.Any(r=>r.ParticipantCode!="TEST-M4" || !r.FeedbackViewed))
                    throw new InvalidDataException("The saved decisions or request snapshots did not reload.");
                var recovered=records[0];
                if(recovered.ScenarioVersion=="M8.0" &&
                    (recovered.Submission.PinnedTransactionIds.Count!=14 || recovered.Submission.TransactionLinks.Count!=28 ||
                    !recovered.Submission.TransactionLinks.Any(l=>l.ReasonId=="rapid" && l.TransactionId=="T02")))
                    throw new InvalidDataException("Pinned extract or its per-finding transaction links did not reload.");
                if(!File.ReadAllText(Path.Combine(Book.AttemptsPath,recovered.AttemptId+".json")).Contains(recovered.AttemptId))
                    throw new InvalidDataException("The primary file was not restored.");
                if(m6 && (recovered.Submission.CitedReceipt!="T01" || recovered.Submission.CitedOutflow!="T02" ||
                    records[2].ScenarioId!="P-CLOSE" || records[2].Result.Total!=100 ||
                    records[3].ScenarioId!="P-REQUEST" || records[3].Result.Total!=100 ||
                    records[3].RequestRecords.Single().Decision.RequestId!="invoice"))
                    throw new InvalidDataException("Practice history or invoice request did not reload.");
                verdict=$"PASS: fresh player reloaded {records.Count} attempts, scores, evidence links and request snapshots after a corrupt primary.";
            }
            catch(Exception e){verdict="FAIL: "+e;}
            File.WriteAllText(Path.Combine(args[index+1],"reload-result.txt"),verdict);
            Application.Quit(verdict.StartsWith("PASS")?0:1);
        }
    }
}
