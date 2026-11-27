using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using Button=UnityEngine.UI.Button;

namespace AmlTrainer.Unity
{
    [DefaultExecutionOrder(120)]
    public sealed class M11Diagnostics:MonoBehaviour
    {
        public M11HomeShell Shell;
        M9HomeMenu Home=>Shell.Home;M2CasePresenter P=>Home.Presenter;
        Mouse mouse;Keyboard keyboard;string output;int checks,clicks;
        IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();bool reload=args.Contains("--m9-reload");int arg=Array.IndexOf(args,reload?"--m9-reload":"--m9-diagnostics");if(arg<0)yield break;
            output=args[arg+1];Directory.CreateDirectory(output);InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            mouse=InputSystem.AddDevice<Mouse>("M11Pointer");keyboard=InputSystem.AddDevice<Keyboard>("M11Keys");
            EventSystem.current.GetComponent<InputSystemUIInputModule>().actionsAsset.devices=new InputDevice[]{mouse,keyboard};
            var stack=new Stack<IEnumerator>();stack.Push(reload?Reload():Run());Exception error=null;
            while(stack.Count>0)
            {
                object step=null;try{var routine=stack.Peek();if(!routine.MoveNext()){stack.Pop();continue;}step=routine.Current;if(step is IEnumerator child){stack.Push(child);continue;}}
                catch(Exception e){error=e;break;}yield return step;
            }
            string result=error==null?"PASS "+checks+" checks, "+clicks+" virtual pointer clicks, "+Screen.width+"x"+Screen.height:"FAIL "+error;
            File.WriteAllText(Path.Combine(output,reload?"reload-result.txt":"result.txt"),result);Debug.Log("[M11] "+result);
            if(error!=null){Destroy(Home);yield return null;} // A deliberately failed persistence fixture must not veto test shutdown.
            Application.Quit(error==null?0:1);
        }
        IEnumerator Run()
        {
            yield return Settled();
            Check(Shell.Ready&&Home.IsHome&&!Home.HasActive,"empty launch stays session-independent");
            Check(Shell.HomeActions.Length==4&&Shell.SlotPanel.Cards.Length==8,"four Home actions and exactly eight cards");
            Check(P.GetComponentsInChildren<M10SaveEntry>(true).Length==0,"M11 scene has no rename entry components");
            Check(FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length==1,"one EventSystem");
            string attempt=P.Case.Session.AttemptId;var empty=Hashes();
            yield return Capture("home-empty");yield return Click(Shell.HomeActions[1]);
            Check(Shell.SlotPanel.Cards.All(c=>!c.Select.interactable)&&!Shell.SlotPanel.Load.interactable,"empty slots cannot select or load");
            Check(!Shell.SlotPanel.Full.gameObject.activeSelf||Shell.SlotPanel.Full.text=="","no empty full warning");yield return Capture("slots-empty");
            yield return Click(Shell.SlotPanel.Back);yield return Click(Shell.HomeActions[2]);
            Check(!Home.HasActive&&P.Case.Session.AttemptId==attempt&&Shell.History.Visible.Count==0,"empty Records does not start or restore a case");
            yield return Click(Shell.RecordsBack);yield return Click(Shell.HomeActions[3]);
            Check(!Shell.Settings.Value.ReduceMotion&&Shell.Settings.DisplayOverridden&&!Screen.fullScreen,"default settings and CLI window precedence");
            yield return Capture("settings-default");yield return Click(Shell.SettingsBack);
            Same(empty,Hashes(),"healthy Home/Slots/Records/Settings browsing writes nothing");
            Check(!File.Exists(Path.Combine(P.RecordBook.DataRoot,"settings.json"))&&!Directory.Exists(Path.Combine(P.RecordBook.DataRoot,"SaveSlots")),"lazy settings and index have no read side effects");
            // Defaults are checked above; run the main interaction suite in each requested mode.
            Shell.Settings.Value.ReduceMotion=!Environment.GetCommandLineArgs().Contains("--m11-motion-on");Shell.Motion.CancelAndFinish();
            SeedRecords();P.RecordBook.RefreshSavedRecords();
            yield return Click(Shell.HomeActions[2]);
            Check(Shell.History.Visible.Count==2&&Shell.History.GameFilter.options[0].text=="All Games"&&Shell.History.CaseFilter.options[0].text=="All Cases","Records defaults all games/all cases");
            Check(Shell.History.Visible.Any(r=>string.IsNullOrEmpty(r.GameId))&&Shell.History.GameFilter.options.Any(o=>o.text=="Earlier records"),"earlier record without GameId remains accessible");
            Check(!Home.HasActive&&P.Case.Session.AttemptId==attempt,"populated Records is independent of active session");
            var beforeRecords=Hashes();yield return Capture("records-all-games");
            Shell.History.GameFilter.value=1;yield return null;Check(Shell.History.Selected.Result.Total==73&&Shell.History.Detail.text.Contains("M6.0")&&Shell.History.Detail.text.Contains("Saved feedback"),"legacy record displays original score/version/feedback");
            Same(beforeRecords,Hashes(),"record filters are read-only");
            yield return Click(Shell.History.Export);var comparison=new LocalStorage(P.RecordBook.AttemptsPath,new RecordCodec());comparison.Load();
            Check(File.ReadAllText(Path.Combine(P.RecordBook.LastExport,"attempts.csv"))==comparison.ExportCsv(),"M11 export is identical to legacy LocalStorage CSV");
            yield return Click(Shell.RecordsBack);
            SeedManuals();Home.RefreshCheckpoints();
            var initial=Shell.Slots.Read(Shell.Code);Check(initial.Count==7&&initial.Full&&initial.Older.Count==3,"ten legacy manual saves map seven plus visible three older");
            var untouched=Hashes();yield return Click(Shell.HomeActions[1]);yield return Capture("slots-full");CheckGrid();
            yield return Click(Shell.SlotPanel.Cards[3].Select);yield return Click(Shell.SlotPanel.Older);
            Check(!Shell.SlotPanel.OlderLoad.interactable&&Shell.SlotPanel.SelectedId=="","entering Older clears hidden main-grid selection");
            Check(Shell.SlotPanel.OlderRows.Count(c=>c.gameObject.activeSelf)==3,"all overflow entries visible");
            yield return Capture("older-saves");Same(untouched,Hashes(),"slot browsing with legacy overflow writes nothing");
            var older=Shell.SlotPanel.OlderRows[0];string olderId=older.Save.Id;
            yield return Click(older.Select);Check(Shell.SlotPanel.SelectedId==olderId,"older card is selectable");
            yield return Click(Shell.SlotPanel.OlderLoad);
            Check(!Home.IsHome&&Home.HasActive&&P.Case.Notes=="Rich legacy draft"&&!P.Case.Action.HasValue,"older checkpoint loads unchanged unfinished draft");
            Check(P.Case.PinnedTransactions.Count==2&&P.Case.HasTransactionLink("rapid","T01")&&P.Case.Session.RequestRecords.Count==1,"load restores pins, links and request");
            Check(P.ExtendedDesk.DirectionFilter.value==1,"load restores ledger filter");yield return Capture("loaded-investigation");
            var deskSave=Home.SaveButtons[P.Desk.IsPanelOpen?1:0];yield return Click(deskSave);yield return KeyPress(Key.Escape);
            Check(!Shell.BlockAutoSave&&!Home.IsHome&&EventSystem.current.currentSelectedGameObject==deskSave.gameObject,"Escape from desk save selector restores the desk Save control");
            yield return Click(Home.HomeButtons[P.Desk.IsPanelOpen?1:0]);yield return Click(Shell.HomeActions[1]);
            Check(Shell.SlotPanel.View.Count==8,"autosave fills eighth card after load");
            Check(Shell.SlotPanel.SaveCurrent.GetComponentInChildren<TMP_Text>(true).text=="OVERWRITE SAVE"&&Home.SaveButtons.All(b=>b.GetComponentInChildren<TMP_Text>(true).text=="OVERWRITE SAVE"),"full manual slots label every save action as overwrite");
            yield return Click(Shell.SlotPanel.Cards[3].Select);yield return Click(Shell.SlotPanel.Load);Check(Home.Confirmation.activeSelf,"manual load asks before replacing Autosave");
            yield return Capture("load-warning");
            yield return KeyPress(Key.Escape);Check(!Home.Confirmation.activeSelf&&Shell.SlotPanel.Root.activeInHierarchy&&!Shell.HomePage.activeSelf,"one Escape dismisses only the load warning");
            Check(EventSystem.current.currentSelectedGameObject==Shell.SlotPanel.Back.gameObject,"cancel legacy warning restores visible keyboard focus");
            var beforeCancel=Hashes();yield return Click(Shell.SlotPanel.SaveCurrent);
            Check(Shell.SelectorRoot.activeInHierarchy&&Shell.OverwriteCards.All(c=>c.Number>=1&&c.Number<=7&&c.Save.Id!=GameSaveStore.AutosaveId),"full save offers only seven manual targets");
            yield return Capture("overwrite-select");yield return Click(Shell.SelectorCancel);Same(beforeCancel,Hashes(),"selector cancellation writes nothing");
            Check(EventSystem.current.currentSelectedGameObject==Shell.SlotPanel.Back.gameObject,"cancel M11 selector restores keyboard focus");
            yield return KeyPress(Key.RightArrow);Check(EventSystem.current.currentSelectedGameObject!=Shell.SlotPanel.Back.gameObject&&EventSystem.current.currentSelectedGameObject.activeInHierarchy,"keyboard navigation works after selector cancellation");
            yield return Click(Shell.SlotPanel.SaveCurrent);string id=Shell.OverwriteCards[2].Save.Id;yield return Click(Shell.OverwriteCards[2].Select);
            Check(Shell.DialogHeading.text=="Replace Save 3?"&&Shell.DialogBody.text.Contains("findings")&&Shell.DialogBody.text.Contains("Legacy checkpoint"),"overwrite confirmation identifies target and progress");
            yield return Capture("overwrite-confirm");yield return Click(Shell.DialogCancel);Check(Shell.SelectorRoot.activeInHierarchy,"cancel confirmation returns to selector");
            yield return Click(Shell.SelectorCancel);Same(beforeCancel,Hashes(),"overwrite confirmation cancellation writes nothing");
            yield return Click(Shell.SlotPanel.SaveCurrent);yield return Click(Shell.OverwriteCards[2].Select);yield return Click(Shell.DialogConfirm);
            Check(Shell.Slots.Read(Shell.Code).Entries[3].Save.Id==id&&Shell.Slots.Read(Shell.Code).Entries[3].Save.Name=="Save 3","confirmed overwrite preserves target ID and canonical title");
            Check(Home.Saves.Count==11,"overwrite does not allocate a new GUID");
            var afterOverwrite=Hashes();foreach(var pair in beforeCancel.Where(p=>p.Key.Contains("Saves")&&!p.Key.Contains("SaveSlots")&&!p.Key.Contains(id)))Check(afterOverwrite.TryGetValue(pair.Key,out var value)&&pair.Value==value,"unrelated checkpoint bytes preserved");
            var deleteCard=Shell.SlotPanel.Cards[2];string deleted=deleteCard.Save.Id;yield return Click(deleteCard.Select,true);
            Check(Shell.ContextRoot.activeInHierarchy,"right click opens context actions");yield return Capture("save-context");yield return Click(Shell.ContextDelete);
            Check(Shell.DialogHeading.text.StartsWith("Delete"),"delete asks explicit confirmation");var cancelDelete=Hashes();yield return Click(Shell.DialogCancel);Same(cancelDelete,Hashes(),"delete cancellation preserves bytes");
            yield return Click(deleteCard.Select,true);yield return Click(Shell.ContextDelete);yield return Click(Shell.DialogConfirm);
            Check(Home.Saves.All(s=>s.Id!=deleted)&&Shell.SlotPanel.View.Older.Count==2,"confirmed deletion backfills overflow without hiding it");
            // Delete the final overflow entry through its real context menu. Returning from
            // an empty Older page must also update the motion target and interaction groups.
            yield return Click(Shell.SlotPanel.Older);
            while(Shell.SlotPanel.View.Older.Count>0)
            {
                string oldId=Shell.SlotPanel.OlderRows[0].Save.Id;yield return Click(Shell.SlotPanel.OlderRows[0].Select,true);
                yield return Click(Shell.ContextDelete);yield return Click(Shell.DialogConfirm);
                Check(Home.Saves.All(s=>s.Id!=oldId),"confirmed Older deletion removes only its checkpoint");
            }
            Check(Shell.SlotPanel.Root.activeInHierarchy&&Shell.SlotPanel.Back.IsInteractable(),"last Older deletion returns to an interactive main slot grid");
            var view=Shell.Slots.Read(Shell.Code);string freeId=view.Entries[6].Save.Id;Check(Shell.Slots.Delete(Shell.Code,freeId).Success,"free manual slot");Home.RefreshCheckpoints();
            yield return Settled(); // The model changes immediately; the replacement card cross-fade completes before inspecting its control.
            Check(!Shell.SlotPanel.View.Full&&!Shell.SlotPanel.Cards[6].Select.interactable,"deleting a slot removes full state and yields nonselectable empty");
            Check(Shell.SlotPanel.SaveCurrent.GetComponentInChildren<TMP_Text>(true).text=="SAVE CURRENT"&&Home.SaveButtons.All(b=>b.GetComponentInChildren<TMP_Text>(true).text=="SAVE GAME"),"free slot restores ordinary save labels");
            yield return Click(Shell.SlotPanel.SaveCurrent);Check(Shell.SlotPanel.View.Entries[6].Save!=null&&Shell.SlotPanel.View.Entries[6].Save.Name=="Save 6","save uses lowest empty slot");
            yield return Click(Shell.SlotPanel.Back);yield return Click(Shell.HomeActions[3]);if(!Shell.Settings.Value.ReduceMotion)yield return Click(Shell.Settings.Motion);
            else {yield return Click(Shell.Settings.Motion);yield return Click(Shell.Settings.Motion);}
            Check(Shell.Settings.Value.ReduceMotion&&File.Exists(Path.Combine(P.RecordBook.DataRoot,"settings.json")),"explicit Reduce Motion change persists");
            yield return Click(Shell.SettingsBack);Check(!Shell.IsAnimating,"reduced motion finishes immediately");
            var slotRect=(RectTransform)Shell.SlotPanel.Root.transform;Vector2 slotPose=slotRect.anchoredPosition;
            Shell.OpenSlots();Check(!Shell.IsAnimating&&slotRect.anchoredPosition==slotPose&&slotRect.localScale==Vector3.one,"Reduce Motion has zero slide/scale at open");
            yield return null;Check(slotRect.anchoredPosition==slotPose&&slotRect.localScale==Vector3.one,"Reduce Motion retains exact authored pose");Shell.ShowHome();
            // Animation at timeScale zero, cancellation, and rapid reopening all use unscaled time.
            yield return Click(Shell.HomeActions[3]);yield return Click(Shell.Settings.Motion);Time.timeScale=0;
            Shell.ShowHome();Shell.OpenSlots();Shell.ShowHome();yield return Settled();Check(Shell.HomePage.activeSelf&&!Shell.SlotPanel.Root.activeSelf,"rapid transitions end on requested page while paused");Time.timeScale=1;
            yield return Click(Shell.HomeActions[3]);yield return Click(Shell.Settings.Motion);yield return Capture("settings-reduced");yield return Click(Shell.SettingsBack);
            Check(Home.ReturnHome(),"return home before reload checkpoint");Home.LoadCheckpoint(GameSaveStore.AutosaveId);yield return null;
            string blocked=Path.Combine(P.RecordBook.AttemptsPath,P.Case.Session.AttemptId+".json.tmp");Directory.CreateDirectory(blocked);
            P.Case.ChooseAction(Disposition.Escalate);P.Submit();yield return null;
            Check(P.Case.Session.Completed&&P.RecordBook.PendingCount==1&&!Home.ReturnHome()&&!Home.IsLevelUnlocked(1,Shell.Code),"failed final record stays in memory and blocks leaving/unlock");
            Check(Shell.RetryResult.gameObject.activeInHierarchy&&!P.RecordBook.RecordsTab.gameObject.activeSelf,"M11 feedback has a reachable retry while desk Records tab is hidden");
            yield return Capture("result-save-failed");yield return Click(Shell.RetryResult);Check(P.RecordBook.PendingCount==1,"failed retry retains pending result");
            Directory.Delete(blocked);yield return Click(Shell.RetryResult);Check(P.RecordBook.PendingCount==0&&Home.IsLevelUnlocked(1,Shell.Code),"successful feedback retry persists record and unlocks next file");
            int rawTotal=P.Case.Session.Result.Total;Check(Home.ReturnHome(),"saved result permits Home");yield return Settled();
            Home.LoadCheckpoint(id);yield return null;Check(P.Case.Session.Completed&&P.Case.Session.Result.Total==rawTotal&&!P.Notes.interactable&&P.RecordBook.Count==3,"completed record takes precedence over an older manual draft without recalculation");
            Check(Home.ReturnHome(),"completed checkpoint returns Home");yield return Settled();
            yield return Click(Shell.HomeActions[0]);if(Home.Confirmation.activeSelf)yield return Click(Home.Confirm);
            P.Case.TryRequest("support",out _);P.Case.PinTransactions(new[]{"T01","T02"});P.Case.ToggleTransactionLink("rapid","T01");P.Case.ToggleTransactionLink("rapid","T02");P.ExtendedDesk.DirectionFilter.value=1;
            P.Case.Notes="M11 fresh process progress";P.OpenObject(DeskObjectKind.Computer);P.ShowComputerPage(M3DeskTools.LedgerPageId);Home.SaveNow();Home.ReturnHome();yield return Settled();
            File.WriteAllText(Path.Combine(output,"expected-attempt.txt"),P.Case.Session.AttemptId);
            yield return Capture("home-ready-reload");
        }
        IEnumerator Reload()
        {
            yield return Settled();Check(Home.IsHome&&!Home.HasActive&&Shell.Settings.Value.ReduceMotion,"fresh process starts Home with saved comfort preference");
            if(Environment.GetCommandLineArgs().Contains("--m11-recovery"))
            {
                string auto=Home.Store.AutosavePath(Shell.Code);using(var sha=SHA256.Create())Check(Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(auto)))==File.ReadAllText(Path.Combine(output,"expected-recovery-auto.sha")),"existing corrupt-save recovery restores exact backup bytes at startup");
                var sidecar=new SaveSlotIndexStore(P.RecordBook.DataRoot,Shell.Codec);Check(File.ReadAllText(sidecar.PathFor(Shell.Code))=="{broken","index backup is read without repairing corrupt primary");
            }
            Check(Shell.Settings.DisplayOverridden&&!Screen.fullScreen,"CLI window options still win on reload");
            if(Environment.GetCommandLineArgs().Contains("--m11-motion-on"))Shell.Settings.Value.ReduceMotion=false;
            Check(P.RecordBook.Count==3&&Shell.Slots.Read(Shell.Code).Count==8,"fresh process discovers slots and raw records");
            var healthy=Hashes();yield return Click(Shell.HomeActions[2]);Check(Shell.History.Visible.Count==3&&!Home.HasActive,"fresh Records still independent");yield return Click(Shell.RecordsBack);Same(healthy,Hashes(),"reload healthy browsing does not write");
            yield return Click(Shell.HomeActions[1]);yield return Click(Shell.SlotPanel.Cards[0].Select);yield return Click(Shell.SlotPanel.Load);
            Check(P.Case.Notes=="M11 fresh process progress"&&P.Case.PinnedTransactions.Count==2&&P.Case.Session.RequestRecords.Count==1,"fresh process restores rich autosave");
            Check(P.ExtendedDesk.DirectionFilter.value==1&&!P.Case.Action.HasValue,"fresh process preserves view and absent action");
            Check(P.Case.Session.AttemptId==File.ReadAllText(Path.Combine(output,"expected-attempt.txt")),"attempt identity preserved across process");
            yield return Capture("reloaded-investigation");yield return Click(Home.HomeButtons[P.Desk.IsPanelOpen?1:0]);yield return Capture("home-reloaded");
        }
        void SeedManuals()
        {
            for(int i=0;i<10;i++)
            {
                var investigation=new M2Investigation(P.FileAt(0).CreateRuntimeCopy(),Shell.Code);investigation.Session.GameId=Guid.NewGuid().ToString("N");
                investigation.Notes="Rich legacy draft";investigation.TryRequest("support",out _);investigation.PinTransactions(new[]{"T01","T02"});
                investigation.ToggleTransactionLink("rapid","T01");investigation.ToggleTransactionLink("rapid","T02");
                var save=GameSave.Create(investigation,"Legacy checkpoint "+i+" "+new string('X',44));save.Progress.View.ComputerPage=M3DeskTools.LedgerPageId;save.Progress.View.Direction=1;
                Check(Home.Store.SaveManual(save),"seed legacy manual");
            }
        }
        sealed class RecordCodec:IRecordCodec{public string Encode(InvestigationSession s)=>JsonUtility.ToJson(s,true);public InvestigationSession Decode(string s)=>JsonUtility.FromJson<InvestigationSession>(s);}
        void SeedRecords()
        {
            var store=new LocalStorage(P.RecordBook.AttemptsPath,new RecordCodec());for(int i=0;i<2;i++)
            {
                var m=new M2Investigation(P.FileAt(i).CreateRuntimeCopy(),Shell.Code);var s=m.Session;s.GameId=i==0?"":Guid.NewGuid().ToString("N");s.Completed=true;s.CompletedUtc=DateTime.UtcNow.ToString("o");
                s.Submission=new DecisionSubmission();s.Result=new EvaluationResult{EvidenceScore=20,ReasonScore=18,ActionScore=20,PairScore=15,Total=73,Feedback=new List<string>{"Original saved feedback"}};
                if(i==0){s.RuleVersion="M6.0";s.ScenarioVersion="M6.0";}Check(store.Save(s),"seed raw completed record");
                if(i==0){string path=Path.Combine(P.RecordBook.AttemptsPath,s.AttemptId+".json");string json=File.ReadAllText(path);json=json.Replace("\"GameId\": \"\",","");File.WriteAllText(path,json);File.WriteAllText(path+".bak",json);}
            }
        }
        Dictionary<string,string> Hashes()
        {
            var root=P.RecordBook.DataRoot;if(!Directory.Exists(root))return new Dictionary<string,string>();
            return Directory.GetFiles(root,"*",SearchOption.AllDirectories).Where(f=>!f.Contains(Path.DirectorySeparatorChar+"Exports"+Path.DirectorySeparatorChar)).ToDictionary(f=>f,f=>{using(var hash=SHA256.Create())return Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(f)));});
        }
        void Same(Dictionary<string,string> a,Dictionary<string,string> b,string label)=>Check(a.Count==b.Count&&a.All(p=>b.TryGetValue(p.Key,out var v)&&v==p.Value),label);
        IEnumerator Settled()
        {
            // The first rendered frame can spend seconds warming shaders. Allow the animation
            // coroutine to resume before evaluating its completion, rather than timing that stall.
            int frames=0;yield return null;while(Shell.IsAnimating&&frames++<180)yield return null;
            Check(!Shell.IsAnimating,"transition completed within frame guard; elapsed="+Shell.Motion.TransitionElapsed+" active="+Shell.Motion.isActiveAndEnabled);yield return null;
        }
        IEnumerator Click(UnityEngine.UI.Selectable control,bool right=false)
        {
            yield return Settled();Check(control.isActiveAndEnabled&&control.IsInteractable(),"usable "+control.name);
            var rect=(RectTransform)control.transform;var point=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
            var state=new MouseState{position=point};InputSystem.QueueStateEvent(mouse,state);yield return null;
            InputSystem.QueueStateEvent(mouse,state.WithButton(right?MouseButton.Right:MouseButton.Left));yield return null;
            InputSystem.QueueStateEvent(mouse,state.WithButton(right?MouseButton.Right:MouseButton.Left,false));yield return null;yield return null;clicks++;yield return Settled();
        }
        IEnumerator KeyPress(Key key)
        {
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;yield return null;yield return Settled();
        }
        IEnumerator Capture(string name)
        {
            yield return Settled();Canvas.ForceUpdateCanvases();yield return new WaitForEndOfFrame();
            foreach(var text in Home.Root.GetComponentsInChildren<TMP_Text>().Where(t=>t.transform.IsChildOf(Shell.HomePage.transform)||t.transform.IsChildOf(Shell.SlotPanel.Root.transform)||t.transform.IsChildOf(Shell.SettingsRoot.transform)))
                Check(!text.isTextOverflowing,"text fits "+text.name);
            var image=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,name+".png"),image.EncodeToPNG());var pixels=image.GetPixels32();int visible=0;for(int i=0;i<pixels.Length;i+=997)if(pixels[i].r+pixels[i].g+pixels[i].b>90)visible++;Destroy(image);Check(visible>20,"nonblank capture "+name);
        }
        void CheckGrid()
        {
            var bounds=new List<Rect>();foreach(var card in Shell.SlotPanel.Cards)
            {var corners=new Vector3[4];((RectTransform)card.transform).GetWorldCorners(corners);var r=Rect.MinMaxRect(corners[0].x,corners[0].y,corners[2].x,corners[2].y);Check(r.xMin>=0&&r.xMax<=Screen.width&&r.yMin>=0&&r.yMax<=Screen.height,"card within screen");foreach(var previous in bounds)Check(!r.Overlaps(previous),"cards do not overlap");bounds.Add(r);}
        }
        void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks++;}
    }
}
