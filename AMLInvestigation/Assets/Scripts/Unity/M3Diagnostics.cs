using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using Button=UnityEngine.UI.Button;

namespace AmlTrainer.Unity
{
    // Only runs with an explicit argument. Pointer events travel through the
    // player's InputSystemUIInputModule and GraphicRaycaster to normal buttons.
    [DefaultExecutionOrder(100)]
    public sealed class M3Diagnostics : MonoBehaviour
    {
        public M3DeskTools Tools;
        private Mouse pointer;
        private Keyboard keys;
        private string output;
        private int checks, clicks;

        private IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();
            int index=Array.IndexOf(args,"--m3-diagnostics");
            if(index<0)yield break;
            output=index+1<args.Length?args[index+1]:Path.Combine(Application.persistentDataPath,"M3Diagnostics");
            Directory.CreateDirectory(output);
            // Isolate the opt-in simulation from real pointer motion and focus changes.
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            pointer=InputSystem.AddDevice<Mouse>("M3DiagnosticPointer");
            keys=InputSystem.AddDevice<Keyboard>("M3DiagnosticKeys");
            InputSystem.EnableDevice(pointer);
            InputSystem.EnableDevice(keys);
            var module=EventSystem.current.GetComponent<InputSystemUIInputModule>();
            module.actionsAsset.devices=new InputDevice[]{pointer,keys};
            var stack=new Stack<IEnumerator>();
            stack.Push(Run());
            Exception error=null;
            while(stack.Count>0)
            {
                object step=null;
                try
                {
                    var routine=stack.Peek();
                    if(!routine.MoveNext()){stack.Pop();continue;}
                    step=routine.Current;
                    if(step is IEnumerator nested){stack.Push(nested);continue;}
                }
                catch(Exception e){error=e;break;}
                yield return step;
            }
            InputSystem.RemoveDevice(pointer);
            InputSystem.RemoveDevice(keys);
            string result=error==null?
                $"PASS {checks} checks, {clicks} virtual pointer clicks, {Screen.width}x{Screen.height}":"FAIL "+error;
            File.WriteAllText(Path.Combine(output,"result.txt"),result);
            Debug.Log("[M3] "+result);
            Application.Quit(error==null?0:1);
        }

