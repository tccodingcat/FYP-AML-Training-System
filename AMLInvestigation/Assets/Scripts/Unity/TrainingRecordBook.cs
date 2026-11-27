using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using Button=UnityEngine.UI.Button;
using Image=UnityEngine.UI.Image;

namespace AmlTrainer.Unity
{
    public sealed class TrainingRecordBook : MonoBehaviour
    {
        public const int RecordsPageId=6;
        public M2CasePresenter Presenter;
        public GameObject RecordsPage;
        public Button RecordsTab, Previous, Next, Retry, Export, CopyPath, SetCode;
        public Button GameScope;
        public bool AllGames {get;private set;}
        public void SetHistoryScope(bool allGames){AllGames=allGames;recordIndex=int.MaxValue;RenderHistory();}
        public TMP_InputField CodeInput;
        public TMP_Text Summary, AttemptDetail, Status, ScoreStatus;
        public TMP_Text SupervisorMessage, AssessmentTotal;
        public TMP_Text[] MetricLabels;
        public Image[] MetricBars;
        private readonly HashSet<string> pending=new HashSet<string>();
        private static readonly int[] Maxima={25,25,30,20};
        private static readonly string[] Captions={"Evidence","Findings","Decision","Links"};
        private readonly JsonCodec codec=new JsonCodec();
        private LocalStorage store;
        private int recordIndex;
        private string message, root;
        private bool diagnostic;
        public string NextCode {get;private set;}
        public string LastExport {get;private set;}
        public string AttemptsPath => Path.Combine(root,"Attempts");
        public string DataRoot=>root;
        public int Count => store.Records.Count;
        public int PendingCount => pending.Count;
        public IReadOnlyList<InvestigationSession> Records => store.Records;
        public bool HasSavedCompletion(string participant, string scenario) => store.HasSavedCompletion(participant, scenario);
        public bool HasSavedCompletion(string participant,string scenario,string gameId)=>store.HasSavedCompletion(participant,scenario,gameId);
        public bool HasSavedAttempt(string id)=>store.HasSavedAttempt(id);
        // M11's independent Home view reads the same raw records and export path.
        public string PersistenceMessage=>message??"";
        public void RefreshSavedRecords(){store.Load();message=store.LastError;}
        public void ExportRecords()=>ExportAll();

        public void Initialize()
        {
            if(store!=null)return;
            root=Application.persistentDataPath;
            string[] args=Environment.GetCommandLineArgs();
            int index=Array.IndexOf(args,"--record-test-root");
            diagnostic=index>=0 && index+1<args.Length && (args.Contains("--m3-diagnostics")||args.Contains("--verify-reload")||args.Contains("--m9-diagnostics")||args.Contains("--m9-reload"));
            if(diagnostic)root=Path.GetFullPath(args[index+1]);
            NextCode=diagnostic?"TEST-M4":PlayerPrefs.GetString("northline.trainee","");
            if(!ValidCode(NextCode))
            {
                NextCode="T-"+Guid.NewGuid().ToString("N").Substring(0,8);
                PersistCode();
            }
            store=new LocalStorage(AttemptsPath,codec);
            store.Load();
            message=store.LastError;
            if(message.Length>0)Debug.LogWarning("[Records] "+message);
        }

        private void Start()
        {
            RecordsTab.onClick.AddListener(()=>Presenter.ShowComputerPage(RecordsPageId));
            Previous.onClick.AddListener(()=>{recordIndex--;RenderHistory();});
            Next.onClick.AddListener(()=>{recordIndex++;RenderHistory();});
            Retry.onClick.AddListener(RetryPending);
            Export.onClick.AddListener(ExportAll);
            CopyPath.onClick.AddListener(()=>{
                GUIUtility.systemCopyBuffer=LastExport;
                message="Export folder path copied.";
                RenderHistory();
            });
            SetCode.onClick.AddListener(SetNextCode);
            if(GameScope!=null)GameScope.onClick.AddListener(()=>SetHistoryScope(!AllGames));
        }

