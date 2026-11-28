using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Button=UnityEngine.UI.Button;

namespace AmlTrainer.Unity
{
    [DefaultExecutionOrder(90)]
    public sealed class M9HomeMenu : MonoBehaviour
    {
        public M2CasePresenter Presenter;
        public BranchShift Shift;
        public GameObject Root,Confirmation;
        public Button Continue,NewGame,Load,SaveGame,Return,Quit,Help,Records,ApplyCode,Previous,Next,Confirm,Cancel;
        public Button[] Entries,Levels,HomeButtons,SaveButtons;
        public TMP_InputField Participant,SaveName;
        public TMP_Text Status,GameStatus,PageLabel,ConfirmMessage,SaveStatus;
        public M10SaveEntry[] SaveEntries;
        public GameObject SaveContext;
        public RectTransform ContextCard;
        public Button ContextDelete,ContextCancel,ContextOutside;
        public TMP_Text ConfirmHeading;
        public M11HomeShell Modern;
        public M10SaveEntry EditingEntry {get;private set;}
        public string GameId {get;private set;}="";
        public bool HasActive {get;private set;}
        public bool IsHome=>Root.activeSelf;
        public string LastMessage {get;private set;}="";
        public IReadOnlyList<GameSave> Saves=>saves;
        public GameSaveStore Store {get;private set;}
        readonly Codec codec=new Codec();
        List<GameSave> saves=new List<GameSave>();
        string selectedId="",fingerprint="";
        int page;
        bool applying,ready,quitting;
        float nextCheck,dirtyAt=-1;
        Action confirmedAction;
        DeskViewState parkedView;
        string contextSaveId="",deletedAutosaveAttempt="";
        string Code=>Presenter.RecordBook.NextCode;

