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
    [DefaultExecutionOrder(130)]
    public sealed class M12Diagnostics:MonoBehaviour
    {
        public M12DeskFocus Focus;
        M2CasePresenter P=>Focus.Presenter;M1DeskController Desk=>P.Desk;M9HomeMenu Home=>P.HomeMenu;M11HomeShell Shell=>Home.Modern;
        Mouse mouse;Keyboard keys;string output;int checks,clicks;
        M12PointerTrace pointerTrace;
        void Update(){if(mouse!=null){pointerTrace?.Sample("Update/before-current");mouse.MakeCurrent();keys.MakeCurrent();pointerTrace?.Sample("Update/after-current");}} // Test-only device ownership for the legacy world-pointer reader.
        void LateUpdate(){pointerTrace?.Sample("LateUpdate/after-desk");}
        IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();bool reload=args.Contains("--m9-reload");int arg=Array.IndexOf(args,reload?"--m9-reload":"--m9-diagnostics");if(arg<0)yield break;
            output=args[arg+1];Directory.CreateDirectory(output);InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            mouse=InputSystem.AddDevice<Mouse>("M12Pointer");keys=InputSystem.AddDevice<Keyboard>("M12Keys");
            bool reference=args.Contains("--m12-pointer-reference");
            if(reference||args.Contains("--m12-pointer-trace"))pointerTrace=new M12PointerTrace(Focus,mouse,output,reference);
            EventSystem.current.GetComponent<InputSystemUIInputModule>().actionsAsset.devices=new InputDevice[]{mouse,keys};
            var stack=new Stack<IEnumerator>();stack.Push(reload?Reload():args.Contains("--r1-restore-checks")?RestoreContracts():Run());Exception error=null;
            while(stack.Count>0){object step=null;try{var routine=stack.Peek();if(!routine.MoveNext()){stack.Pop();continue;}step=routine.Current;if(step is IEnumerator child){stack.Push(child);continue;}}catch(Exception e){error=e;break;}yield return step;}
            string result=error==null?"PASS "+checks+" checks / "+clicks+" virtual clicks / "+Screen.width+"x"+Screen.height:"FAIL "+error;
            if(error!=null){try{pointerTrace?.Failure(error);}catch(Exception traceError){Debug.LogError("[M12_TRACE_ERROR] "+traceError);}}
            File.WriteAllText(Path.Combine(output,reload?"reload-result.txt":"result.txt"),result);Debug.Log("[M12] "+result);
            if(error!=null){Destroy(Home);yield return null;}Application.Quit(error==null?0:1);
        }
        IEnumerator Run()
        {
            yield return Settled();Check(Home.IsHome&&!Home.HasActive&&Focus.Flow.Phase==M12FocusPhase.DeskIdle,"M12 starts at Home with idle camera");CameraIdle();
            bool reduced=!Environment.GetCommandLineArgs().Contains("--m12-motion-on");Shell.Settings.Value.ReduceMotion=reduced;Shell.Motion.PreferenceChanged();
            yield return Click(Shell.HomeActions[0]);Check(Desk.CurrentObject==DeskObjectKind.Computer,"New Game opens live Computer");Stable(DeskObjectKind.Computer);yield return Capture("computer-brief");
            yield return Click(Desk.CloseButton);CameraIdle();Check(Desk.DeskHud.alpha==1,"desk header and prompt return after close");yield return Capture("desk");
            // Direct boundary checks happen synchronously, independent of shader/frame stalls.
            if(!reduced)
            {
                Focus.Open(DeskObjectKind.Computer);int opened=Desk.OpenCount;Check(Focus.IsAnimating&&!Home.Shift.ReadingGroup.interactable,"opening locks reader before any frame");
                Focus.Open(DeskObjectKind.Computer);Focus.Open(DeskObjectKind.Folder);Check(Desk.OpenCount==opened,"duplicate/busy requests do not open twice");
                yield return PressKey(Key.Escape);yield return Settled();Check(!Desk.IsPanelOpen,"Escape mid-opening safely closes");CameraIdle();
            }
            foreach(var kind in new[]{DeskObjectKind.Folder,DeskObjectKind.Notebook})
            {
                Focus.Open(kind);yield return null;yield return null;yield return TransitionCapture(kind.ToString().ToLowerInvariant()+"-opening");yield return Settled();
                Check(P.Notes.transform.localScale==Vector3.one&&P.FolderBody.transform.localScale==Vector3.one,"opening never scales live text/input transforms");
                Focus.Close();yield return Settled();
            }
            Focus.Open(DeskObjectKind.Folder);Check(Home.ReturnHome(),"Home during opening safely stabilizes its snapshot");yield return Settled();CameraIdle();
            Home.LoadCheckpoint(GameSaveStore.AutosaveId);yield return Settled();Stable(DeskObjectKind.Folder);
            Focus.Close();Home.LoadCheckpoint(GameSaveStore.AutosaveId);yield return Settled();Stable(DeskObjectKind.Folder);
            Focus.Close();yield return Settled();
            foreach(var kind in new[]{DeskObjectKind.Computer,DeskObjectKind.Folder,DeskObjectKind.Notebook})
            {
                yield return World(kind);Stable(kind);yield return Capture(kind.ToString().ToLowerInvariant()+"-open");
                if(reduced)CameraIdle();else Check(Vector3.Distance(Desk.ViewCamera.transform.position,Focus.IdlePosition)>.01f&&Vector3.Distance(Desk.ViewCamera.transform.position,Focus.IdlePosition)<=.221f,"short bounded focus push");
                yield return PressKey(Key.Escape);yield return Settled();Check(!Desk.IsPanelOpen,"Escape closes "+kind);CameraIdle();
            }
            yield return World(DeskObjectKind.Computer);yield return Click(P.ExtendedDesk.LedgerTab);
            yield return Click(Home.Shift.ReaderHelp);Check(Home.Shift.Guide.activeSelf,"focused Guide opens");yield return PressKey(Key.Escape);Check(!Home.Shift.Guide.activeSelf&&Desk.IsPanelOpen,"Guide consumes Escape before reader");
            yield return Click(P.TransactionEvidence.SelectFiltered);yield return Click(P.ExtendedDesk.PinRow);
            Check(P.Case.PinnedTransactions.Count==P.Case.Scenario.Transactions.Count,"live batch pin behavior retained");
            P.ExtendedDesk.LedgerScroll.verticalNormalizedPosition=0;yield return null;yield return Capture("transactions-bottom");
            Check(Bounds(P.ExtendedDesk.LedgerScroll.transform).yMin-Bounds(P.ExtendedDesk.RangeLabel.transform).yMax>=8,"ledger footer has visible separation");
            yield return Click(P.ExtendedDesk.RequestsTab);yield return Click(P.ExtendedDesk.RequestChoices[0]);yield return Click(P.ExtendedDesk.SendRequest);
            Check(P.Case.Session.RequestRecords.Count==1,"existing request behavior retained");
            yield return Click(P.BriefTab);yield return Click(P.BriefFolder);Stable(DeskObjectKind.Folder);
            yield return Click(P.TransactionEvidence.FolderTab);
            Check(P.TransactionEvidence.ExtractOpen&&P.FolderHeading.text=="Pinned transaction extract"&&P.DocumentNumber.text.StartsWith("TX /"),"same Folder TX tab refreshes the live extract");
            Canvas.ForceUpdateCanvases();Check(!P.FolderBody.isTextOverflowing,"pinned extract text fits the retained paper");yield return Capture("folder-transaction-extract");
            P.OpenDocumentAt(0);yield return Settled();Check(!P.TransactionEvidence.ExtractOpen&&P.DocumentIndex==0&&P.FolderHeading.text==P.Case.Scenario.Evidence.First(e=>P.Case.Session.AvailableEvidence.Contains(e.Id)).Title,"same Folder document route refreshes content");
            while(P.FolderNext.interactable)yield return Click(P.FolderNext);int document=P.DocumentIndex;
            yield return Capture("folder-last-document");
            for(int i=0;i<P.Case.Session.AvailableEvidence.Count;i++){P.ShowDocument(i);Canvas.ForceUpdateCanvases();Check(!P.FolderBody.isTextOverflowing,"full document text fits "+i);}
            P.ShowDocument(document);
            Check(Mathf.Approximately(Focus.Visuals.FolderBody.rect.width,((RectTransform)Desk.FolderPanel.transform).rect.width),"folder content retains full width");
            var folderRect=(RectTransform)Desk.FolderPanel.transform;var oldOffset=folderRect.offsetMax;folderRect.offsetMax+=Vector2.right*48;Canvas.ForceUpdateCanvases();yield return null;yield return new WaitForEndOfFrame();
            Check(Mathf.Approximately(Focus.Visuals.FolderBody.rect.width,folderRect.rect.width),"focused content follows parent size changes without reopening: body="+Focus.Visuals.FolderBody.rect.width+" parent="+folderRect.rect.width);folderRect.offsetMax=oldOffset;Canvas.ForceUpdateCanvases();yield return null;yield return new WaitForEndOfFrame();
            yield return Click(P.FolderNotebook);Stable(DeskObjectKind.Notebook);yield return Type(P.Notes,"M12 retained notes");
            foreach(var button in P.ReasonToggles)if(button.gameObject.activeInHierarchy)yield return Click(button);
            yield return Click(P.ReasonEditors[0]);yield return Capture("notebook-crowded");
            yield return Click(P.TransactionEvidence.TransactionsMode);yield return Click(P.TransactionEvidence.LinkAll);
            while(P.TransactionEvidence.NextLinks.interactable)yield return Click(P.TransactionEvidence.NextLinks);
            yield return Capture("notebook-transaction-links");
            Check(((RectTransform)P.Notes.transform).anchorMin==new Vector2(.055f,.035f)&&((RectTransform)P.Notes.transform).anchorMax==new Vector2(.465f,.15f),"notes input keeps original anchors");
            Check(Mathf.Approximately(Focus.Visuals.NotebookBody.rect.width,((RectTransform)Desk.NotebookPanel.transform).rect.width),"notebook keeps two-page width");
            foreach(var kind in new[]{DeskObjectKind.Notebook,DeskObjectKind.Folder,DeskObjectKind.Computer})
            {
                P.OpenObject(kind);yield return Settled();if(kind==DeskObjectKind.Folder)P.ShowDocument(document);if(kind==DeskObjectKind.Computer)P.ShowComputerPage(M3DeskTools.LedgerPageId);
                Home.ManualSave();string id=Shell.SlotPanel.View.Entries.First(e=>e.Number>0&&e.Save!=null&&e.Save.Progress.View.Surface==(int)(kind==DeskObjectKind.Folder?1:kind==DeskObjectKind.Notebook?2:0)).Save.Id;
                Check(Home.ReturnHome(),"Home saves and leaves "+kind);yield return Settled();CameraIdle();
                Home.LoadCheckpoint(id);if(Home.Confirmation.activeSelf)yield return Click(Home.Confirm);yield return Settled();
                Stable(kind);Check(P.Case.Notes=="M12 retained notes"&&P.Case.Session.RequestRecords.Count==1&&P.Case.PinnedTransactions.Count==P.Case.Scenario.Transactions.Count,"save restores rich investigation on "+kind);
                if(kind==DeskObjectKind.Folder)Check(P.DocumentIndex==document,"folder document index restored");
            }
            // Secondary UI consumes Esc without closing the focused reader.
            yield return Click(Home.SaveButtons[1]);yield return Click(Home.HomeButtons[1]);yield return Click(Shell.HomeActions[1]);
            Home.ManualSave();Home.ManualSave();Home.ManualSave(); // Fill remaining explicit slots using existing flow.
            while(Shell.SlotPanel.View.Entries.Count(e=>e.Number>0&&e.Save!=null)<7)Home.ManualSave();
            Home.LoadCheckpoint(GameSaveStore.AutosaveId);yield return Settled();yield return Click(Home.SaveButtons[1]);
            Check(Shell.BlockAutoSave,"full-slot secondary dialog appears");yield return PressKey(Key.Escape);Check(Desk.IsPanelOpen&&!Shell.BlockAutoSave,"Escape closes secondary UI only");
            yield return Click(Desk.CloseButton);yield return Click(Home.SaveButtons[0]);
            Check(Shell.BlockAutoSave&&!Desk.DeskHud.interactable&&!Desk.DeskHud.blocksRaycasts,"idle-desk save modal keeps background HUD disabled");
            yield return PressKey(Key.Escape);Check(!Desk.IsPanelOpen&&Desk.DeskHud.interactable,"idle modal cancellation restores desk input");
            Check(Home.ReturnHome(),"prepare M11-format compatibility fixture");yield return Settled();
            var legacy=new M2Investigation(P.FileAt(0).CreateRuntimeCopy(),Shell.Code);legacy.Session.GameId=Guid.NewGuid().ToString("N");legacy.Notes="M11 format fixture";
            var save=GameSave.Create(legacy,"M11 checkpoint");save.Progress.View.Surface=1;save.Progress.View.DocumentIndex=1;Check(Home.Store.SaveManual(save),"seed unchanged Format1 M11 checkpoint");Home.RefreshCheckpoints();Home.LoadCheckpoint(save.Id);
            if(Home.Confirmation.activeSelf)yield return Click(Home.Confirm);yield return Settled();Stable(DeskObjectKind.Folder);Check(P.Case.Notes=="M11 format fixture"&&P.DocumentIndex==1,"M11 saved folder view loads without schema migration");
            // Finish on Notebook so a new process exercises restoration of the masked two-page view.
            yield return Click(P.FolderNotebook);yield return Type(P.Notes,"M12 fresh-process notebook");Home.SaveNow();Check(Home.ReturnHome(),"leave rich notebook autosave");yield return Settled();
            File.WriteAllText(Path.Combine(output,"expected-attempt.txt"),P.Case.Session.AttemptId);yield return Capture("home-ready-reload");
        }
        IEnumerator Reload()
        {
            yield return Settled();Shell.Settings.Value.ReduceMotion=!Environment.GetCommandLineArgs().Contains("--m12-motion-on");
            Home.LoadCheckpoint(GameSaveStore.AutosaveId);yield return Settled();Stable(DeskObjectKind.Notebook);
            Check(P.Case.Notes=="M12 fresh-process notebook"&&P.Case.Session.AttemptId==File.ReadAllText(Path.Combine(output,"expected-attempt.txt")),"fresh process restores same notebook draft and identity");
            yield return Capture("reloaded-notebook");yield return PressKey(Key.Escape);yield return Settled();CameraIdle();
        }
        IEnumerator RestoreContracts()
        {
            yield return Settled();Shell.Settings.Value.ReduceMotion=true;Shell.Motion.PreferenceChanged();
            yield return Click(Shell.HomeActions[0]);
            P.Case.Notes="R1 saved draft";P.Notes.SetTextWithoutNotify(P.Case.Notes);
            P.Case.PinTransactions(P.Case.Scenario.Transactions.Take(2).Select(t=>t.Id));
            P.OpenDocumentAt(1);yield return Settled();
            var draft=GameSave.Create(P.Case,"R1 valid draft");draft.Progress=P.CaptureProgress();
            Check(!draft.Progress.HasAction,"draft intentionally has no selected action");
            var invalid=GameSave.Create(P.Case,"R1 invalid draft");invalid.Progress=P.CaptureProgress();
            invalid.Progress.Session.GameId=Guid.NewGuid().ToString("N");invalid.Progress.Draft.ReasonIds.Add("R1-unknown-finding");
            var live=P.Case;string game=Home.GameId,view=JsonUtility.ToJson(P.CaptureProgress());
            bool active=Home.HasActive,isHome=Home.IsHome;int file=P.FileIndex;
            Check(Home.Store.SaveAutosave(invalid),"isolated invalid-reference fixture published");
            Home.LoadCheckpoint(GameSaveStore.AutosaveId);
            Check(ReferenceEquals(P.Case,live)&&Home.GameId==game&&P.FileIndex==file,"rejected Home load preserves live case identity/game/file");
            Check(Home.HasActive==active&&Home.IsHome==isHome&&JsonUtility.ToJson(P.CaptureProgress())==view,"rejected Home load preserves active state and full view/draft");
            Check(Home.LastMessage.StartsWith("Could not load this save."),"invalid Home load reports validation error");
            bool rejected=false;try{P.RestoreFile(file,invalid.Progress,null);}catch(ArgumentException){rejected=true;}
            Check(rejected&&ReferenceEquals(P.Case,live)&&JsonUtility.ToJson(P.CaptureProgress())==view,"public wrapper rejects before changing live investigation/view");
            Check(Home.Store.SaveAutosave(draft),"valid unfinished fixture published");
            P.Case.Notes="R1 unsaved later edit";P.Notes.SetTextWithoutNotify(P.Case.Notes);
            Home.LoadCheckpoint(GameSaveStore.AutosaveId);yield return Settled();
            Check(!ReferenceEquals(P.Case,live)&&Home.GameId==game&&P.Case.Session.AttemptId==draft.Progress.Session.AttemptId,"valid restore applies independent same-identity investigation");
            Check(P.Case.Notes=="R1 saved draft"&&P.Notes.text==P.Case.Notes&&!P.Case.Action.HasValue,"draft restore retains notes and absent action");
            Check(P.Case.PinnedTransactions.SetEquals(draft.Progress.Draft.PinnedTransactionIds),"draft restore retains pinned transaction identities");
            Check(Desk.CurrentObject==DeskObjectKind.Folder&&P.DocumentIndex==draft.Progress.View.DocumentIndex&&Focus.Flow.Interactive,"draft restore retains stable folder/document view");
            P.Case.Notes="R1 canonical final notes";P.Notes.SetTextWithoutNotify(P.Case.Notes);
            P.Case.ToggleLink(P.Case.Scenario.Reasons[0].Id,P.Case.Session.AvailableEvidence[0]);
            P.Case.ChooseAction(Disposition.Escalate);P.Submit();
            Check(P.Case.Session.Completed&&P.RecordBook.HasSavedAttempt(P.Case.Session.AttemptId),"canonical final result durably stored in isolated record book");
            var final=P.RecordBook.Records.Single(r=>r.AttemptId==draft.Progress.Session.AttemptId);
            string submitted=JsonUtility.ToJson(final.Submission);int total=final.Result.Total,count=P.RecordBook.Count;
            Check(Home.Store.SaveAutosave(draft),"older unfinished snapshot recreated without altering final record");
            Home.LoadCheckpoint(GameSaveStore.AutosaveId);yield return Settled();
            Check(P.Case.Session.Completed&&P.Case.Session.Result.Total==total&&JsonUtility.ToJson(P.Case.Session.Submission)==submitted,"Home restore gives canonical completed result precedence over draft");
            Check(P.RecordBook.Count==count&&P.RecordBook.HasSavedAttempt(final.AttemptId),"restore does not duplicate or rewrite assessment identity");
            Check(!Home.Store.List(final.ParticipantCode).Any(s=>s.Id==GameSaveStore.AutosaveId),"completed restore clears only its rolling draft autosave");
            P.RestoreFile(file,draft.Progress,final);yield return Settled();
            Check(P.Case.Session.Completed&&P.Case.Session.AttemptId==final.AttemptId&&JsonUtility.ToJson(P.Case.Session.Submission)==submitted,"existing public RestoreFile wrapper retains canonical-record contract");
            yield return Capture("r1-restored-final");
        }
        void Stable(DeskObjectKind kind)
        {
            Check(!Focus.IsAnimating&&Focus.Flow.Interactive&&Desk.CurrentObject==kind&&Home.Shift.ReadingGroup.interactable,"stable focused "+kind);
            Check(Desk.DeskHud.alpha==0&&!Desk.DeskHud.blocksRaycasts&&Home.SaveStatus.alpha==0,"background header/prompt/status hidden");
            Check(Home.HomeButtons[1].gameObject.activeInHierarchy&&Home.SaveButtons[1].gameObject.activeInHierarchy&&Desk.CloseButton.gameObject.activeInHierarchy,"one focused operation row remains usable");
        }
        void CameraIdle(){Check(Vector3.Distance(Desk.ViewCamera.transform.position,Focus.IdlePosition)<.0001f&&Quaternion.Angle(Desk.ViewCamera.transform.rotation,Focus.IdleRotation)<.001f&&Mathf.Abs(Desk.ViewCamera.fieldOfView-Focus.IdleFov)<.001f,"exact idle camera pose");}
        IEnumerator Settled(){yield return null;int frames=0;while(Shell.IsAnimating&&frames++<180)yield return null;Check(!Shell.IsAnimating,"transition settles");yield return null;}
        IEnumerator Click(UnityEngine.UI.Selectable control){yield return Settled();Check(control.isActiveAndEnabled&&control.IsInteractable(),"usable "+control.name);yield return Pointer(Bounds(control.transform).center);yield return Settled();}
        IEnumerator Pointer(Vector2 point){var state=new MouseState{position=point};pointerTrace?.Sample("Pointer/queue-hover");InputSystem.QueueStateEvent(mouse,state);yield return null;pointerTrace?.Sample("Pointer/queue-down");InputSystem.QueueStateEvent(mouse,state.WithButton(MouseButton.Left));yield return null;pointerTrace?.Sample("Pointer/queue-up");InputSystem.QueueStateEvent(mouse,state.WithButton(MouseButton.Left,false));yield return null;yield return null;clicks++;}
        IEnumerator World(DeskObjectKind kind)
        {
            yield return Settled();var target=Desk.Targets.Single(t=>t.Kind==kind);var collider=target.GetComponentsInChildren<Collider>().First();var point=(Vector2)Desk.ViewCamera.WorldToScreenPoint(collider.bounds.center);
            pointerTrace?.Begin(kind,point);
            int focusFrames=0;while(!Application.isFocused&&focusFrames++<120)yield return null;
            Check(Application.isFocused,"native player window must be focused for world-pointer tests");
            Check(Desk.TargetAt(point)==target,"world ray hits "+kind);int before=Desk.OpenCount;yield return Pointer(point);
            if(!Shell.Settings.Value.ReduceMotion)yield return Pointer(point);yield return Settled();
            Check(Desk.OpenCount==before+1,"rapid world clicks open one target");
            var hits=new List<RaycastResult>();Desk.UiRaycaster.Raycast(new PointerEventData(EventSystem.current){position=point},hits);
            Check(Desk.CurrentObject==kind,"world click opens "+kind+" focused="+Application.isFocused+" state="+Focus.Flow.Phase+" ui="+string.Join(",",hits.Select(h=>h.gameObject.name))+" pointer="+Mouse.current?.name);
            pointerTrace?.Complete();
        }
        IEnumerator PressKey(Key key){InputSystem.QueueStateEvent(keys,new KeyboardState(key));yield return null;InputSystem.QueueStateEvent(keys,new KeyboardState());yield return null;yield return null;}
        IEnumerator Type(TMP_InputField field,string text){yield return Click(field);field.ProcessEvent(new Event{type=EventType.KeyDown,keyCode=KeyCode.A,modifiers=EventModifiers.Control});foreach(char c in text)field.ProcessEvent(new Event{type=EventType.KeyDown,character=c});field.ForceLabelUpdate();field.DeactivateInputField();yield return null;Check(field.text==text,"typed notes retained");Check(field.textComponent.text.Contains(text),"test input label visibly contains typed notes");}
        IEnumerator Capture(string name){yield return Settled();Canvas.ForceUpdateCanvases();yield return new WaitForEndOfFrame();var image=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,name+".png"),image.EncodeToPNG());Destroy(image);}
        IEnumerator TransitionCapture(string name){Canvas.ForceUpdateCanvases();yield return new WaitForEndOfFrame();var image=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,name+".png"),image.EncodeToPNG());Destroy(image);}
        static Rect Bounds(Transform t){var corners=new Vector3[4];((RectTransform)t).GetWorldCorners(corners);return Rect.MinMaxRect(corners[0].x,corners[0].y,corners[2].x,corners[2].y);}
        void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);checks++;}
    }
}