        public void ShowPage(int page)
        {
            RecordsPage.SetActive(page==RecordsPageId);
            if(page==RecordsPageId)RenderHistory();
        }
        public void Complete(InvestigationSession attempt)
        {
            bool saved=store.Save(attempt);
            if(saved)pending.Remove(attempt.AttemptId);
            else pending.Add(attempt.AttemptId);
            message=saved?"Attempt saved on this computer.":store.LastError;
            recordIndex=int.MaxValue;
            ShowScore(attempt);
        }
        public void RetryPending()
        {
            foreach(var attempt in store.Records.Where(r=>pending.Contains(r.AttemptId)).ToList())
                if(store.Save(attempt))pending.Remove(attempt.AttemptId);
            message=pending.Count==0?"All completed attempts are saved.":store.LastError;
            if(Presenter.Case.Session.Completed)ShowScore(Presenter.Case.Session);
            Presenter.UpdateDeskStatus();
            RenderHistory();
        }

        public void ShowScore(InvestigationSession attempt)
        {
            var score=attempt.Result;
            if(SupervisorMessage!=null)
            {
                Presenter.FeedbackHeading.text=M6Supervisor.Heading(attempt);
                Presenter.FeedbackHeading.color=score.ActionScore==30?new Color(.035f,.35f,.30f):new Color(.55f,.22f,.09f);
                SupervisorMessage.text=M6Supervisor.Message(Presenter.Case.Scenario,attempt);
                AssessmentTotal.text="CASEWORK   "+score.Total+" / 100";
            }
            var marks=new[]{score.EvidenceScore,score.ReasonScore,score.ActionScore,score.PairScore};
            for(int i=0;i<marks.Length;i++)
            {
                MetricLabels[i].text=Captions[i]+"    "+marks[i]+" / "+Maxima[i];
                float fraction=marks[i]/(float)Maxima[i];
                if(MetricBars[i].type==Image.Type.Filled)MetricBars[i].fillAmount=fraction;
                else MetricBars[i].rectTransform.anchorMax=new Vector2(fraction,1);
            }
            ScoreStatus.text=pending.Contains(attempt.AttemptId)?
                "Save failed. Your result is in memory. Open Records and retry before quitting.":"Saved locally / "+attempt.ParticipantCode;
        }