        private IEnumerator Run()
        {
            var p=Tools.Presenter;
            yield return null;
            bool citationRelease=p.Case.Scenario.Id=="M6-L1";
            var shift=p.GetComponent<BranchShift>();
            if(shift!=null)
            {
                Check(shift.Handover.activeInHierarchy && !p.Desk.IsPanelOpen,"M5 starts at seated handover");
                yield return Capture("handover");
                yield return Click(shift.IntroHelp);
                Check(shift.Guide.activeInHierarchy && !p.Desk.DeskHud.interactable,"welcome guide blocks desk");
                yield return Capture("guide");
                yield return Click(shift.Back);
                shift.Participant.text="bad/code";
                yield return Click(shift.Begin);
                Check(shift.Handover.activeInHierarchy,"invalid code keeps handover open");
                shift.Participant.text="TEST-M4";
                yield return Click(shift.Begin);
                Check(!shift.Handover.activeSelf && p.BriefPage.activeInHierarchy,"handover starts investigation");
                string attempt=p.Case.Session.AttemptId;
                yield return Click(shift.ReaderHelp);
                InputSystem.QueueStateEvent(keys,new KeyboardState(Key.Escape));
                yield return null;
                InputSystem.QueueStateEvent(keys,new KeyboardState());
                yield return null;
                Check(!shift.Guide.activeSelf && p.Desk.IsPanelOpen && attempt==p.Case.Session.AttemptId,"Esc returns to the same investigation");
            }
            Check(p.BriefPage.activeInHierarchy,"launch at case brief");
            Check(p.Case.Scenario.Evidence.Count==6 && p.Case.Session.AvailableEvidence.Count==5,"five initial documents, one locked");
            yield return Capture("brief");
            yield return Click(Tools.LedgerTab);
            Check(Tools.LedgerPage.activeInHierarchy && Tools.MatchCount==35,"full ledger opens");
            var t02=Row("T02");
            yield return Reveal(Tools.LedgerScroll,t02.transform);
            yield return Click(t02);
            Check(Tools.SelectedId=="T02" && Tools.TransactionDetail.text.Contains("39,000"),"inspect outward transaction");
            float offset=Tools.LedgerScroll.content.anchoredPosition.y;
            Check(offset>50,"wheel moves register");
            if(citationRelease)
            {
                yield return Click(Tools.PinRow);
                Check(p.TransactionEvidence!=null?p.Case.PinnedTransactions.Contains("T02"):p.Case.CitedOutflow=="T02","pin selected outward entry");
                var incoming=Row("T01");
                yield return Reveal(Tools.LedgerScroll,incoming.transform);
                yield return Click(incoming);
                yield return Click(Tools.PinRow);
                Check(p.TransactionEvidence!=null?p.Case.PinnedTransactions.Contains("T01"):p.Case.CitedReceipt=="T01","pin matching receipt");
                yield return Click(Tools.HintButton);
                yield return Capture("ledger-hint");
                yield return Click(Tools.HintButton);
                yield return Click(Tools.HintButton);
                yield return Reveal(Tools.LedgerScroll,t02.transform);
                yield return Click(t02);
                offset=Tools.LedgerScroll.content.anchoredPosition.y;
            }
            yield return Capture("ledger");
            yield return Click(Tools.OpenLedgerDocument);
            Check(p.DocumentMeta.text.Contains("E2") && p.Desk.FolderPanel.activeInHierarchy,"row opens E2");
            Check(!p.DocumentTabs[5].interactable,"E6 locked");
            yield return Click(Tools.FolderLedger);
            Check(Tools.SelectedId=="T02" && Mathf.Abs(offset-Tools.LedgerScroll.content.anchoredPosition.y)<1,"ledger retains entry and scroll position");
            if(Tools.MinimumAmount!=null)
            {
                p.OpenObject(DeskObjectKind.Notebook);
                p.OpenObject(DeskObjectKind.Computer);
                Check(Tools.LedgerPage.activeInHierarchy && Tools.SelectedId=="T02" &&
                    Mathf.Abs(offset-Tools.LedgerScroll.content.anchoredPosition.y)<1,"computer reopen preserves page, selection and scroll");
            }
            var last=Row("B20");
            yield return Reveal(Tools.LedgerScroll,last.transform);
            yield return Click(last);
            Check(Tools.SelectedId=="B20","last entry accessible");
            yield return Choose(Tools.DirectionFilter,"Incoming");
            Check(Tools.MatchCount==12 && Tools.LedgerScroll.content.anchoredPosition.y<1,"filter resets list to top");
            yield return Choose(Tools.DirectionFilter,"Outgoing");
            Check(Tools.MatchCount==23,"outgoing filter");
            yield return Choose(Tools.ChannelFilter,"FPS");
            Check(Tools.MatchCount==0 && !Tools.OpenLedgerDocument.interactable,"combined filters with no match");
            yield return Click(Tools.ClearFilters);
            if(Tools.MinimumAmount!=null)
            {
                yield return EnterAmount(Tools.MinimumAmount,"39,000");
                Check(Tools.MatchCount==14,"custom inclusive minimum excludes salary");
                yield return EnterAmount(Tools.MaximumAmount,"40000");
                Check(Tools.MatchCount==14,"inclusive custom upper bound");
                yield return EnterAmount(Tools.MinimumAmount,"40000");
                Check(Tools.MatchCount==7,"equal endpoints select exact amount");
                yield return Capture("amount-range");
                yield return EnterAmount(Tools.MaximumAmount,"39000");
                Check(Tools.MatchCount==7 && Tools.RangeLabel.text.Contains("Maximum must"),"invalid range keeps last valid results with explanation");
                yield return Capture("invalid-range");
                yield return Click(Tools.ClearFilters);
                Check(Tools.MinimumAmount.text=="" && Tools.MaximumAmount.text=="" && Tools.MatchCount==35,"clear resets both bounds and error");
                foreach(var option in Tools.ChannelFilter.options.Select(o=>o.text).ToArray())
                {
                    yield return Choose(Tools.ChannelFilter,option);
                    int expected=M3Ledger.Filter(p.Case.Scenario,LedgerDirection.All,option=="All channels"?"":option,0).Count;
                    Check(Tools.MatchCount==expected,"channel accessible and matches: "+option);
                }
                Check(Tools.ChannelFilter.options.Count==8,"main file exposes all eight channel choices");
            }
            else
            {
                yield return Choose(Tools.AmountFilter,"HKD 39,000.00 or more");
                Check(Tools.MatchCount==14,"inclusive minimum excludes salary");
                yield return Choose(Tools.AmountFilter,"HKD 40,000.00 or more");
                Check(Tools.MatchCount==7,"40000 minimum");
            }
            yield return Click(Tools.ClearFilters);
            yield return Choose(Tools.ChannelFilter,"Refund",true);
            Check(Tools.MatchCount==1 && Tools.SelectedId=="B11" && Tools.TransactionDetail.text.Contains("64.50"),"refund menu option and cents");
            yield return Click(Tools.DirectionFilter);
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.Escape));
            yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            yield return new WaitForSecondsRealtime(.15f);
            Check(!Tools.DirectionFilter.IsExpanded && Tools.LedgerPage.activeInHierarchy && Tools.MatchCount==1,"Esc dismisses only the menu");

            if(p.TransactionEvidence!=null)
            {
                var tx=p.TransactionEvidence;
                yield return Click(Tools.ClearFilters);
                yield return Click(tx.ClearPins);
                yield return EnterAmount(Tools.MinimumAmount,"39000");
                yield return EnterAmount(Tools.MaximumAmount,"40000");
                yield return Click(tx.SelectFiltered);
                Check(tx.StagedCount==14 && p.Case.PinnedTransactions.Count==0,"select filtered stages rows without pinning or scoring");
                yield return Capture("selected-transactions");
                yield return Click(tx.RowSelect[0]);
                Check(tx.StagedCount==13,"individual checkbox excludes one matched row");
                yield return Click(Tools.PinRow);
                Check(p.Case.PinnedTransactions.Count==13 && !p.Case.PinnedTransactions.Contains("T01") && p.Case.Reasons.Count==0,"bulk pin respects deselection and does not choose findings");
                yield return Click(tx.SelectFiltered);yield return Click(Tools.PinRow);
                Check(p.Case.PinnedTransactions.Count==14 && tx.StagedCount==0,"subsequent bulk pin merges without duplicates");
                yield return Capture("bulk-selection");
                yield return Click(tx.ViewPinned);
                Check(tx.ExtractOpen && p.FolderBody.text.Contains("T01") && p.FolderBody.text.Contains("40,000"),"case folder displays sourced transaction extract");
                yield return Click(p.FolderNext);
                Check(p.FolderBody.text.Contains("T04") && !p.FolderBody.text.Contains("T01"),"extract pagination shows later transactions");
                yield return Capture("transaction-extract");
                yield return Click(p.DocumentTabs[0]);Check(!tx.ExtractOpen,"authored documents remain accessible");
                yield return Click(tx.FolderTab);Check(tx.ExtractOpen,"TX folder tab reopens the extract");
                yield return Click(Tools.FolderLedger);
                Check(Tools.MatchCount==14,"return from extract preserves amount range");
                yield return Click(Tools.ClearFilters);
            }

            yield return Click(p.DecisionTab);
            yield return Click(p.ActionButtons[(int)Disposition.RequestInformation]);
            Check(Tools.RequestsPage.activeInHierarchy,"request disposition opens chooser");
            yield return Click(Tools.RequestChoices[1]);
            yield return Click(Tools.SendRequest);
            Check(p.Case.Session.RequestRecords.Count==1 && p.Case.Session.AvailableEvidence.Count==5,"occupation reply has no new document");
            Check(!Tools.SendRequest.interactable && !Tools.OpenReplyDocument.gameObject.activeSelf,"answered request cannot repeat");
            yield return Click(Tools.RequestChoices[0]);
            yield return Click(Tools.SendRequest);
            Check(!p.Case.Session.Completed && p.Case.Session.RequestRecords.Count==2 && p.Case.Session.AvailableEvidence.Count==6,"support reply reveals E6 once");
            yield return Capture("requests");
            yield return Click(Tools.OpenReplyDocument);
            Check(p.DocumentMeta.text.Contains("E6") && p.DocumentTabs[5].interactable,"reply opens its own document");
            yield return Click(p.DocumentTabs[4]);
            Check(p.FolderBody.text.Contains("public transport"),"neutral service note accessible");
            yield return Click(p.FolderNotebook);
            int[][] pairs={new[]{0,1,2},new[]{1},new[]{3,5}};
            for(int reason=0;reason<pairs.Length;reason++)
            {
                yield return Click(p.ReasonEditors[reason]);
                foreach(var document in pairs[reason])yield return Click(p.EvidenceToggles[document]);
                if(p.TransactionEvidence!=null && reason<2)
                {
                    var tx=p.TransactionEvidence;
                    yield return Click(tx.TransactionsMode);yield return Click(tx.LinkAll);
                    Check(p.Case.PinnedTransactions.All(id=>p.Case.HasTransactionLink(p.Case.Scenario.Reasons[reason].Id,id)),"bulk transaction links belong to the active finding only");
                    if(reason==0)Check(!p.Case.HasTransactionLink("rapid","T01"),"linking profile does not link rapid finding");
                    if(reason==1){yield return Click(tx.NextLinks);yield return Capture("transaction-links");}
                    yield return Click(tx.DocumentsMode);
                }
                Check(p.ActiveReason==reason,"targeted links");
                if(citationRelease && reason==1)
                    Check(p.LinkSummaries[1].text.Contains("T01") && p.LinkSummaries[1].text.Contains("T02"),"notebook names the pinned pair");
                if(reason==2)yield return Capture("notebook");
                yield return Click(p.DoneLinkingButton);
                Check(!p.IsLinking,"done leaves notebook overview");
            }
            p.OpenObject(DeskObjectKind.Computer);
            yield return Click(p.DecisionTab);
            yield return Click(p.ActionButtons[(int)Disposition.Escalate]);
            bool fault=p.RecordBook!=null && Environment.GetCommandLineArgs().Contains("--record-fault-once") &&
                Environment.GetCommandLineArgs().Contains("--record-test-root");
            const string sentinel="isolated M4 save-failure fixture";
            if(fault)
            {
                var blocked=p.RecordBook.AttemptsPath;
                Directory.CreateDirectory(Path.GetDirectoryName(blocked));
                using(var stream=new FileStream(blocked,FileMode.CreateNew))
                using(var writer=new StreamWriter(stream))writer.Write(sentinel);
            }
            yield return Click(p.SubmitButton);
            Check(p.Case.Session.Completed && p.Case.Session.Result.Total==100,"fully supported escalation");
            if(p.RecordBook!=null)
            {
                var book=p.RecordBook;
                yield return Capture(fault?"save-retry":"score");
                if(fault)
                {
                    Check(book.PendingCount==1 && book.ScoreStatus.text.Contains("Save failed"),"failure retains result and provides retry");
                    if(Tools.MinimumAmount!=null)
                    {
                        Check(!p.IsFileUnlocked(1,p.Case.Session.ParticipantCode) && !p.NextCaseButton.interactable,"failed save cannot unlock next file");
                        string attempt=p.Case.Session.AttemptId;
                        p.StartFile(1,p.Case.Session.ParticipantCode);
                        Check(p.FileIndex==0 && p.Case.Session.AttemptId==attempt,"locked file entry preserves unsaved attempt");
                    }
                    Check(File.ReadAllText(book.AttemptsPath)==sentinel,"only diagnostic fixture will be removed");
                    File.Delete(book.AttemptsPath);
                }
                yield return Click(book.RecordsTab);
                if(fault)yield return Click(book.Retry);
                Check(book.Count==1 && book.PendingCount==0 && File.Exists(Path.Combine(book.AttemptsPath,p.Case.Session.AttemptId+".json")),"one durable attempt after retry");
                if(Tools.MinimumAmount!=null)Check(p.IsFileUnlocked(1,p.Case.Session.ParticipantCode) && p.NextCaseButton.interactable && book.ScoreStatus.text.Contains("Saved locally"),"retry refreshes unlock, next button and save status");
                yield return Click(p.FeedbackTab);
                yield return Capture("score");
                if(citationRelease)Check(p.FeedbackHeading.text=="Referral supported" && book.SupervisorMessage.text.Contains("T02"),"supervisor identifies the cited referral evidence");
            }
            yield return Click(Tools.RequestsTab);
            Check(!Tools.SendRequest.interactable,"history read-only on completion");
            yield return Click(p.FeedbackTab);
            yield return Click(p.RestartButton);
            Check(p.Case.Session.AvailableEvidence.Count==5 && p.Case.Session.RequestRecords.Count==0 && p.Case.Reasons.Count==0,"restart clears investigation");
            if(p.TransactionEvidence!=null)Check(p.Case.PinnedTransactions.Count==0 && p.TransactionEvidence.StagedCount==0,"replay clears extract, staged rows and transaction links");
            yield return Click(Tools.LedgerTab);
            Check(Tools.MatchCount==35 && Tools.SelectedId=="B01" && Tools.ChannelFilter.value==0 && Tools.LedgerScroll.content.anchoredPosition.y<1,"restart resets filters, selection and scroll");
            Check(p.Desk.Targets.All(t=>p.Desk.TargetAt(p.Desk.ViewCamera.WorldToScreenPoint(t.transform.position))==t),"desk objects remain reachable");
            if(p.RecordBook!=null)
            {
                var book=p.RecordBook;
                if(citationRelease)
                {
                    Check(string.IsNullOrEmpty(p.Case.CitedReceipt) && string.IsNullOrEmpty(p.Case.CitedOutflow),"replay clears transaction citations");
                    foreach(var id in new[]{"T01","T02"})
                    {
                        var row=Row(id);
                        yield return Reveal(Tools.LedgerScroll,row.transform);
                        yield return Click(row);
                        yield return Click(Tools.PinRow);
                    }
                }
                p.OpenObject(DeskObjectKind.Notebook);
                yield return Click(p.ReasonEditors[0]);
                yield return Click(p.EvidenceToggles[0]);
                if(citationRelease)
                {
                    yield return Click(p.EvidenceToggles[1]);
                    yield return Click(p.EvidenceToggles[2]);
                    yield return Click(p.ReasonEditors[1]);
                    yield return Click(p.EvidenceToggles[1]);
                    yield return Click(p.ReasonEditors[2]);
                    yield return Click(p.EvidenceToggles[3]);
                    if(p.TransactionEvidence!=null)
                    {
                        foreach(int reason in new[]{0,1})
                        {
                            yield return Click(p.ReasonEditors[reason]);
                            yield return Click(p.TransactionEvidence.TransactionsMode);
                            yield return Click(p.TransactionEvidence.LinkAll);
                            yield return Click(p.TransactionEvidence.DocumentsMode);
                        }
                    }
                }
                p.OpenObject(DeskObjectKind.Computer);
                yield return Click(p.DecisionTab);
                yield return Click(p.ActionButtons[(int)Disposition.Close]);
                yield return Click(p.SubmitButton);
                Check(p.Case.Session.Result.ActionScore==0 && p.Case.Session.Result.Total<100,"premature close receives a different score");
                if(citationRelease)
                {
                    Check(p.Case.Session.Result.Total==70 && p.FeedbackHeading.text=="Closure needs review" && book.SupervisorMessage.text.Contains("T01"),"unsupported closure remains visible despite seventy points of analysis");
                    yield return Capture("premature-closure");
                }
                yield return Click(book.RecordsTab);
                Check(book.Count==2 && book.Summary.text.Contains("First 100/100") && book.Summary.text.Contains("Best 100/100"),"history includes first and best");
                yield return Click(book.Previous);
                Check(book.AttemptDetail.text.Contains("100/100"),"earlier attempt readable");
                yield return Click(book.Export);
                Check(File.Exists(Path.Combine(book.LastExport,"attempts.csv")) && Directory.GetFiles(book.LastExport,"*.json").Length==2,"CSV and two JSON records exported");
                yield return Capture("records");
                if(citationRelease)
                {
                    yield return Click(p.FeedbackTab);
                    yield return ExercisePracticeCases(p);
                    yield return Click(book.RecordsTab);
                    yield return Click(book.Export);
                    Check(Directory.GetFiles(book.LastExport,"*.json").Length==4,"export includes all three cases");
                }
                book.CodeInput.text="NEXT-TRAINEE";
                yield return Click(book.SetCode);
                Check(p.Case.Session.ParticipantCode=="TEST-M4","code edit preserves current record owner");
                yield return Click(p.FeedbackTab);
                yield return Click(p.RestartButton);
                Check(p.Case.Session.ParticipantCode=="NEXT-TRAINEE","code edit applies to new attempt");
            }
            if(shift!=null)
            {
                p.Desk.Close();
                yield return Capture("counter");
                yield return Click(shift.DeskHelp);
                Check(shift.Guide.activeInHierarchy,"guide reachable from the counter");
                yield return Click(shift.Back);
                Check(!p.Desk.IsPanelOpen && p.Desk.DeskHud.interactable,"guide restores world interaction");
            }
        }

        private IEnumerator ExercisePracticeCases(M2CasePresenter p)
        {
            yield return Click(p.NextCaseButton);
            Check(p.Case.Scenario.Id=="P-CLOSE" && p.Case.Reasons.Count==0,"fresh first practice");
            yield return Click(Tools.LedgerTab);
            Check(Tools.MatchCount>=2,"practice ledger has transactions");
            if(p.TransactionEvidence!=null){yield return Click(p.TransactionEvidence.SelectFiltered);yield return Click(Tools.PinRow);}
            if(Tools.MinimumAmount!=null)Check(Tools.ChannelFilter.options.Count==2 && Tools.MinimumAmount.text=="" && Tools.MaximumAmount.text=="","practice channel choices follow its data and amount range resets");
            yield return Click(Tools.RequestsTab);
            Check(!Tools.SendRequest.gameObject.activeInHierarchy || !Tools.SendRequest.interactable,"no request for reconciled case");
            yield return Click(p.BriefTab);
            yield return CiteAndClosePractice(p,0,1);
            Check(p.Case.Session.Result.Total==100 && p.FeedbackHeading.text=="Closure supported" && p.Case.Session.Submission.Action==Disposition.Close,"documented property payment supports closure");
            yield return Capture("practice-closure");
            yield return Click(p.NextCaseButton);
            Check(p.Case.Scenario.Id=="P-REQUEST" && !p.Case.Session.AvailableEvidence.Contains("PR-E3"),"invoice case starts with a gap");
            yield return Click(p.DecisionTab);
            yield return Click(p.ActionButtons[(int)Disposition.RequestInformation]);
            int invoice=p.Case.Scenario.Requests.FindIndex(r=>r.Id=="invoice");
            yield return Click(Tools.RequestChoices[invoice]);
            yield return Click(Tools.SendRequest);
            Check(!p.Case.Session.Completed && p.Case.Session.RequestRecords.Single().Evaluation.ActionScore==30,"targeted request earns an appropriate action and investigation continues");
            yield return Click(Tools.OpenReplyDocument);
            Check(p.DocumentMeta.text.Contains("E3") && p.FolderBody.text.Contains("INV-17"),"open matching invoice reply");
            yield return Click(Tools.FolderLedger);
            if(p.TransactionEvidence!=null){yield return Click(p.TransactionEvidence.SelectFiltered);yield return Click(Tools.PinRow);}
            yield return Click(p.BriefTab);
            yield return CiteAndClosePractice(p,0,2);
            Check(p.Case.Session.Result.Total==100 && p.Case.Session.ParticipantCode=="TEST-M4","received invoice justifies final closure");
            yield return Capture("invoice-closure");
        }

        private IEnumerator CiteAndClosePractice(M2CasePresenter p,int firstDocument,int secondDocument)
        {
            yield return Click(p.BriefNotebook);
            int reason=p.Case.Scenario.Reasons.FindIndex(r=>r.Id=="legitimate");
            yield return Click(p.ReasonEditors[reason]);
            yield return Click(p.EvidenceToggles[firstDocument]);
            yield return Click(p.EvidenceToggles[secondDocument]);
            if(p.TransactionEvidence!=null){yield return Click(p.TransactionEvidence.TransactionsMode);yield return Click(p.TransactionEvidence.LinkAll);yield return Click(p.TransactionEvidence.DocumentsMode);}
            yield return Click(p.DoneLinkingButton);
            p.OpenObject(DeskObjectKind.Computer);
            yield return Click(p.DecisionTab);
            yield return Click(p.ActionButtons[(int)Disposition.Close]);
            yield return Click(p.SubmitButton);
        }

        private Button Row(string id) => Tools.RowFor(id);

        private IEnumerator EnterAmount(TMP_InputField field,string value)
        {
            yield return Click(field);
            Check(field.isFocused,"pointer focuses amount input: "+field.name);
            // TMP consumes legacy Event characters, not Keyboard.onTextInput. Route
            // characters through its public event handler; pointer focus and Enter
            // still travel through the player's InputSystemUIInputModule.
            field.ProcessEvent(new Event{type=EventType.KeyDown,keyCode=KeyCode.A,modifiers=EventModifiers.Control});
            foreach(char character in value)field.ProcessEvent(new Event{type=EventType.KeyDown,character=character});
            field.ForceLabelUpdate();
            yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.Enter));
            yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            yield return null;
            Check(field.text==value,"TMP character input and keyboard submission: "+value+"; actual='"+field.text+"'; focused="+field.isFocused+
                "; selected="+EventSystem.current.currentSelectedGameObject?.name+"; keyboard="+Keyboard.current?.name);
        }

        private IEnumerator Choose(TMP_Dropdown menu,string option,bool capture=false)
        {
            yield return Click(menu);
            Check(menu.IsExpanded,"filter menu opened");
            yield return new WaitForSecondsRealtime(.08f);
            var list=menu.transform.Find("Dropdown List");
            var toggle=list.GetComponentsInChildren<UnityEngine.UI.Toggle>()
                .Single(t=>t.GetComponentInChildren<TMP_Text>().text==option);
            yield return Reveal(list.GetComponent<UnityEngine.UI.ScrollRect>(),toggle.transform);
            if(capture)yield return Capture("dropdown");
            yield return Click(toggle);
            yield return new WaitForSecondsRealtime(.12f);
            Check(!menu.IsExpanded && menu.captionText.text==option,"chosen menu item applied: "+option);
        }

        private IEnumerator Reveal(UnityEngine.UI.ScrollRect scroll,Transform row)
        {
            var item=(RectTransform)row;
            for(int i=0;i<100;i++)
            {
                Vector2 center=scroll.viewport.InverseTransformPoint(item.TransformPoint(item.rect.center));
                var bounds=scroll.viewport.rect;
                if(bounds.Contains(center))yield break;
                var pos=RectTransformUtility.WorldToScreenPoint(null,scroll.viewport.TransformPoint(bounds.center));
                // The project uses UniformAcrossAllPlatforms: one notch is +/-1.
                InputSystem.QueueStateEvent(pointer,new MouseState{position=pos,scroll=new Vector2(0,center.y<bounds.yMin?-1:1)});
                yield return null;
                yield return null;
            }
            throw new InvalidOperationException($"Wheel could not reveal {row.name}: content={scroll.content.rect}, view={scroll.viewport.rect}, offset={scroll.content.anchoredPosition}");
        }

        private IEnumerator Click(UnityEngine.UI.Selectable button)
        {
            Check(button.isActiveAndEnabled && button.IsInteractable(),"usable control "+button.name);
            var rect=(RectTransform)button.transform;
            var position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
            var state=new MouseState{position=position};
            InputSystem.QueueStateEvent(pointer,state);
            yield return null;
            TracePointer(button,position,"point");
            InputSystem.QueueStateEvent(pointer,state.WithButton(MouseButton.Left));
            yield return null;
            TracePointer(button,position,"press");
            InputSystem.QueueStateEvent(pointer,state.WithButton(MouseButton.Left,false));
            yield return null;
            yield return null;
            clicks++;
        }
        private void TracePointer(UnityEngine.UI.Selectable button,Vector2 position,string stage)
        {
            if(clicks>0)return;
            var module=EventSystem.current.GetComponent<InputSystemUIInputModule>();
            var hits=new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=position},hits);
            Debug.Log($"[M3 pointer] {stage} target={button.name} at={position} device={pointer.position.ReadValue()} "+
                $"button={pointer.leftButton.isPressed} modulePoint={module.point.action.ReadValue<Vector2>()} "+
                $"moduleClick={module.leftClick.action.ReadValue<float>()} focus={Application.isFocused} "+
                $"ray={hits.FirstOrDefault().gameObject} last={module.GetLastRaycastResult(pointer.deviceId).gameObject} selected={EventSystem.current.currentSelectedGameObject}");
        }
        private IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            foreach(var text in Tools.Presenter.Desk.Overlay.GetComponentsInChildren<TMP_Text>())
                Check(!text.isTextOverflowing,"text fits: "+text.name);
            var shift=Tools.Presenter.GetComponent<BranchShift>();
            if(shift!=null)
                foreach(var panel in new[]{shift.Guide,shift.Handover}.Where(g=>g.activeInHierarchy))
                    foreach(var text in panel.GetComponentsInChildren<TMP_Text>())
                        Check(!text.isTextOverflowing,"handover/guide text fits: "+text.name);
            var frame=ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                File.WriteAllBytes(Path.Combine(output,name+".png"),frame.EncodeToPNG());
                var pixels=frame.GetPixels32();
                int renderedSamples=0;
                for(int i=0;i<pixels.Length;i+=997)
                    if(pixels[i].r+pixels[i].g+pixels[i].b>90)renderedSamples++;
                Check(renderedSamples>20,"capture contains rendered content: "+name);
            }
            finally{Destroy(frame);}
        }
        private void Check(bool value,string label)
        {
            if(!value)throw new InvalidOperationException(label);
            checks++;
        }
    }
}
