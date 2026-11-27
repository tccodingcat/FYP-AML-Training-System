using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    [DefaultExecutionOrder(110)]
    public sealed class M9Diagnostics:MonoBehaviour
    {
        public M9HomeMenu Home;
        Mouse pointer;Keyboard keys;string output;int checks,clicks;
        M2CasePresenter P=>Home.Presenter;
        Button HomeControl=>Home.HomeButtons[P.Desk.IsPanelOpen?1:0];
        IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();bool reload=args.Contains("--m9-reload");
            int index=Array.IndexOf(args,reload?"--m9-reload":"--m9-diagnostics");if(index<0)yield break;
            output=args[index+1];Directory.CreateDirectory(output);
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            pointer=InputSystem.AddDevice<Mouse>("M9Pointer");keys=InputSystem.AddDevice<Keyboard>("M9Keys");
            EventSystem.current.GetComponent<InputSystemUIInputModule>().actionsAsset.devices=new InputDevice[]{pointer,keys};
            var stack=new Stack<IEnumerator>();stack.Push(reload?Reload():Run());Exception error=null;
            while(stack.Count>0)
            {
                object step=null;
                try{var routine=stack.Peek();if(!routine.MoveNext()){stack.Pop();continue;}step=routine.Current;
                    if(step is IEnumerator child){stack.Push(child);continue;}}
                catch(Exception e){error=e;break;}
                yield return step;
            }
            string result=error==null?$"PASS {checks} checks, {clicks} pointer clicks, {Screen.width}x{Screen.height}":"FAIL "+error;
            File.WriteAllText(Path.Combine(output,reload?"reload-result.txt":"result.txt"),result);Debug.Log("[M9] "+result);
            Application.Quit(error==null?0:1);
        }
        IEnumerator Run()
        {
            yield return null;
            Check(Home.IsHome && !Home.HasActive && Home.Saves.Count==0,"launch at empty home");
            Check((Home.Continue==null||!Home.Continue.interactable) && !Home.Load.interactable && !Home.Levels[1].interactable,"empty state and level locks");
            if(Home.SaveEntries?.Length>0)Check(Home.Continue==null,"redundant continue autosave control removed");
            yield return Capture("home-empty");
            yield return Click(Home.Help);Check(Home.Shift.Guide.activeInHierarchy,"home guide opens");
            yield return Click(Home.Shift.Back);Check(Home.IsHome,"guide returns home");
            yield return Click(Home.NewGame);Check(!Home.IsHome&&Home.HasActive,"new game enters investigation");
            string attempt=P.Case.Session.AttemptId,game=P.Case.Session.GameId;
            yield return Click(P.BriefNotebook);yield return Type(P.Notes,"Draft one");
            yield return Click(HomeControl);
            Check(Home.Saves.Count==1 && Home.Saves[0].Id==GameSaveStore.AutosaveId,"one autosave after leaving");
            yield return Type(Home.SaveName,"Checkpoint one");yield return Click(Home.SaveGame);
            var manual=Home.Saves.Single(s=>s.Id!=GameSaveStore.AutosaveId);
            Check(manual.Progress.Draft.Notes=="Draft one","manual saves typed notes");
            if(Home.SaveEntries?.Length>0)yield return SaveManagement(manual.Id);
            yield return Click(Home.Return);
            P.OpenObject(DeskObjectKind.Notebook);yield return Type(P.Notes,"Draft two");
            P.OpenObject(DeskObjectKind.Computer);yield return Click(P.ExtendedDesk.LedgerTab);
            yield return Click(P.TransactionEvidence.SelectFiltered);yield return Click(P.ExtendedDesk.PinRow);
            Check(P.Case.PinnedTransactions.Count==35,"batch pins saved");
            P.Case.ToggleTransactionLink("rapid","T01");P.Case.ToggleTransactionLink("rapid","T02");P.RefreshEvidenceViews();
            yield return Click(P.ExtendedDesk.RequestsTab);yield return Click(P.ExtendedDesk.RequestChoices[0]);yield return Click(P.ExtendedDesk.SendRequest);
            Check(P.Case.Session.RequestRecords.Count==1,"request replied once");
            yield return Click(HomeControl);
            Check(Home.Saves.Count==2 && Home.Saves.Single(s=>s.Id==GameSaveStore.AutosaveId).Progress.Draft.Notes=="Draft two","auto updates same entry");
            Check(Home.Saves.Single(s=>s.Id==manual.Id).Progress.Draft.Notes=="Draft one","manual remains unchanged");
            for(int i=0;i<5;i++){yield return Type(Home.SaveName,"Extra "+i);yield return Click(Home.SaveGame);}
            Check(Home.Saves.Count==7 && Home.Next.interactable,"manual list paginates without slot cap");
            yield return Capture("manual-saves");
            yield return SelectSave(manual.Id);yield return Click(Home.Load);
            Check(Home.Confirmation.activeSelf,"manual load replacement confirmation");
            yield return Click(Home.Cancel);Check(Home.IsHome && P.Case.Notes=="Draft two","cancel preserves active draft");
            yield return Click(Home.Load);yield return Click(Home.Confirm);
            Check(P.Case.Notes=="Draft one" && P.Case.Session.AttemptId==attempt && P.Case.Action==null,"manual resumes same attempt and absent action");
            Check(P.Case.PinnedTransactions.Count==0,"old manual restores its own pin state");
            string blocked=Home.Store.AutosavePath("TEST-M4")+".tmp";
            Directory.CreateDirectory(blocked);P.Case.Notes="Unsaved change";
            Check(!Home.SaveNow() && !Home.ReturnHome() && !Home.IsHome,"failed autosave prevents leaving and reports failure");
            Check(Home.LastMessage.Contains("failed"),"failed save is visible");
            Directory.Delete(blocked);Check(Home.SaveNow(),"save retries successfully");
            P.Case.PinTransactions(new[]{"T01","T02"});P.Case.ToggleTransactionLink("rapid","T01");P.Case.ToggleTransactionLink("rapid","T02");
            P.Case.ToggleLink("profile","L1-E1");P.Case.TryRequest("support",out _);P.Case.Notes="Submitted draft";
            P.Case.ChooseAction(Disposition.Escalate);P.Submit();
            Check(P.Case.Session.Completed&&P.RecordBook.Count==1,"completed assessment saved separately");
            Check(Home.Store.List("TEST-M4").All(s=>s.Id!=GameSaveStore.AutosaveId),"completion removes unfinished autosave");
            yield return Click(HomeControl);Check(Home.Levels[1].interactable,"completed result unlocks next file");
            yield return Capture("home-completed");
            yield return SelectSave(manual.Id);yield return Click(Home.Load);
            Check(P.Case.Session.Completed && !P.Notes.interactable && P.Case.Notes=="Submitted draft","old manual opens durable final record read only");
            Check(P.RecordBook.Count==1,"loading final record cannot duplicate result");
            yield return Click(HomeControl);yield return Click(Home.Levels[1]);
            Check(P.FileIndex==1 && P.Case.Session.GameId==game,"level selection stays in game");
            P.Case.Notes="Practice autosave";Home.SaveNow();
            yield return Click(HomeControl);
            yield return Click(Home.NewGame);Check(Home.Confirmation.activeSelf,"new game warns about unfinished auto");
            yield return Click(Home.Cancel);Check(P.Case.Notes=="Practice autosave","cancel new game preserves draft");
            // Leave a rich unfinished main-file draft for a fresh-process readback.
            yield return SelectSave(manual.Id);yield return Click(Home.Load);yield return Click(Home.Confirm);
            yield return Click(HomeControl);yield return Click(Home.NewGame);
            if(Home.Confirmation.activeSelf)yield return Click(Home.Confirm);
            Check(!Home.IsHome && !Home.IsLevelUnlocked(1,"TEST-M4") && P.RecordBook.Count==1,"new game separates progression and keeps records");
            P.Case.Notes="Fresh process progress";P.Case.TryRequest("support",out _);
            P.Case.PinTransactions(new[]{"T01","T02"});P.Case.ToggleTransactionLink("rapid","T01");P.Case.ToggleTransactionLink("rapid","T02");
            P.OpenObject(DeskObjectKind.Computer);P.ShowComputerPage(M3DeskTools.LedgerPageId);
            P.ExtendedDesk.DirectionFilter.value=1;Home.SaveNow();
            yield return Click(HomeControl);
            File.WriteAllText(Path.Combine(output,"expected-attempt.txt"),P.Case.Session.AttemptId);
            Check(Home.Saves.Count==7,"one auto plus six explicit manual files only");
            yield return Click(Home.Records);
            Check(P.RecordBook.AllGames && P.RecordBook.AttemptDetail.text.Contains("ATTEMPT 1"),"records from earlier game remain accessible");
            yield return Capture("records-all-games");
            yield return Click(P.RecordBook.GameScope);
            Check(!P.RecordBook.AllGames && P.RecordBook.AttemptDetail.text.Contains("Complete the case"),"current new game keeps its records separate");
            yield return Click(HomeControl);
            yield return Capture("home-ready-reload");
        }
        IEnumerator Reload()
        {
            yield return null;
            Check(Home.IsHome && Home.Saves.Count==7 && P.RecordBook.Count==1,"fresh process finds one auto, six manual and separate final record");
            yield return SelectSave(GameSaveStore.AutosaveId);yield return Click(Home.Load);
            Check(P.Case.Notes=="Fresh process progress" && P.Case.Session.RequestRecords.Count==1,"fresh process restores notes and requests");
            Check(P.Case.PinnedTransactions.Count==2 && P.Case.HasTransactionLink("rapid","T01") && P.Case.HasTransactionLink("rapid","T02"),"fresh process restores pins and reason links");
            Check(P.ExtendedDesk.DirectionFilter.value==1,"fresh process restores ledger filters");
            P.ShowComputerPage(M3DeskTools.LedgerPageId);
            Check(!P.Case.Action.HasValue && !P.Case.Session.Completed,"fresh process preserves unfinished state");
            yield return Capture("reloaded-investigation");
            yield return Click(HomeControl);
            yield return Type(Home.Participant,"OTHER-PLAYER");yield return Click(Home.ApplyCode);
            Check(Home.Saves.Count==0 && !Home.Return.interactable && !Home.Levels[1].interactable,"player code keeps save list and progression separate");
            yield return Type(Home.Participant,"bad/code");yield return Click(Home.ApplyCode);
            Check(Home.LastMessage.Contains("letters"),"invalid participant explained");
            yield return Type(Home.Participant,"TEST-M4");yield return Click(Home.ApplyCode);
            Check(Home.Saves.Count==7,"original player saves retained");
            if(Home.SaveEntries?.Length>0)Check(Home.Saves.Any(s=>s.Name=="Renamed checkpoint") && !Home.Saves.Any(s=>s.Name=="Temporary delete"),"rename and deletion survive restart");
            yield return Capture("home-reloaded");
        }
        IEnumerator SelectSave(string id)
        {
            int index=Home.Saves.ToList().FindIndex(s=>s.Id==id);Check(index>=0,"save exists");
            while(Home.Previous.interactable)yield return Click(Home.Previous);
            for(int i=0;i<index/Home.Entries.Length;i++)yield return Click(Home.Next);
            yield return Click(Home.Entries[index%Home.Entries.Length]);
        }
        M10SaveEntry EntryFor(string id)=>Home.SaveEntries[Home.Saves.ToList().FindIndex(s=>s.Id==id)%Home.Entries.Length];
        IEnumerator SaveManagement(string manualId)
        {
            yield return SelectSave(manualId);var entry=EntryFor(manualId);
            yield return Click(entry.Edit);Check(entry.IsEditing&&Home.EditingEntry==entry,"click after title starts inline rename");
            yield return InlineText(entry.NameInput,"Renamed checkpoint");yield return Capture("rename-inline");yield return KeyPress(Key.Enter);
            Check(Home.EditingEntry==null && Home.Saves.Single(s=>s.Id==manualId).Name=="Renamed checkpoint" && Home.Saves.Count==2,"Enter renames same save");
            yield return Click(entry.Edit);yield return InlineText(entry.NameInput,"Do not keep");yield return KeyPress(Key.Escape);
            Check(Home.EditingEntry==null && Home.Saves.Single(s=>s.Id==manualId).Name=="Renamed checkpoint","Esc cancels rename");
            yield return Click(entry.Edit);yield return InlineText(entry.NameInput,"");yield return KeyPress(Key.Enter);
            Check(Home.LastMessage.Contains("Rename failed"),"empty title rejected visibly");yield return KeyPress(Key.Escape);
            yield return RightClick(Home.Entries[entry.Slot]);Check(Home.SaveContext.activeSelf,"right-click opens save actions");
            yield return Capture("save-context");yield return KeyPress(Key.Escape);Check(!Home.SaveContext.activeSelf,"Esc closes context menu");
            yield return RightClick(Home.Entries[entry.Slot]);yield return Click(Home.ContextDelete);
            Check(Home.Confirmation.activeSelf && Home.ConfirmHeading.text=="DELETE SAVE?","deletion asks confirmation");
            yield return Capture("delete-confirm");yield return Click(Home.Cancel);Check(Home.Saves.Count==2,"cancel delete preserves save");
            yield return Type(Home.SaveName,"Temporary delete");yield return Click(Home.SaveGame);
            string temporary=Home.Saves.Single(s=>s.Name=="Temporary delete").Id;yield return SelectSave(temporary);
            yield return RightClick(Home.Entries[EntryFor(temporary).Slot]);yield return Click(Home.ContextDelete);yield return Click(Home.Confirm);
            Check(Home.Saves.Count==2 && Home.Saves.All(s=>s.Id!=temporary),"confirmed delete removes only selected save");
            yield return SelectSave(GameSaveStore.AutosaveId);yield return RightClick(Home.Entries[EntryFor(GameSaveStore.AutosaveId).Slot]);
            yield return Click(Home.ContextDelete);yield return Click(Home.Confirm);
            Check(Home.Saves.Count==1 && Home.SaveNow() && Home.Store.List("TEST-M4").All(s=>s.Id!=GameSaveStore.AutosaveId),"deleted autosave stays deleted while on home");
            yield return Click(Home.Return);Check(Home.SaveNow(),"autosave resumes when returning to investigation");yield return Click(HomeControl);
            Check(Home.Saves.Count==2,"resuming restores one rolling auto slot");
            yield return SelectSave(GameSaveStore.AutosaveId);entry=EntryFor(GameSaveStore.AutosaveId);
            yield return Click(entry.Edit);yield return InlineText(entry.NameInput,"Current autosave");yield return KeyPress(Key.Enter);
            Check(Home.Saves.Single(s=>s.Id==GameSaveStore.AutosaveId).Name=="Current autosave","autosave title can be renamed without changing its kind");
        }
        IEnumerator InlineText(TMP_InputField field,string value)
        {
            yield return Click(field);field.ProcessEvent(new Event{type=EventType.KeyDown,keyCode=KeyCode.A,modifiers=EventModifiers.Control});
            field.ProcessEvent(new Event{type=EventType.KeyDown,keyCode=KeyCode.Backspace});
            foreach(char c in value)field.ProcessEvent(new Event{type=EventType.KeyDown,character=c});field.ForceLabelUpdate();yield return null;
            Check(field.text==value,"typed inline rename: expected '"+value+"', got '"+field.text+"'");
        }
        IEnumerator KeyPress(Key key)
        {
            InputSystem.QueueStateEvent(keys,new KeyboardState(key));yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState());yield return null;yield return null;
        }
        IEnumerator RightClick(Button control)
        {
            var rect=(RectTransform)control.transform;var local=rect.rect.center;local.y=rect.rect.yMin+rect.rect.height*.22f;
            var pos=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(local));
            var state=new MouseState{position=pos};InputSystem.QueueStateEvent(pointer,state);yield return null;
            InputSystem.QueueStateEvent(pointer,state.WithButton(MouseButton.Right));yield return null;
            InputSystem.QueueStateEvent(pointer,state.WithButton(MouseButton.Right,false));yield return null;yield return null;clicks++;
        }
        IEnumerator Type(TMP_InputField field,string value)
        {
            yield return Click(field);
            field.ProcessEvent(new Event{type=EventType.KeyDown,keyCode=KeyCode.A,modifiers=EventModifiers.Control});
            foreach(char c in value)field.ProcessEvent(new Event{type=EventType.KeyDown,character=c});
            field.DeactivateInputField();yield return null;Check(field.text==value,"typed text in "+field.name);
        }
        IEnumerator Click(UnityEngine.UI.Selectable control)
        {
            Check(control.isActiveAndEnabled&&control.IsInteractable(),"usable "+control.name);
            var rect=(RectTransform)control.transform;var pos=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
            var state=new MouseState{position=pos};InputSystem.QueueStateEvent(pointer,state);yield return null;
            InputSystem.QueueStateEvent(pointer,state.WithButton(MouseButton.Left));yield return null;
            InputSystem.QueueStateEvent(pointer,state.WithButton(MouseButton.Left,false));yield return null;yield return null;clicks++;
        }
        IEnumerator Capture(string name)
        {
            Canvas.ForceUpdateCanvases();yield return new WaitForEndOfFrame();
            if(Home.IsHome)CheckNoOverlap(Home.Entries.Concat(new[]{Home.Previous,Home.Next,Home.SaveGame}).Where(b=>b.gameObject.activeInHierarchy).ToArray());
            else if(P.Desk.IsPanelOpen)CheckNoOverlap(new[]{Home.HomeButtons[1],Home.SaveButtons[1],P.Desk.CloseButton,Home.Shift.ReaderHelp});
            var root=Home.IsHome?Home.Root:P.Desk.Overlay;
            foreach(var text in root.GetComponentsInChildren<TMP_Text>())
                Check(!text.isTextOverflowing,"text fits "+text.name);
            var frame=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(output,name+".png"),frame.EncodeToPNG());
            var pixels=frame.GetPixels32();int visible=0;for(int i=0;i<pixels.Length;i+=997)if(pixels[i].r+pixels[i].g+pixels[i].b>90)visible++;
            Destroy(frame);Check(visible>20,"rendered capture "+name);
        }
        void CheckNoOverlap(Button[] controls)
        {
            Rect Bounds(Button b)
            {
                var corners=new Vector3[4];((RectTransform)b.transform).GetWorldCorners(corners);
                var min=RectTransformUtility.WorldToScreenPoint(null,corners[0]);var max=RectTransformUtility.WorldToScreenPoint(null,corners[2]);
                return Rect.MinMaxRect(min.x,min.y,max.x,max.y);
            }
            for(int i=0;i<controls.Length;i++)for(int j=i+1;j<controls.Length;j++)
                Check(!Bounds(controls[i]).Overlaps(Bounds(controls[j])),"controls do not overlap: "+controls[i].name+" / "+controls[j].name);
        }
        void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks++;}
    }
}