        void Start()
        {
            Store=new GameSaveStore(Path.Combine(Presenter.RecordBook.DataRoot,"Saves"),codec);
            if(Continue!=null)Continue.onClick.AddListener(ContinueGame);
            NewGame.onClick.AddListener(RequestNewGame);
            Load.onClick.AddListener(LoadSelected);SaveGame.onClick.AddListener(ManualSave);Return.onClick.AddListener(ResumeActive);
            Quit.onClick.AddListener(QuitGame);Help.onClick.AddListener(Shift.OpenGuide);ApplyCode.onClick.AddListener(ChangeParticipant);
            Records.onClick.AddListener(OpenRecords);
            Previous.onClick.AddListener(()=>{page--;Render();});Next.onClick.AddListener(()=>{page++;Render();});
            Confirm.onClick.AddListener(()=>{var action=confirmedAction;Confirmation.SetActive(false);confirmedAction=null;action?.Invoke();Modern?.RestoreFocus();});
            Cancel.onClick.AddListener(CancelConfirmation);
            for(int i=0;i<Entries.Length;i++){int n=i;Entries[i].onClick.AddListener(()=>SelectEntry(n));}
            for(int i=0;i<Levels.Length;i++){int n=i;Levels[i].onClick.AddListener(()=>OpenLevel(n));}
            foreach(var button in HomeButtons)button.onClick.AddListener(()=>ReturnHome());
            foreach(var button in SaveButtons)button.onClick.AddListener(ManualSave);
            if(SaveContext!=null)
            {
                ContextDelete.onClick.AddListener(RequestDelete);ContextCancel.onClick.AddListener(CloseSaveContext);ContextOutside.onClick.AddListener(CloseSaveContext);
                SaveContext.SetActive(false);
            }
            Participant.SetTextWithoutNotify(Code);Confirmation.SetActive(false);
            Application.wantsToQuit+=OnWantsToQuit;
            ready=true;RefreshSaves(true);Presenter.Desk.Close();Root.SetActive(true);Root.transform.SetAsLastSibling();
            SaveStatus.gameObject.SetActive(false);
            Shift.SetInteraction();Render();
            EventSystem.current.SetSelectedGameObject((Load.interactable?Load:NewGame).gameObject);
        }
        void OnDestroy(){Application.wantsToQuit-=OnWantsToQuit;}
        public void MarkDirty(){if(ready&&!applying&&HasActive&&dirtyAt<0)dirtyAt=Time.unscaledTime+.3f;}
        void Update()
        {
            if(ready&&UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame==true)
            {
                if(EditingEntry!=null)CancelRename();
                else if(SaveContext!=null&&SaveContext.activeSelf)CloseSaveContext();
                else if(Confirmation.activeSelf){Modern?.ConsumeEscape();CancelConfirmation();}
            }
            if(!ready||applying||!HasActive||IsHome||(Modern!=null&&Modern.BlockAutoSave)||(Presenter.Desk.Focus!=null&&Presenter.Desk.Focus.IsAnimating))return;
            if(Time.unscaledTime>=nextCheck || dirtyAt>=0&&Time.unscaledTime>=dirtyAt)
            {nextCheck=Time.unscaledTime+1;dirtyAt=-1;SaveNow();}
        }
        GameSave Capture()
        {
            Presenter.Desk.Focus?.StabilizeForSnapshot();
            var save=GameSave.Create(Presenter.Case,SaveName.text);
            save.Progress=Presenter.CaptureProgress();
            if(IsHome&&parkedView!=null)save.Progress.View=parkedView;
            return save;
        }
        public GameSave CaptureForManual()=>Capture();
        public void RefreshCheckpoints(){RefreshSaves(false);Render();}
        public void Notify(string message,bool error=false)=>Message(message,error);
        public void LoadCheckpoint(string id){RefreshSaves(false);selectedId=id;LoadSelected();}
        public bool DeleteConfirmedCheckpoint(string id)
        {
            var save=saves.FirstOrDefault(s=>s.Id==id);if(save==null){Message("This save is no longer available.",true);return false;}
            if(!Store.Delete(Code,id)){Message(Store.LastError,true);return false;}
            if(id==GameSaveStore.AutosaveId&&HasActive&&Presenter.Case.Session.AttemptId==save.Progress.Session.AttemptId)
            {deletedAutosaveAttempt=save.Progress.Session.AttemptId;fingerprint="";}
            RefreshSaves(false);Render();return true;
        }
        public bool SaveNow()
        {
            if(!ready||applying||!HasActive)return true;
            if(Modern!=null&&Modern.BlockAutoSave)return true;
            var s=Presenter.Case.Session;
            if(IsHome && s.AttemptId==deletedAutosaveAttempt)return true;
            if(s.Completed)
            {
                if(!Presenter.RecordBook.HasSavedAttempt(s.AttemptId))
                {Message("Result save failed. Open Records and retry before leaving.",true);return false;}
                if(!Store.ClearAutosave(s.ParticipantCode,s.AttemptId)){Message(Store.LastError,true);return false;}
                Message("Completed result saved in Records.");return true;
            }
            var save=Capture();string current=JsonUtility.ToJson(save.Progress);
            if(current==fingerprint)return true;
            if(!Store.SaveAutosave(save)){Message(Store.LastError,true);return false;}
            fingerprint=current;
            Message("Autosaved / "+DateTime.Now.ToString("HH:mm:ss")+" / one rolling slot");return true;
        }
        void Message(string message,bool error=false)
        {
            if(Modern!=null)message=Modern.RewriteMessage(message);
            LastMessage=message;string concise=message.Length>145?message.Substring(0,142)+"...":message;
            Status.text=concise;SaveStatus.text=concise;
            var color=error?new Color(.64f,.18f,.09f):new Color(.10f,.30f,.29f);
            Status.color=color;SaveStatus.color=error?new Color(1,.65f,.4f):new Color(.92f,.94f,.86f);
            Modern?.ShowMessage(concise,error);
            Presenter.Desk.Focus?.ApplyInteraction();
        }
        public bool ReturnHome()
        {
            if(!SaveNow())return false;
            if(!IsHome)parkedView=Presenter.CaptureProgress().View;
            Presenter.Desk.Close();Shift.Guide.SetActive(false);Root.SetActive(true);Root.transform.SetAsLastSibling();Shift.SetInteraction();
            SaveStatus.gameObject.SetActive(false);
            Participant.SetTextWithoutNotify(Code);RefreshSaves(false);Render();Modern?.ShowHome();return true;
        }
        void HideHome()
        {
            CancelRename();CloseSaveContext();deletedAutosaveAttempt="";
            parkedView=null;
            Confirmation.SetActive(false);Root.SetActive(false);Shift.SetInteraction();
            SaveStatus.gameObject.SetActive(true);
            Modern?.OnDeskActivated();
        }
        void ResumeActive()
        {
            if(!HasActive||Presenter.Case.Session.ParticipantCode!=Code)return;
            HideHome();Presenter.OpenObject(DeskObjectKind.Computer);
        }
        void RefreshSaves(bool context)
        {
            saves=Store.List(Code);if(Store.LastError.Length>0)Message(Store.LastError,true);
            if(!saves.Any(s=>s.Id==selectedId))selectedId=saves.FirstOrDefault()?.Id??"";
            if(context)
                GameId=saves.FirstOrDefault(s=>s.Id==GameSaveStore.AutosaveId)?.Progress.Session.GameId??
                    Presenter.RecordBook.Records.Where(r=>r.ParticipantCode==Code && !string.IsNullOrEmpty(r.GameId))
                    .OrderByDescending(r=>r.CompletedUtc,StringComparer.Ordinal).FirstOrDefault()?.GameId??"";
        }
        void ChangeParticipant()
        {
            if(!Presenter.RecordBook.TrySetNextCode(Participant.text.Trim()))
            {Message("Use 1-32 letters, digits, hyphens or underscores.",true);return;}
            page=0;selectedId="";RefreshSaves(true);Render();Message("Showing saves for "+Code+".");
        }
        void OpenRecords()
        {
            if(Modern!=null){Modern.OpenRecords();return;}
            if(!HasActive || Presenter.Case.Session.ParticipantCode!=Code)
            {
                var record=Presenter.RecordBook.Records.Where(r=>r.ParticipantCode==Code && !string.IsNullOrEmpty(r.GameId) &&
                    Enumerable.Range(0,Presenter.FileCount).Any(i=>Presenter.FileAt(i).Definition.Id==r.ScenarioId))
                    .OrderByDescending(r=>r.CompletedUtc,StringComparer.Ordinal).FirstOrDefault();
                if(record==null){Message("No completed game yet. Older results can be viewed from the desk's Records tab / All Games.");return;}
                var progress=new InvestigationProgress{Session=SessionSnapshots.Copy(record),Draft=SessionSnapshots.Copy(record.Submission),HasAction=true};
                int index=Enumerable.Range(0,Presenter.FileCount).First(i=>Presenter.FileAt(i).Definition.Id==record.ScenarioId);
                applying=true;
                try{GameId=record.GameId;Presenter.RestoreFile(index,progress,record);HasActive=true;fingerprint="";}
                finally{applying=false;}
            }
            HideHome();Presenter.OpenObject(DeskObjectKind.Computer);Presenter.ShowComputerPage(TrainingRecordBook.RecordsPageId);
            Presenter.RecordBook.SetHistoryScope(true);
        }
        void SelectEntry(int slot)
        {
            int index=page*Entries.Length+slot;if(index>=saves.Count)return;
            selectedId=saves[index].Id;Render();
        }
        public void BeginRename(M10SaveEntry entry)
        {
            CancelRename();CloseSaveContext();SelectEntry(entry.Slot);EditingEntry=entry;entry.BeginEditing();
            Message("Rename this save. Enter to keep the title; Esc or click away to cancel.");
        }
        public void CancelRename()
        {
            var entry=EditingEntry;EditingEntry=null;if(entry!=null)entry.EndEditing();
        }
        public void CommitRename(M10SaveEntry entry)
        {
            if(EditingEntry!=entry)return;
            string name=entry.NameInput.text.Trim();string id=entry.SaveId;
            if(!Store.Rename(Code,id,name)){Message(Store.LastError,true);entry.NameInput.ActivateInputField();return;}
            var target=saves.FirstOrDefault(s=>s.Id==id);
            if(id==GameSaveStore.AutosaveId && HasActive && target?.Progress.Session.AttemptId==Presenter.Case.Session.AttemptId)
                SaveName.SetTextWithoutNotify(name);
            CancelRename();RefreshSaves(false);Render();Message("Save renamed to "+name+".");
        }
        public void OpenSaveContext(int slot,Vector2 screenPoint)
        {
            if(SaveContext==null||Confirmation.activeSelf)return;
            CancelRename();SelectEntry(slot);contextSaveId=selectedId;SaveContext.SetActive(true);SaveContext.transform.SetAsLastSibling();
            var root=(RectTransform)SaveContext.transform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root,screenPoint,null,out var local);
            var point=local-root.rect.min;
            ContextCard.anchoredPosition=new Vector2(Mathf.Clamp(point.x,8,root.rect.width-ContextCard.rect.width-8),
                Mathf.Clamp(point.y,ContextCard.rect.height+8,root.rect.height-8));
            EventSystem.current.SetSelectedGameObject(ContextCancel.gameObject);
        }
        public void CloseSaveContext(){if(SaveContext!=null)SaveContext.SetActive(false);contextSaveId="";}
        void CancelConfirmation(){Confirmation.SetActive(false);confirmedAction=null;Modern?.RestoreFocus();}
        void RequestDelete()
        {
            string id=contextSaveId;var save=saves.FirstOrDefault(s=>s.Id==id);CloseSaveContext();if(save==null)return;
            string participant=Code;
            AskReplace(()=>{
                if(!Store.Delete(participant,id)){Message(Store.LastError,true);return;}
                if(id==GameSaveStore.AutosaveId && HasActive && Presenter.Case.Session.AttemptId==save.Progress.Session.AttemptId)
                {deletedAutosaveAttempt=save.Progress.Session.AttemptId;fingerprint="";}
                RefreshSaves(false);Render();Message("Save deleted. Completed investigation records are retained.");
            },"Delete '"+save.Name+"'? This removes the saved checkpoint and its recovery copy. Completed investigation records remain."+
                (id==GameSaveStore.AutosaveId?" Autosave starts again if you return to the desk.":""),"DELETE SAVE?","DELETE");
        }
        void AskReplace(Action action,string text,string heading="REPLACE AUTOSAVE?",string confirmLabel="CONTINUE")
        {
            CancelRename();CloseSaveContext();if(ConfirmHeading!=null)ConfirmHeading.text=heading;Label(Confirm,confirmLabel);
            confirmedAction=action;ConfirmMessage.text=text;Confirmation.SetActive(true);Confirmation.transform.SetAsLastSibling();
            Modern?.OnLegacyConfirmation();
            EventSystem.current.SetSelectedGameObject(Cancel.gameObject);
        }
        public void RequestNewGame()
        {
            if(!IsHome && !ReturnHome())return;
            RefreshSaves(false);
            Action start=()=>StartLevel(0,Guid.NewGuid().ToString("N"));
            if(saves.Any(s=>s.Id==GameSaveStore.AutosaveId))
                AskReplace(start,"Start a new game? This replaces the unfinished Autosave. Use SAVE GAME first to keep a separate copy. Manual saves and completed records are retained.");
            else start();
        }
        public bool IsLevelUnlocked(int index,string participant)
        {
            if(index==0)return true;
            return index>0 && index<Presenter.FileCount && !string.IsNullOrEmpty(GameId) &&
                Presenter.RecordBook.HasSavedCompletion(participant,Presenter.FileAt(index-1).Definition.Id,GameId);
        }
        public void OpenLevel(int index)
        {
            if(!IsLevelUnlocked(index,Code))return;
            if(HasActive && Presenter.Case.Session.ParticipantCode==Code && Presenter.FileIndex==index && !Presenter.Case.Session.Completed)
            {ResumeActive();return;}
            if(!IsHome && !ReturnHome())return;
            RefreshSaves(false);
            Action start=()=>StartLevel(index,string.IsNullOrEmpty(GameId)?Guid.NewGuid().ToString("N"):GameId);
            if(saves.Any(s=>s.Id==GameSaveStore.AutosaveId))
                AskReplace(start,"Start this file? It replaces the unfinished Autosave. Save a manual copy first if you want to return to it. Completed records are retained.");
            else start();
        }
        void StartLevel(int index,string gameId)
        {
            applying=true;
            try{GameId=gameId;Presenter.StartFreshFile(index,Code,GameId);HasActive=true;fingerprint="";HideHome();}
            finally{applying=false;}
            SaveNow();
        }
        void ContinueGame()
        {
            RefreshSaves(false);var auto=saves.FirstOrDefault(s=>s.Id==GameSaveStore.AutosaveId);
            if(auto!=null)LoadSave(auto);
        }
        void LoadSelected()
        {
            var selected=saves.FirstOrDefault(s=>s.Id==selectedId);if(selected==null)return;
            if(saves.Any(s=>s.Id==GameSaveStore.AutosaveId)&&selected.Id!=GameSaveStore.AutosaveId)
                AskReplace(()=>LoadSave(selected),"Load this manual save? It becomes the latest Autosave. The manual snapshot is kept. Save your current progress manually first if you need both.");
            else LoadSave(selected);
        }
        void LoadSave(GameSave save)
        {
            try
            {
                int index=Enumerable.Range(0,Presenter.FileCount).Where(i=>Presenter.FileAt(i).Definition.Id==save.Progress.Session.ScenarioId).DefaultIfEmpty(-1).First();
                if(index<0)throw new ArgumentException("This case is unavailable in this build.");
                var final=Presenter.RecordBook.Records.FirstOrDefault(r=>r.AttemptId==save.Progress.Session.AttemptId);
                // Validate before changing any live state. Completed records take precedence over older drafts.
                M2Investigation.Resume(Presenter.FileAt(index).CreateRuntimeCopy(),save.Progress,final);
                applying=true;
                try
                {
                    GameId=save.Progress.Session.GameId;Presenter.RestoreFile(index,save.Progress,final);HasActive=true;
                    SaveName.SetTextWithoutNotify(save.Name);fingerprint="";HideHome();
                }
                finally{applying=false;}
                if(final!=null && !Presenter.RecordBook.HasSavedAttempt(final.AttemptId))Presenter.RecordBook.Complete(final);
                SaveNow();
                Modern?.AfterCheckpointLoaded(save);
            }
            catch(Exception e){Message("Could not load this save. "+e.Message,true);}
        }
        public void ManualSave()
        {
            if(!HasActive||Presenter.Case.Session.ParticipantCode!=Code||Presenter.Case.Session.Completed)
            {Message("Start or load an unfinished investigation first.",true);return;}
            if(Modern!=null){Modern.BeginSave();return;}
            var save=Capture();
            if(!Store.SaveManual(save)){Message(Store.LastError,true);return;}
            selectedId=save.Id;RefreshSaves(false);page=Math.Max(0,saves.FindIndex(s=>s.Id==selectedId)/Entries.Length);Render();
            Message("Manual save created: "+save.Name+". Previous saves are retained.");
        }
        void Render()
        {
            page=Mathf.Clamp(page,0,Math.Max(0,(saves.Count-1)/Entries.Length));
            for(int i=0;i<Entries.Length;i++)
            {
                int n=page*Entries.Length+i;Entries[i].gameObject.SetActive(n<saves.Count);if(n>=saves.Count)continue;
                var save=saves[n];var s=save.Progress.Session;
                string kind=save.Id==GameSaveStore.AutosaveId?"AUTOSAVE":"MANUAL";
                string name=save.Name??"Investigation";if(name.Length>38)name=name.Substring(0,35)+"...";
                if(SaveEntries!=null&&i<SaveEntries.Length)SaveEntries[i].Bind(save);
                else Label(Entries[i],kind+"  /  "+name+"\n"+s.ScenarioId+"  /  "+DateTime.Parse(save.UpdatedUtc).ToLocalTime().ToString("dd MMM HH:mm:ss"));
                Entries[i].targetGraphic.color=save.Id==selectedId?new Color(.04f,.39f,.36f):new Color(.13f,.23f,.25f);
            }
            PageLabel.text=saves.Count==0?"No saved games yet.":saves.Count+" saves  /  page "+(page+1)+" of "+Math.Max(1,(saves.Count+Entries.Length-1)/Entries.Length);
            Previous.interactable=page>0;Next.interactable=(page+1)*Entries.Length<saves.Count;
            if(Continue!=null)Continue.interactable=saves.Any(s=>s.Id==GameSaveStore.AutosaveId);
            Load.interactable=saves.Any(s=>s.Id==selectedId);
            bool current=HasActive&&Presenter.Case.Session.ParticipantCode==Code;
            Return.interactable=current;SaveGame.interactable=current&&!Presenter.Case.Session.Completed;
            for(int i=0;i<Levels.Length;i++)
            {
                Levels[i].interactable=IsLevelUnlocked(i,Code);
                var scenario=Presenter.FileAt(i).Definition;
                Label(Levels[i],(i==0?"LEVEL 1":"PRACTICE "+i)+"  /  "+scenario.Accounts[0].Id+"\n"+
                    (Levels[i].interactable?scenario.Title:"Complete the previous file to unlock"));
            }
            int count=Presenter.RecordBook.Records.Count(r=>r.ParticipantCode==Code&&r.GameId==GameId);
            GameStatus.text="PLAYER "+Code+"  /  "+count+" completed records in this game\n"+
                "Autosave updates one slot. SAVE GAME creates a separate manual snapshot.";
            Modern?.RefreshState();
        }
        void QuitGame(){if(SaveBeforeQuit()){quitting=true;Application.Quit();}}
        bool SaveBeforeQuit()
        {
            Modern?.BeforeQuit();
            if(Presenter.RecordBook.PendingCount>0)Presenter.RecordBook.RetryPending();
            if(Presenter.RecordBook.PendingCount>0){Message("A result is not saved. Open Records and retry before quitting.",true);return false;}
            return SaveNow();
        }
        bool OnWantsToQuit()=>!ready||quitting||SaveBeforeQuit();
        void OnApplicationFocus(bool focus){if(!focus&&ready&&!IsHome)SaveNow();}
        void OnApplicationPause(bool pause){if(pause&&ready)SaveNow();}
        static void Label(Button button,string value)=>button.GetComponentInChildren<TMP_Text>(true).text=value;
        sealed class Codec:IGameSaveCodec
        {
            public string Encode(GameSave value)=>JsonUtility.ToJson(value,true);
            public GameSave Decode(string json)=>JsonUtility.FromJson<GameSave>(json);
        }
    }
}