        private void RenderHistory()
        {
            var session=Presenter.Case.Session;
            var attempts=store.Records.Where(r=>r.ParticipantCode==session.ParticipantCode && r.ScenarioId==session.ScenarioId &&
                (AllGames||string.IsNullOrEmpty(session.GameId)||r.GameId==session.GameId))
                .OrderBy(r=>r.StartedUtc,StringComparer.Ordinal).ToList();
            recordIndex=Mathf.Clamp(recordIndex,0,Math.Max(0,attempts.Count-1));
            string performance=attempts.Count==0?"No completed attempts":
                $"First {attempts[0].Result.Total}/100     Best {attempts.Max(a=>a.Result.Total)}/100";
            Summary.text=session.ParticipantCode+"     "+performance;
            if(SupervisorMessage!=null)Summary.text=Presenter.Case.Scenario.Title+"     "+Summary.text;
            if(GameScope!=null)GameScope.GetComponentInChildren<TMP_Text>(true).text=AllGames?"ALL GAMES / CHANGE":"THIS GAME / CHANGE";
            Previous.interactable=recordIndex>0;Next.interactable=recordIndex+1<attempts.Count;
            Retry.interactable=pending.Count>0;Export.interactable=store.Records.Count>0;
            CopyPath.interactable=!string.IsNullOrEmpty(LastExport);
            if(attempts.Count==0)AttemptDetail.text="Complete the case to see its score, decision and supporting evidence here.";
            else
            {
                var r=attempts[recordIndex];var s=r.Result;
                var links=r.Submission.Pairs.Select(p=>p.ReasonId+" / "+Presenter.Code(p.EvidenceId));
                string outcome=SupervisorMessage!=null?M6Supervisor.Heading(r):M2CasePresenter.ActionLabel(r.Submission.Action);
                AttemptDetail.text=$"ATTEMPT {recordIndex+1} OF {attempts.Count}      {r.CompletedUtc.Substring(0,10)} UTC\n"+
                    $"{outcome}     {s.Total}/100\n"+
                    $"Evidence {s.EvidenceScore}/25    Findings {s.ReasonScore}/25    Decision {s.ActionScore}/30    Links {s.PairScore}/20\n"+
                    $"Viewed {r.ViewedEvidence.Count}    Requests {r.RequestRecords.Count}    Evidence links {r.Submission.Pairs.Count}\n"+
                    string.Join("   ",links.Take(4))+(r.Submission.Pairs.Count>4?"   +"+(r.Submission.Pairs.Count-4):"");
                if(SupervisorMessage!=null && (!string.IsNullOrEmpty(r.Submission.CitedReceipt) || !string.IsNullOrEmpty(r.Submission.CitedOutflow)))
                    AttemptDetail.text+="\nPinned rows   "+string.Join(" / ",new[]{r.Submission.CitedReceipt,r.Submission.CitedOutflow}.Where(id=>!string.IsNullOrEmpty(id)));
                if(r.ScenarioVersion=="M8.0")AttemptDetail.text+="\nExtract: "+(r.Submission.PinnedTransactionIds?.Count??0)+" entries / "+(r.Submission.TransactionLinks?.Count??0)+" transaction-reason links";
                if(GameScope!=null)AttemptDetail.text+="\nGame: "+(string.IsNullOrEmpty(r.GameId)?"Earlier build":r.GameId.Substring(0,8));
            }
            string concise=(message??"").Split('\n')[0];
            Status.text=(concise.Length>155?concise.Substring(0,152)+"...":concise)+"\nNext attempt code: "+NextCode;
        }

        private void SetNextCode()
        {
            string code=CodeInput.text.Trim();
            if(!TrySetNextCode(code))
                message="Use 1–32 letters, digits, hyphens or underscores.";
            else
            {
                CodeInput.SetTextWithoutNotify("");
                message="Participant code set for your next attempt.";
            }
            RenderHistory();
        }
        public bool TrySetNextCode(string code)
        {
            if(!ValidCode(code))return false;
            NextCode=code;
            PersistCode();
            return true;
        }
        private void PersistCode()
        {
            if(diagnostic)return;
            PlayerPrefs.SetString("northline.trainee",NextCode);PlayerPrefs.Save();
        }
        private static bool ValidCode(string code) => !string.IsNullOrWhiteSpace(code) && code.Length<=32 &&
            code.All(c=>char.IsLetterOrDigit(c)||c=='-'||c=='_');
        private void ExportAll()
        {
            try
            {
                string directory=Path.Combine(root,"Exports",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6));
                Directory.CreateDirectory(directory);
                foreach(var attempt in store.Records)
                    File.WriteAllText(Path.Combine(directory,attempt.AttemptId+".json"),codec.Encode(attempt),new UTF8Encoding(false));
                File.WriteAllText(Path.Combine(directory,"attempts.csv"),store.ExportCsv(),new UTF8Encoding(true));
                LastExport=directory;
                message="Exported CSV and "+store.Records.Count+" JSON record(s). Copy the folder path to open it in Explorer.";
            }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException)
            {message="Export failed. "+e.Message;}
            RenderHistory();
        }
        private sealed class JsonCodec : IRecordCodec
        {
            public string Encode(InvestigationSession record) => JsonUtility.ToJson(record,true);
            public InvestigationSession Decode(string json) => JsonUtility.FromJson<InvestigationSession>(json);
        }
    }
}
