using System;
using System.Collections.Generic;
using System.Linq;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using Button=UnityEngine.UI.Button;

namespace AmlTrainer.Unity
{
    public sealed class M11HomeRecords:MonoBehaviour
    {
        public M11HomeShell Shell;
        public TMP_Dropdown GameFilter,CaseFilter;
        public TMP_Text Summary,Detail,Status;
        public Button Previous,Next,Retry,Export;
        public IReadOnlyList<InvestigationSession> Visible=>visible;
        public InvestigationSession Selected=>visible.Count==0?null:visible[index];
        readonly List<string> games=new List<string>(),cases=new List<string>();
        List<InvestigationSession> visible=new List<InvestigationSession>();
        int index;bool wired;
        TrainingRecordBook Book=>Shell.Home.Presenter.RecordBook;
        void Wire()
        {
            if(wired)return;wired=true;
            GameFilter.onValueChanged.AddListener(_=>{index=0;Render();});CaseFilter.onValueChanged.AddListener(_=>{index=0;Render();});
            Previous.onClick.AddListener(()=>{index--;Render();});Next.onClick.AddListener(()=>{index++;Render();});
            Retry.onClick.AddListener(()=>{Book.RetryPending();Shell.Home.SaveNow();Render();});
            Export.onClick.AddListener(()=>{Book.ExportRecords();Render();});
        }
        public void Open()
        {
            Wire();var records=Book.Records.Where(r=>r.ParticipantCode==Shell.Code).ToList();
            games.Clear();games.AddRange(records.Select(r=>r.GameId??"").Distinct().OrderBy(s=>s,StringComparer.Ordinal));
            cases.Clear();cases.AddRange(records.Select(r=>r.ScenarioId).Distinct().OrderBy(s=>s,StringComparer.Ordinal));
            GameFilter.ClearOptions();GameFilter.AddOptions(new[]{"All Games"}.Concat(games.Select(g=>g==""?"Earlier records":"Game "+M11SaveSlotCard.Short(g,16))).ToList());
            CaseFilter.ClearOptions();CaseFilter.AddOptions(new[]{"All Cases"}.Concat(cases.Select(c=>c+" / "+CaseTitle(c))).ToList());
            GameFilter.SetValueWithoutNotify(0);CaseFilter.SetValueWithoutNotify(0);index=0;Render();
        }
        string CaseTitle(string id)
        {
            var p=Shell.Home.Presenter;return Enumerable.Range(0,p.FileCount).Select(p.FileAt).FirstOrDefault(f=>f.Definition.Id==id)?.Definition.Title??"Earlier case";
        }
        public void Render()
        {
            visible=Book.Records.Where(r=>r.ParticipantCode==Shell.Code && (GameFilter.value==0||(r.GameId??"")==games[GameFilter.value-1]) &&
                (CaseFilter.value==0||r.ScenarioId==cases[CaseFilter.value-1])).OrderByDescending(r=>r.CompletedUtc,StringComparer.Ordinal).ThenBy(r=>r.AttemptId,StringComparer.Ordinal).ToList();
            index=Mathf.Clamp(index,0,Math.Max(0,visible.Count-1));
            Summary.text=Shell.Code+" / "+visible.Count+" completed investigations"+(visible.Count==0?"":" / best "+visible.Max(r=>r.Result.Total)+" / 100");
            Previous.interactable=index>0;Next.interactable=index+1<visible.Count;Retry.interactable=Book.PendingCount>0;Export.interactable=Book.Count>0;
            if(Selected==null)Detail.text="No completed investigations for these filters.\nYour unfinished checkpoints are in Load Game.";
            else
            {
                var r=Selected;var s=r.Result;var d=r.Submission;
                Detail.text=(index+1)+" / "+visible.Count+"    "+CaseTitle(r.ScenarioId)+"    "+s.Total+" / 100\n"+
                    "Evidence "+s.EvidenceScore+"/25    Findings "+s.ReasonScore+"/25    Decision "+s.ActionScore+"/30    Links "+s.PairScore+"/20\n"+
                    M11SaveSlotCard.TimeLabel(r.CompletedUtc)+"  /  "+(string.IsNullOrEmpty(r.GameId)?"Earlier records":"Game "+r.GameId)+"\n"+
                    "Scenario "+r.ScenarioVersion+" / Rules "+r.RuleVersion+" / "+M2CasePresenter.ActionLabel(d.Action)+"\n"+
                    "Findings: "+string.Join(", ",d.ReasonIds)+"\nEvidence: "+string.Join(", ",d.EvidenceIds)+
                    "\nDocument links: "+string.Join(", ",d.Pairs.Select(p=>p.ReasonId+" / "+p.EvidenceId))+
                    "\nTransaction links: "+string.Join(", ",(d.TransactionLinks??new List<TransactionReasonLink>()).Select(p=>p.ReasonId+" / "+p.TransactionId))+
                    "\nNotes: "+d.Notes+"\nSaved feedback:\n"+(s.Feedback==null?"No saved feedback in this record.":string.Join("\n",s.Feedback));
            }
            Detail.rectTransform.anchoredPosition=Vector2.zero;
            Status.text=M11SaveSlotCard.Short(Book.PersistenceMessage,180)+(string.IsNullOrEmpty(Book.LastExport)?"":"\nExport: "+Book.LastExport);
        }
    }
}
