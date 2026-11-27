using System;
using System.Collections;
using System.IO;
using System.Linq;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace AmlTrainer.Unity
{
    [DefaultExecutionOrder(100)]
    public sealed class M2Diagnostics : MonoBehaviour
    {
        public M2CasePresenter Presenter;
        private string output;
        private int assertions;
        private IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"--m2-diagnostics");
            if(index<0)yield break;
            output=index+1<args.Length?args[index+1]:Path.Combine(Application.persistentDataPath,"M2Diagnostics");
            Directory.CreateDirectory(output);
            yield return null;yield return null;
            var run=Run();
            while(true)
            {
                bool next=false;object step=null;Exception error=null;
                try{next=run.MoveNext();if(next)step=run.Current;}catch(Exception e){error=e;}
                if(error!=null)
                {
                    File.WriteAllText(Path.Combine(output,"result.txt"),"FAIL: "+error);
                    Debug.LogException(error);Application.Quit(1);yield break;
                }
                if(!next)break;
                yield return step;
            }
            File.WriteAllText(Path.Combine(output,"result.txt"),"PASS: "+assertions+" integration assertions at "+Screen.width+"x"+Screen.height+". Production raycasts, case transitions, request/replay and text layout. This is not a physical mouse/keyboard test.");
            Application.Quit(0);
        }
        private IEnumerator Run()
        {
            var p=Presenter;var desk=p.Desk;
            Require(FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length==1,"one EventSystem");
            Require(EventSystem.current.GetComponent<InputSystemUIInputModule>().leftClick.action.enabled,"click action enabled");
            Require(desk.IsPanelOpen && p.BriefPage.activeSelf,"brief opens on launch");
            Physics.SyncTransforms();
            foreach(var target in desk.Targets)Require(desk.TargetAt(desk.ViewCamera.WorldToScreenPoint(target.transform.position))==target,"reachable "+target.Kind);
            yield return new WaitForEndOfFrame();Capture("brief");CheckText();
            desk.Close();yield return new WaitForEndOfFrame();Capture("desk");
            p.OpenObject(DeskObjectKind.Folder);
            for(int i=0;i<3;i++)
            {
                p.ShowDocument(i);yield return new WaitForEndOfFrame();CheckText();Capture("evidence-"+(i+1));
            }
            Require(p.Case.Session.ViewedEvidence.Count==3,"views recorded distinctly");
            Require(p.Case.Reasons.Count==0 && !p.Case.Session.Completed,"views do not select findings or finish");
            p.OpenObject(DeskObjectKind.Computer);p.ShowComputerPage(1);p.Submit();
            Require(!p.Case.Session.Completed && p.ValidationLabel.text.Contains("Choose"),"no default action submission");
            p.ChooseAction(Disposition.Close);p.Submit();
            Require(!p.Case.Session.Completed && p.ValidationLabel.text.Contains("notebook"),"unreasoned decision rejected");
            p.OpenObject(DeskObjectKind.Notebook);
            Require(!p.IsLinking && p.LinkIdle.activeSelf,"notebook starts with no ambiguous active finding");
            p.ToggleEvidence(0);Require(p.Case.Reasons.Count==0,"idle evidence action cannot link to a hidden target");
            p.ReasonEditors[0].onClick.Invoke();
            Require(p.IsLinking && p.ActiveReason==0 && p.FindingOutlines[0].enabled,"LINK selects and outlines its own finding");
            Require(p.ActiveFinding.text.Contains(p.Case.Scenario.Reasons[0].Label),"destination names the full source finding");
            p.ReasonEditors[0].onClick.Invoke();
            Require(!p.IsLinking && p.ReasonEditors[0].GetComponentInChildren<TMP_Text>().text=="LINK","same row DONE exits editing");
            p.ToggleFinding(0);
            p.OpenObject(DeskObjectKind.Computer);p.ShowComputerPage(1);p.Submit();
            Require(!p.Case.Session.Completed && p.ValidationLabel.text.Contains("link"),"unlinked finding rejected");
            p.OpenObject(DeskObjectKind.Notebook);p.EditFinding(0);p.ToggleEvidence(0);p.ToggleEvidence(1);
            p.EditFinding(1);p.ToggleEvidence(1);p.EditFinding(2);p.ToggleEvidence(2);
            Require(p.ValidationLabel.text=="","editing findings clears obsolete validation message");
            p.Notes.text="Please review the mismatch and repeated onward transfers.";
            Require(!p.EvidenceToggles[3].interactable,"request reply locked");
            int linkedCount=p.Case.Snapshot().Pairs.Count;
            p.DoneLinkingButton.onClick.Invoke();
            Require(!p.IsLinking && p.Case.Snapshot().Pairs.Count==linkedCount,"DONE LINKING exits without losing links");
            Require(p.LinkSummaries[0].text.Contains("E1 + E2"),"completed links remain visible on their source row");
            Require(p.FindingOutlines.All(o=>!o.enabled) && p.ConnectorLines.All(l=>!l.gameObject.activeSelf),"idle clears visual connection");
            yield return new WaitForEndOfFrame();CheckText();Capture("notebook-overview");
            p.EditFinding(0);
            Require(p.Case.HasLink("profile","L1-E1") && p.FindingOutlines[0].enabled && !p.FindingOutlines[2].enabled,"switch moves selection cue to correct source");
            Require(p.EvidenceToggles[0].GetComponentInChildren<TMP_Text>().text.StartsWith("[X]") && p.EvidenceToggles[2].GetComponentInChildren<TMP_Text>().text.StartsWith("[ ]"),"right page shows only the active finding's links");
            p.EditFinding(2);
            yield return new WaitForEndOfFrame();CheckText();Capture("notebook");
            p.OpenObject(DeskObjectKind.Computer);p.ShowComputerPage(1);
            yield return new WaitForEndOfFrame();CheckText();Capture("decision");
            p.Submit();Require(p.Case.Session.Completed && p.Case.Session.Result.ActionScore==0,"premature close receives adverse feedback");
            Require(!p.DecisionTab.interactable && p.FeedbackPage.activeSelf,"completed state locked");
            yield return new WaitForEndOfFrame();CheckText();Capture("close-feedback");
            string firstAttempt=p.Case.Session.AttemptId;
            p.Restart();
            Require(firstAttempt!=p.Case.Session.AttemptId && p.Case.Session.ViewedEvidence.Count==0 && p.Case.Reasons.Count==0 && p.Notes.text=="","fresh replay clears state");
            p.ShowComputerPage(1);p.ChooseAction(Disposition.RequestInformation);p.Submit();
            Require(!p.Case.Session.Completed && p.ReplyPage.activeSelf,"request returns a reply without completion");
            Require(p.Case.Session.AvailableEvidence.Count==4 && p.Case.Session.RequestRecords.Count==1,"request reveals exactly one document");
            Require(!p.ActionButtons[1].interactable,"repeat request disabled");
            yield return new WaitForEndOfFrame();CheckText();Capture("request-reply");
            p.OpenObject(DeskObjectKind.Folder);p.ShowDocument(3);
            yield return new WaitForEndOfFrame();CheckText();Capture("evidence-4");
            p.OpenObject(DeskObjectKind.Notebook);
            p.EditFinding(0);p.ToggleEvidence(0);p.ToggleEvidence(1);p.EditFinding(1);p.ToggleEvidence(1);
            p.EditFinding(2);p.ToggleEvidence(2);p.ToggleEvidence(3);
            p.OpenObject(DeskObjectKind.Computer);p.ShowComputerPage(1);p.ChooseAction(Disposition.Escalate);p.Submit();
            Require(p.Case.Session.Completed && p.Case.Session.Result.Total==100,"supported final escalation after request");
            var original=p.Case.Session.Result;
            p.Submit();Require(ReferenceEquals(original,p.Case.Session.Result),"repeat submit preserves result");
            for(int i=0;i<p.Case.Session.Result.Feedback.Count;i++)
            {
                p.ShowFeedback(i);yield return new WaitForEndOfFrame();CheckText();Capture("feedback-"+i);
            }
            p.OpenObject(DeskObjectKind.Notebook);
            Require(!p.ReasonToggles[0].interactable && !p.Notes.interactable,"submitted notebook read-only");
            p.Restart();Require(p.Case.Session.AvailableEvidence.Count==3 && p.Case.Session.Requested.Count==0,"replay resets acquired evidence");
            for(int i=0;i<9;i++){p.OpenObject((DeskObjectKind)(i%3));desk.Close();}
            Require(!desk.IsPanelOpen,"repeated scene-panel cycles finish at desk");
        }
        private void CheckText()
        {
            foreach(var text in Presenter.Desk.Overlay.GetComponentsInChildren<TMP_Text>())
            {
                if(text.name=="Value")continue; // Editable multiline field intentionally scrolls.
                // These checks run after rendering. Do not dirty TMP geometry at
                // end-of-frame: inspect the mesh the player actually rendered.
                Require(!text.isTextOverflowing,"visible text fits: "+text.name);
            }
        }
        private void Capture(string name)
        {
            var close=Presenter.Desk.CloseButton.GetComponentInChildren<TMP_Text>(true);
            Debug.Log("[M2_CAPTURE] "+name+" closeActive="+close.isActiveAndEnabled+" culled="+close.canvasRenderer.cull+" chars="+close.textInfo.characterCount+" color="+close.color+" alpha="+close.canvasRenderer.GetAlpha());
            var texture=ScreenCapture.CaptureScreenshotAsTexture();
            if(texture==null)throw new Exception("Could not capture rendered frame");
            try{File.WriteAllBytes(Path.Combine(output,name+".png"),texture.EncodeToPNG());}
            finally{Destroy(texture);}
        }
        private void Require(bool condition,string label){if(!condition)throw new Exception(label);assertions++;}
    }
}
